"""Loads the public test data into SQL Server, unchanged except for column types.

  uv run --no-project --with mssql-python python test/public/load.py [--plan] [database ...]

Put the files here first (they are not in this repository):
  test/public-data/bird/questions.jsonl   https://huggingface.co/datasets/birdsql/bird_mini_dev (data/mini_dev_sqlite.jsonl, CC BY-SA 4.0)
  test/public-data/bird/db/*.sqlite       https://bird-bench.oss-cn-beijing.aliyuncs.com/minidev.zip
  test/public-data/bird/schemas.json      same dataset, baseline_inference/schemas/sqlite.json: the column notes every model gets

It also runs BIRD's published answers on BIRD's original SQLite files and writes expected.json, so the
correct rows never come from this project or from SQL Server. --plan prints the tables without a server.
"""
import glob, json, os, re, sqlite3, sys
from concurrent.futures import ThreadPoolExecutor

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
DATA = os.path.join(ROOT, 'public-data')
# SQLite's LIKE ignores case and its = does not; SQL Server has one rule for both. This is its usual one, and it keeps every LIKE right.
COLLATION = 'Latin1_General_100_CI_AS_SC'
DATE, STAMP = re.compile(r'\d{4}-\d\d-\d\d$'), re.compile(r'\d{4}-\d\d-\d\d \d\d:\d\d:\d\d(\.\d+)?$')


def q(name): return '[' + name.replace(']', ']]') + ']'


def sql_type(values, declared, key):
    """The narrowest type that holds every value, so nothing is changed or lost."""
    values = [v for v in values if v is not None]
    kinds = {type(v) for v in values}
    if values and kinds <= {int}: return 'bigint' if max(map(abs, values)) >= 2**31 else 'int'
    if values and kinds <= {int, float}: return 'float'
    if not values: return {'INTEGER': 'int', 'REAL': 'float', 'DATE': 'date', 'DATETIME': 'datetime2(3)'}.get(declared, f'nvarchar(100)')
    if declared in ('DATE', 'DATETIME') and kinds == {str}:
        if all(DATE.match(v) for v in values): return 'date'
        if all(DATE.match(v) or STAMP.match(v) for v in values): return 'datetime2(3)'
    longest = max(len(str(v).encode('utf-16-le')) // 2 for v in values)
    if key and longest > 400: raise ValueError('a key column is too long to index')
    return f"nvarchar({'max' if longest > 4000 else next(n for n in (10, 50, 100, 400, 1000, 4000) if n >= longest)})"


def bird(name):
    db = sqlite3.connect(f"file:{DATA}/bird/db/{name}.sqlite?mode=ro", uri=True)
    db.text_factory = lambda b: b.decode('utf-8', 'replace')
    for (table,) in db.execute("SELECT name FROM sqlite_master WHERE type='table' AND name<>'sqlite_sequence'").fetchall():
        info = db.execute(f'PRAGMA table_info("{table}")').fetchall()
        links = {}
        for row in db.execute(f'PRAGMA foreign_key_list("{table}")'): links.setdefault(row[0], (row[2], []))[1].append((row[3], row[4]))
        yield (table, [c[1] for c in info], [c[2].upper() for c in info], [c[1] for c in sorted(info, key=lambda c: c[5]) if c[5]],
               list(links.values()), db.execute(f'SELECT * FROM "{table}"').fetchall())


def notes_for(name):
    """(table, column) -> the note BIRD's own prompt shows beside that column."""
    notes, table = {}, None
    for line in json.load(open(f'{DATA}/bird/schemas.json', encoding='utf-8'))[name].splitlines():
        if m := re.match(r'CREATE TABLE [`"]?(.+?)[`"]? \(', line): table = m[1].lower()
        elif m := re.match(r'\s*[`"](.+?)[`"] .*? -- (.+)', line): notes[table, m[1].lower()] = m[2].strip()[:300]
    return notes


def load(name, connection):
    tables, notes = list(bird(name)), []
    described = notes_for(name)
    keys = {t.lower(): [k.lower() for k in key] for t, _, _, key, _, _ in tables}
    types = {}
    for table, columns, declared, key, links, rows in tables:
        used = {c.lower() for c in key} | {a.lower() for _, pairs in links for a, _ in pairs}
        for i, c in enumerate(columns): types[table.lower(), c.lower()] = sql_type([r[i] for r in rows], declared[i], c.lower() in used)
    unknown = described.keys() - types.keys()
    if unknown: print(f'{name}: notes for columns the database does not have, skipped: {sorted(unknown)}')
    if connection is None:
        print(f'{name}: notes on {len(described)} of {len(types)} columns')
        for table, columns, *_, rows in tables: print(f"{name}.{table}: {len(rows):,} rows;", ', '.join(f"{c} {types[table.lower(), c.lower()]}" for c in columns)[:300])
        return
    import mssql_python
    with mssql_python.connect(connection, autocommit=True) as master:
        master.execute(f"IF DB_ID('{name}') IS NOT NULL BEGIN ALTER DATABASE {q(name)} SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE {q(name)} END")
        master.execute(f'CREATE DATABASE {q(name)} COLLATE {COLLATION}')
        master.execute(f'ALTER DATABASE {q(name)} SET RECOVERY SIMPLE')
        master.execute(f'ALTER DATABASE {q(name)} SET DELAYED_DURABILITY = FORCED')  # no disk flush per statement; a failed load is simply run again
    with mssql_python.connect(connection + f'Database={name};', autocommit=True) as db:
        cursor = db.cursor()
        for table, columns, _, key, _, rows in tables:
            named = [types[table.lower(), c.lower()] for c in columns]
            lower = [k.lower() for k in key]
            cursor.execute(f"CREATE TABLE {q(table)} (" + ', '.join(f"{q(c)} {t}{' NOT NULL' if c.lower() in lower else ''}" for c, t in zip(columns, named))
                           + (f", PRIMARY KEY ({', '.join(map(q, key))})" if key else '') + ')')
            text = [t.startswith('nvarchar') for t in named]
            rows = [tuple(str(v) if s and v is not None else v for v, s in zip(r, text)) for r in rows]
            if rows: cursor.bulkcopy(q(table), rows, batch_size=20000, timeout=600)
            loaded = cursor.execute(f'SELECT COUNT_BIG(*) FROM {q(table)}').fetchone()[0]
            assert loaded == len(rows), f'{table}: {loaded} of {len(rows)} rows'
            for c in columns:
                if note := described.get((table.lower(), c.lower())):
                    cursor.execute("EXEC sys.sp_addextendedproperty 'MS_Description', ?, 'SCHEMA', 'dbo', 'TABLE', ?, 'COLUMN', ?", (note, table, c))
        unique = set()
        for table, _, _, _, links, _ in tables:
            for parent, pairs in links:
                child = [a for a, _ in pairs]
                target = [b or keys[parent.lower()][i] for i, (_, b) in enumerate(pairs)]
                try:
                    if [t.lower() for t in target] != keys[parent.lower()] and (parent, *target) not in unique:
                        cursor.execute(f"ALTER TABLE {q(parent)} ADD UNIQUE ({', '.join(map(q, target))})")
                        unique.add((parent, *target))
                    cursor.execute(f"ALTER TABLE {q(table)} WITH NOCHECK ADD FOREIGN KEY ({', '.join(map(q, child))}) REFERENCES {q(parent)} ({', '.join(map(q, target))})")
                except Exception as e: notes.append(f"{table}.{','.join(child)} -> {parent}: {str(e)[-150:]}")
    print(f"{name}: {len(tables)} tables, {sum(len(t[5]) for t in tables):,} rows", *(f'\n  link left out: {n}' for n in notes))


def expected():
    questions = [json.loads(line) for line in open(f'{DATA}/bird/questions.jsonl', encoding='utf-8')]
    def run(x):
        db = sqlite3.connect(f"file:{DATA}/bird/db/{x['db_id']}.sqlite?mode=ro", uri=True)
        return {'id': x['question_id'], 'db': x['db_id'], 'difficulty': x['difficulty'], 'question': x['question'], 'evidence': x['evidence'], 'rows': db.execute(x['SQL']).fetchall()}
    with ThreadPoolExecutor(3) as pool: done = list(pool.map(run, questions))
    json.dump(done, open(f'{DATA}/bird/expected.json', 'w', encoding='utf-8'), ensure_ascii=False)
    print(len(done), 'published answers run on the original files')


if __name__ == '__main__':
    wanted = [a for a in sys.argv[1:] if not a.startswith('--')]
    names = wanted or sorted(os.path.basename(p)[:-7] for p in glob.glob(f'{DATA}/bird/db/*.sqlite'))
    server = None
    if '--plan' not in sys.argv:
        env = dict(line.strip().split('=', 1) for line in open(os.path.join(ROOT, 'test-sql.local.env')) if '=' in line)
        server = f"Server=localhost,14333;UID=sa;PWD={{{env['PASSWORD'].replace('}', '}}')}}};TrustServerCertificate=yes;"
    if not wanted or 'expected' in wanted: expected()
    for name in names if names != ['expected'] else []: load(name, server)
