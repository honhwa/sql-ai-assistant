<h1 align="center">SQL AI Assistant</h1>

<p align="center"><b>Ask your database a question in plain English. Get an answer you can check.</b></p>

<p align="center">
  <a href="#explainer"><img src="docs/media/explainer-preview.webp" width="860" alt="Animated preview: a retail chain with 250,000 customers asks which good customers it is losing. The assistant follows the tables, avoids three traps and answers: 15,522 customers and $42.7 million"></a>
</p>

<p align="center" id="explainer">
  <b>▶ Watch the three-minute explainer with sound</b>
</p>

https://github.com/user-attachments/assets/afc9f2c6-9097-4ade-b110-2993879fa614

<p align="center">
  <img alt="C#" src="https://img.shields.io/badge/C%23-.NET%2010-512BD4">
  <img alt="SQL Server" src="https://img.shields.io/badge/SQL%20Server-SSMS%2022-CC2927">
  <img alt="MCP" src="https://img.shields.io/badge/AI-MCP%20server-1D63D8">
  <img alt="Public BIRD test: 468 of 500" src="https://img.shields.io/badge/public%20BIRD%20test-468%20of%20500-1F9D67">
  <img alt="MIT license" src="https://img.shields.io/badge/license-MIT-lightgrey">
</p>

## Watch it work

One real question on a 10-million-row sample database, recorded in SQL Server Management Studio 22. The waiting time is sped up. You never have to name a table, but you can: type `@` to pick one when you want to be more specific.

<p align="center">
  <img src="docs/media/demo.webp" width="100%" alt="Looping recording of Management Studio. A question about which five stores lost the most sales is typed into the assistant. It writes a query and shows five rows. The query is then opened in the editor and run, and returns the same five rows. At the end, an optional extra: typing @ opens a list of tables to pick from.">
</p>

## The business problem

Someone in a meeting asks, "Which good customers are we losing?" The answer is in the company database, spread across dozens
of tables, and only a few people can dig it out. That leaves three bad options:

| Option | What goes wrong |
|---|---|
| Wait for the one person who knows SQL | A simple question joins a queue |
| Write a rough query yourself | SQL can be slightly wrong and still run. Nobody sees an error, only a wrong number |
| Paste it into a chatbot | It has never seen your tables, so it guesses |

This assistant sits inside SQL Server Management Studio, the app many teams already use for Microsoft databases. You ask in
plain English. It studies your tables, writes the query, **runs it on your real data**, and shows the answer with the query
behind it, so you can defend the number.

## See it on a big company

The sample company is a made-up retail chain: **250,000 customers, 1.5 million orders, 44 linked tables, 10 million rows.**

> Which good customers are we losing? They spent $2,000 or more on completed orders from September 2025 through August 2026,
> after discounts and refunds, and have no completed order since. By region of their primary address: how many, what they
> spent, and how many have an open support ticket.

**30 seconds later:** 15,522 good customers gone quiet, worth $42.7 million a year. 2,951 of them are still waiting on support,
so that is who to call first.

![The assistant's real answer: notes on how it counted discounts and refunds, then a table of lost customers, spend and open tickets for five regions](docs/pane-big-answer.png)

*The real answer in the app. Every number matches a separate check, to the cent. It also says how it counted, without being
asked.*

### Why that question is hard

A rushed query runs with no errors and says **$65.1 million**. It is wrong by $22 million, because three traps are hiding in the
tables:

| Trap | What goes wrong | One mistake alone gives | Right |
|---|---|---|---|
| **Old addresses** | Some customers moved, so they have two. Link both and they count twice | 18,707 customers | 15,522 |
| **Refunds** | Leave them out and you count money that was given back | $47.9 million | $42.7 million |
| **Support tickets** | Two open tickets double that customer's spend | $44.9 million | $42.7 million |

### What it does before it answers

1. **Reads the map.** Every table and column, its type, and whether it can be empty. Here it needed 8 of the 44 tables.
2. **Follows the keys.** A primary key makes each row one of a kind. A foreign key links an order to its items and refunds, and
   a customer to an address, a state and a region.
3. **Looks for traps.** Rows that repeat, rows that vanish, missing values, ties, month-end dates.
4. **Runs the query and reads the result** before it shows you anything.

It also fixes broken queries, explains why rows are missing, and answers from a pasted screenshot (with Claude).

## How good is it?

One good answer proves nothing, so it took a public test: [BIRD Mini-Dev](https://huggingface.co/datasets/birdsql/bird_mini_dev),
500 questions on 11 databases. Other people wrote the questions and the right answers, so the test was not made to suit this tool.

![468 of 500 public BIRD questions right, shown by database](docs/media/accuracy.png)

**It got 468 of 500 right (93.6%)**, usually in about 12 seconds a question.

- **One try.** Each question was asked once, with the hint that comes with it. This is the first full run, and nothing was
  tuned on the test.
- **Strict scoring.** The rows must match the test's own answer. Six of the 32 misses had the right figures in a different
  layout, and they still count as wrong. [Every miss is listed](test/eval/results/bird-mini-dev.md).
- **For scale,** the test's authors [list 90.0%](https://huggingface.co/datasets/birdsql/bird_mini_dev) for Claude Opus 5.5 and
  88.0% for GPT-6.1 Sol, each writing SQLite queries from one fixed prompt. This run used SQL Server, a newer model
  (Claude Opus 5.6) and tools that let it check its work, so it is not an official ranking.
- **What it can't show.** BIRD is public, so a model may have seen some of its questions before. Your own database will be
  different too, so check answers that matter.

**The store example** has its own smaller test on generated data, 118 questions, which is the one in the video. It got all
118 right in three full runs, but its questions were written for this project, so trust the public score more. On five harder
questions about the big company, the first try got 4: the fifth had the right customers but was $4 off in $42.7 million,
because SQL Server quietly rounds some sums. After a fix, the next three tries got all 15 right. Every answer is published:
[run 1](test/eval/results/new-first-run.md), [run 2](test/eval/results/new-second-run.md), [run 3](test/eval/results/new.md),
[big company, first try](test/eval/results/new-large-first-run.md), [after the fix](test/eval/results/new-large.md).

**No subscription?** It can also run on a free model on your own computer, but that makes far more mistakes. In an earlier,
smaller test on sample data, `qwen3:8b` got [18 of 39 right](test/eval/results/new-local-qwen3-8b.md) at about 47 seconds each. Claude got all 39.

## Does it use my real data?

Yes, whenever it can. The label above each query tells you exactly what happened, and it comes from what the program did, not
from what the AI says.

| Label | In plain words | When |
|---|---|---|
| **Ran** | It ran on your real tables | Questions about your database |
| **Tested on sample data** | It made a few temporary rows, tried the query on them, then threw them away | The tables exist only in your question, like a homework problem |
| **Compiles, not run** | The database confirmed the query is valid, but nothing ran | Queries that would change data |
| **Not run** | Nobody checked it. Read it before you use it | Rare |

**Big tables:** it never copies your table. The database does the work and sends back up to 200 rows by default, never more
than 1,000, and a query is stopped after 60 seconds. A heavy question can still make the database read a whole large table, so
be careful on a busy server.

**It can't change anything on its own.** Any change opens a window with the exact statement, and nothing runs unless you click Run.

> Personal project by [Mobasher Shalabi](https://github.com/mobashershalabi), built with AI assistance (Claude Code).
> What may come next is in the [roadmap](ROADMAP.md).

---

# For developers

## How it works

An MCP server (C#, .NET 10) gives the AI six database tools. An SSMS 22 extension (C#, WPF) is the chat window.

<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/media/how-it-works-dark.svg">
    <img src="docs/media/how-it-works-light.svg" width="100%" alt="Looping animation. Your question goes from the SSMS pane to Claude Code, which writes a query with Claude or a local model. The query passes through the MCP server and a safety gate to SQL Server, and the answer comes back to you. A change to your data stops at an approval window until you click Run.">
  </picture>
</p>

| Tool | What it does | Can it change data? |
|---|---|---|
| `get_schema` | Tables, columns, types, keys, procedure definitions | No |
| `run_select_query` | Runs one `SELECT` and returns rows with warnings | No |
| `check_query` | Compiles SQL against the real objects without running it | No |
| `test_query` | Runs a `SELECT` on `#temp` sample data, then rolls back | No |
| `explain_query` | Returns the estimated plan | No |
| `run_write_query` | Runs everything else, in one transaction where SQL Server allows it | Only after you approve |

The gate uses Microsoft's own T-SQL parser (ScriptDom), not keyword matching. It also rejects reads that can cause
changes or reach outside the database, such as `OPENQUERY`, `OPENROWSET`, `NEXT VALUE FOR` and the functions that open files
or network paths. Real tables disguised as `#temp` tables by an alias are caught too, and so are invisible characters that could
hide part of a change from the approval window.

It also warns about SQL that runs but is wrong, such as `= NULL`, `NOT IN` over a nullable subquery, or a `LEFT JOIN` undone by
its `WHERE` clause. Type `@` in the chat to point at a table, view, procedure or function.

## Install

You need Windows, SSMS 22, the [.NET 10 SDK](https://dotnet.microsoft.com/download) and
[Claude Code](https://claude.com/claude-code). Sign in to Claude Code to use Claude, or skip that and use local AI (below).
Close SSMS, then:

```powershell
powershell -ExecutionPolicy Bypass -File install.ps1
```

Open SSMS, select a server or database in Object Explorer, and choose **Tools > SQL AI Assistant**.

To use the tools from Claude Code in a terminal as well, add a connection:

```powershell
powershell -ExecutionPolicy Bypass -File install.ps1 -Connection "Server=localhost;Database=master;Integrated Security=true;TrustServerCertificate=true"
```

## Use local AI (no subscription)

![The setup card listing the models installed in Ollama](docs/local-ai-setup.png)

1. Open the model list at the top of the pane and choose **Set up local AI…**
2. Follow the one step it shows: get [Ollama](https://ollama.com/download), start it, download a model, or pick one you have.

The Claude Code program still runs the conversation, but it needs no account in this mode. Any Ollama model that supports
tools can be picked. `qwen3:8b` (about 5 GB) is the one tested, on a GTX 1660 with 6 GB. It is fine for simple lookups, often gets
multi-step questions wrong, and cannot read screenshots.

## Privacy and safety

- **With Claude:** your schema, questions, query results and pasted screenshots are sent to Anthropic through your own Claude Code login. Do not use it on data you may not share.
- **With local AI:** they go to Ollama on this computer. Ollama's cloud models are left out of the list, and a chat is never carried over between local AI and Claude.
- The tools run with your SQL login's permissions. Use a read-only login for anything important; the gate is a second layer, not a replacement.
- The pane passes the connection string to the server in an environment variable and does not save it. The `-Connection` option is different: Claude Code stores that string in `~/.claude.json`, so prefer Integrated Security.
- Approved and denied writes are logged, with the full SQL, in `%LOCALAPPDATA%\SqlClaudeAgent\logs`.

## Tests

```powershell
# No database needed
dotnet run --project src/SqlAgent.Mcp -c Release -- --self-test
dotnet run --project test/SqlAgent.Tests -c Release -- unit

# These need a throwaway SQL Server. They drop and recreate the databases EvalShop, EvalMarket and EvalMarketHidden.
docker run -d --name sqlagent-test -e ACCEPT_EULA=Y -e MSSQL_SA_PASSWORD=<your-password> -p 14333:1433 mcr.microsoft.com/mssql/server:2022-latest
Copy-Item test/test-sql.local.env.example test/test-sql.local.env   # then set the same password
dotnet publish src/SqlAgent.Mcp -c Release -o artifacts/mcp
dotnet run --project test/SqlAgent.Tests -c Release -- live --server artifacts/mcp
dotnet run --project test/SqlAgent.Tests -c Release -- eval --gold --quiet   # checks the test itself, no AI
dotnet run --project test/SqlAgent.Tests -c Release -- eval         # uses Claude and the installed server

# The public test: download the files listed at the top of test/public/load.py, load them, then:
dotnet run --project test/SqlAgent.Tests -c Release -- eval --bird --gold --server <full path>/artifacts/mcp   # no AI
dotnet run --project test/SqlAgent.Tests -c Release -- eval --bird --server <full path>/artifacts/mcp          # uses Claude

# The big company: build it once (about 8 minutes, 1 GB) by running test/seed-retailchain.sql, then:
dotnet run --project test/SqlAgent.Tests -c Release -- eval --large
```

`live` drives the real MCP server over stdio. `eval` asks the 118 questions on generated data through the
same code the pane uses, and `--bird` asks the 500 public ones.

## Known limits

- Microsoft Entra (Azure AD) logins are not supported yet.
- Answers appear when complete; there is no streaming and no history of past chats.
- The extension is not signed and has no prebuilt download. You build it from source.

## License

[MIT](LICENSE). Dependencies are listed in [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
This project is not affiliated with Anthropic or Microsoft.

## Data

The retail chain and the 118-question test use generated data. The 500-question test is
[BIRD Mini-Dev](https://huggingface.co/datasets/birdsql/bird_mini_dev), CC BY-SA 4.0, and is not included here.
