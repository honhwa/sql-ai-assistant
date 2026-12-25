# BIRD Mini-Dev on SQL Server: first full run

Questions, hints and expected rows: [BIRD Mini-Dev](https://huggingface.co/datasets/birdsql/bird_mini_dev), 2026-10-28 revision, CC BY-SA 4.0. The databases were moved from SQLite to SQL Server by `test/public/load.py`. Each question was asked once, and nothing was tuned on this test. It paused once at question 126 for a usage limit and then carried on.

The 32 misses, read one by one:

- 6 have the right figures in another layout: one row instead of two (273, 395, 456), Yes/No instead of 1/0 (37), capital letters (239), an extra row with zero (483).
- 3 turned race times from UTC into local time where BIRD reads them as local already (259, 288, 290).
- 1 comes from the move to SQL Server, which ignores upper and lower case here (140).
- 22 return other rows or numbers than BIRD expects.

All 32 count as wrong in the score.

Run 2026-12-24 19:34. 468 of 500 cases passed (94%).

Model: claude-opus-5-6 (500).

| Skill | Passed | Median seconds | Median words outside code | Tool calls per case |
|---|---|---|---|---|
| california_schools | 47/49 | 15.8 | 38 | 2.8 |
| card_games | 64/69 | 11.3 | 34 | 2.9 |
| codebase_community | 28/31 | 10.6 | 34 | 2.4 |
| debit_card_specializing | 13/14 | 12.3 | 42 | 2.5 |
| european_football_2 | 31/31 | 11.1 | 30 | 2.5 |
| financial | 42/46 | 12.0 | 31 | 2.6 |
| formula_1 | 49/55 | 12.8 | 33 | 2.8 |
| student_club | 36/37 | 12.7 | 30 | 2.4 |
| superhero | 49/50 | 11.7 | 33 | 2.5 |
| thrombosis_prediction | 78/86 | 13.3 | 38 | 3.0 |
| toxicology | 31/32 | 11.2 | 22 | 2.3 |
| all | 468/500 | 12.5 | 34 | 2.7 |

Total cost reported by Claude Code: $38.18.

| Case | Result | Seconds | Words | Verdict |
|---|---|---|---|---|
| bird-000 | pass | 14.6 | 14 | same rows |
| bird-001 | pass | 16.5 | 24 | same rows |
| bird-002 | pass | 15.7 | 26 | same rows |
| bird-003 | pass | 14.0 | 26 | same rows |
| bird-004 | pass | 15.8 | 27 | same rows |
| bird-005 | pass | 17.4 | 39 | same rows |
| bird-006 | pass | 15.7 | 17 | same rows |
| bird-007 | pass | 14.6 | 14 | same rows |
| bird-008 | pass | 16.7 | 13 | same rows |
| bird-009 | pass | 14.5 | 43 | same rows |
| bird-010 | pass | 13.3 | 38 | same rows |
| bird-011 | pass | 20.9 | 35 | same rows |
| bird-012 | pass | 16.6 | 63 | same rows |
| bird-013 | pass | 12.7 | 35 | same rows |
| bird-014 | **FAIL** | 21.5 | 29 | rows differ (2 expected, 24 returned) |
| bird-015 | pass | 13.6 | 40 | same rows |
| bird-016 | pass | 11.7 | 41 | same rows |
| bird-017 | pass | 9.8 | 49 | same rows |
| bird-018 | pass | 12.5 | 28 | same rows |
| bird-019 | pass | 16.0 | 36 | same rows |
| bird-020 | pass | 22.5 | 67 | same rows |
| bird-021 | pass | 10.8 | 23 | same rows |
| bird-022 | pass | 8.1 | 38 | same rows |
| bird-023 | pass | 14.8 | 63 | same rows |
| bird-024 | pass | 19.9 | 68 | same rows |
| bird-025 | pass | 16.8 | 68 | same rows |
| bird-026 | pass | 14.1 | 40 | same rows |
| bird-027 | pass | 16.8 | 30 | same rows |
| bird-028 | pass | 32.9 | 49 | same rows |
| bird-029 | pass | 17.8 | 43 | same rows |
| bird-030 | pass | 12.7 | 49 | same rows |
| bird-031 | pass | 14.3 | 50 | same rows |
| bird-032 | pass | 16.9 | 76 | same rows |
| bird-033 | pass | 10.3 | 12 | same rows |
| bird-034 | pass | 10.4 | 32 | same rows |
| bird-035 | pass | 13.0 | 86 | same rows |
| bird-036 | pass | 23.6 | 69 | same rows |
| bird-037 | **FAIL** | 22.8 | 40 | rows differ (1 expected, 1 returned) |
| bird-038 | pass | 18.9 | 27 | same rows |
| bird-039 | pass | 15.1 | 34 | same rows |
| bird-040 | pass | 40.6 | 81 | same rows |
| bird-041 | pass | 22.6 | 35 | same rows |
| bird-042 | pass | 20.6 | 30 | same rows |
| bird-043 | pass | 18.9 | 40 | same rows |
| bird-044 | pass | 14.7 | 40 | same rows |
| bird-045 | pass | 15.9 | 58 | same rows |
| bird-046 | pass | 22.4 | 59 | same rows |
| bird-047 | pass | 17.0 | 23 | same rows |
| bird-048 | pass | 14.9 | 35 | same rows |
| bird-049 | pass | 11.8 | 10 | same rows |
| bird-050 | pass | 16.4 | 30 | same rows |
| bird-051 | pass | 16.5 | 35 | same rows |
| bird-052 | **FAIL** | 19.9 | 29 | rows differ (1 expected, 1 returned) |
| bird-053 | pass | 18.2 | 13 | same rows |
| bird-054 | pass | 8.6 | 0 | same rows |
| bird-055 | pass | 8.7 | 19 | same rows |
| bird-056 | pass | 11.0 | 5 | same rows |
| bird-057 | pass | 14.6 | 18 | same rows |
| bird-058 | pass | 13.4 | 17 | same rows |
| bird-059 | pass | 8.8 | 31 | same rows |
| bird-060 | pass | 9.0 | 28 | same rows |
| bird-061 | pass | 10.4 | 13 | same rows |
| bird-062 | **FAIL** | 20.3 | 61 | rows differ (1 expected, 1 returned) |
| bird-063 | pass | 8.5 | 37 | same rows |
| bird-064 | pass | 8.8 | 41 | same rows |
| bird-065 | pass | 11.0 | 34 | same rows |
| bird-066 | pass | 10.9 | 28 | same rows |
| bird-067 | pass | 13.5 | 34 | same rows |
| bird-068 | pass | 10.1 | 24 | same rows |
| bird-069 | pass | 14.2 | 57 | same rows |
| bird-070 | pass | 10.2 | 36 | same rows |
| bird-071 | pass | 11.1 | 22 | same rows |
| bird-072 | pass | 9.5 | 31 | same rows |
| bird-073 | pass | 17.8 | 43 | same rows |
| bird-074 | pass | 7.9 | 23 | same rows |
| bird-075 | pass | 13.5 | 59 | same rows |
| bird-076 | pass | 8.8 | 23 | same rows |
| bird-077 | pass | 9.2 | 13 | same rows |
| bird-078 | pass | 9.0 | 44 | same rows |
| bird-079 | pass | 9.9 | 43 | same rows |
| bird-080 | pass | 10.1 | 46 | same rows |
| bird-081 | pass | 12.6 | 53 | same rows |
| bird-082 | pass | 11.3 | 40 | same rows |
| bird-083 | pass | 16.4 | 55 | same rows |
| bird-084 | pass | 15.6 | 49 | same rows |
| bird-085 | pass | 14.2 | 36 | same rows |
| bird-086 | pass | 12.5 | 43 | same rows |
| bird-087 | pass | 10.3 | 39 | same rows |
| bird-088 | pass | 14.6 | 47 | same rows |
| bird-089 | pass | 10.0 | 53 | same rows |
| bird-090 | pass | 8.3 | 54 | same rows |
| bird-091 | pass | 7.9 | 32 | same rows |
| bird-092 | pass | 11.9 | 34 | same rows |
| bird-093 | **FAIL** | 9.8 | 49 | rows differ (1 expected, 1 returned) |
| bird-094 | pass | 13.5 | 36 | same rows |
| bird-095 | pass | 7.2 | 20 | same rows |
| bird-096 | pass | 8.7 | 24 | same rows |
| bird-097 | pass | 10.8 | 24 | same rows |
| bird-098 | pass | 12.6 | 28 | same rows |
| bird-099 | pass | 8.4 | 25 | same rows |
| bird-100 | pass | 13.1 | 12 | same rows |
| bird-101 | pass | 9.6 | 29 | same rows |
| bird-102 | pass | 12.1 | 33 | same rows |
| bird-103 | pass | 10.3 | 49 | same rows |
| bird-104 | pass | 10.2 | 17 | same rows |
| bird-105 | pass | 13.9 | 46 | same rows |
| bird-106 | pass | 9.7 | 21 | same rows |
| bird-107 | **FAIL** | 24.5 | 56 | rows differ (96 expected, 96 returned) |
| bird-108 | pass | 14.7 | 39 | same rows |
| bird-109 | pass | 16.5 | 40 | same rows |
| bird-110 | pass | 14.5 | 30 | same rows |
| bird-111 | pass | 11.6 | 49 | same rows |
| bird-112 | pass | 12.0 | 42 | same rows |
| bird-113 | pass | 13.9 | 39 | same rows |
| bird-114 | pass | 15.2 | 44 | same rows |
| bird-115 | **FAIL** | 26.3 | 35 | rows differ (1 expected, 1 returned) |
| bird-116 | pass | 9.8 | 25 | same rows |
| bird-117 | pass | 13.9 | 41 | same rows |
| bird-118 | pass | 10.6 | 8 | same rows |
| bird-119 | pass | 16.6 | 17 | same rows |
| bird-120 | pass | 9.3 | 29 | same rows |
| bird-121 | pass | 19.1 | 23 | same rows |
| bird-122 | pass | 7.5 | 13 | same rows |
| bird-123 | pass | 6.6 | 11 | same rows |
| bird-124 | pass | 10.1 | 0 | same rows |
| bird-125 | pass | 9.3 | 13 | same rows |
| bird-126 | pass | 15.2 | 37 | same rows |
| bird-127 | pass | 14.3 | 38 | same rows |
| bird-128 | pass | 14.8 | 27 | same rows |
| bird-129 | pass | 14.3 | 49 | same rows |
| bird-130 | pass | 16.4 | 41 | same rows |
| bird-131 | pass | 9.3 | 24 | same rows |
| bird-132 | **FAIL** | 29.1 | 79 | rows differ (1 expected, 1 returned) |
| bird-133 | pass | 10.6 | 31 | same rows |
| bird-134 | pass | 8.9 | 34 | same rows |
| bird-135 | pass | 9.6 | 29 | same rows |
| bird-136 | pass | 12.1 | 50 | same rows |
| bird-137 | pass | 13.1 | 31 | same rows |
| bird-138 | pass | 9.5 | 45 | same rows |
| bird-139 | pass | 9.3 | 41 | same rows |
| bird-140 | **FAIL** | 13.3 | 47 | rows differ (1 expected, 1 returned) |
| bird-141 | pass | 10.6 | 34 | same rows |
| bird-142 | pass | 10.2 | 49 | same rows |
| bird-143 | pass | 18.6 | 62 | same rows |
| bird-144 | pass | 12.0 | 28 | same rows |
| bird-145 | pass | 8.2 | 42 | same rows |
| bird-146 | pass | 13.1 | 48 | same rows |
| bird-147 | pass | 9.7 | 34 | same rows |
| bird-148 | **FAIL** | 20.0 | 54 | rows differ (1 expected, 1 returned) |
| bird-149 | pass | 15.8 | 48 | same rows |
| bird-150 | pass | 18.8 | 34 | same rows |
| bird-151 | pass | 14.4 | 44 | same rows |
| bird-152 | **FAIL** | 14.7 | 42 | rows differ (1 expected, 1 returned) |
| bird-153 | pass | 11.5 | 36 | same rows |
| bird-154 | pass | 10.6 | 35 | same rows |
| bird-155 | pass | 10.0 | 28 | same rows |
| bird-156 | pass | 10.2 | 40 | same rows |
| bird-157 | pass | 12.3 | 68 | same rows |
| bird-158 | pass | 13.9 | 39 | same rows |
| bird-159 | pass | 7.1 | 40 | same rows |
| bird-160 | pass | 12.5 | 62 | same rows |
| bird-161 | pass | 9.0 | 47 | same rows |
| bird-162 | pass | 9.7 | 54 | same rows |
| bird-163 | pass | 10.0 | 13 | same rows |
| bird-164 | pass | 9.1 | 17 | same rows |
| bird-165 | pass | 8.5 | 0 | same rows |
| bird-166 | pass | 6.8 | 0 | same rows |
| bird-167 | pass | 11.4 | 24 | same rows |
| bird-168 | pass | 9.5 | 15 | same rows |
| bird-169 | pass | 10.6 | 13 | same rows |
| bird-170 | pass | 7.8 | 13 | same rows |
| bird-171 | pass | 9.0 | 36 | same rows |
| bird-172 | pass | 11.6 | 27 | same rows |
| bird-173 | pass | 9.1 | 35 | same rows |
| bird-174 | pass | 26.9 | 45 | same rows |
| bird-175 | pass | 10.7 | 36 | same rows |
| bird-176 | pass | 18.4 | 34 | same rows |
| bird-177 | pass | 13.4 | 42 | same rows |
| bird-178 | pass | 8.0 | 41 | same rows |
| bird-179 | pass | 11.1 | 30 | same rows |
| bird-180 | pass | 10.1 | 30 | same rows |
| bird-181 | pass | 17.0 | 19 | same rows |
| bird-182 | pass | 9.8 | 36 | same rows |
| bird-183 | pass | 21.8 | 25 | same rows |
| bird-184 | pass | 17.8 | 38 | same rows |
| bird-185 | pass | 8.5 | 20 | same rows |
| bird-186 | pass | 10.4 | 37 | same rows |
| bird-187 | pass | 17.0 | 41 | same rows |
| bird-188 | pass | 13.6 | 52 | same rows |
| bird-189 | pass | 16.6 | 49 | same rows |
| bird-190 | pass | 15.2 | 30 | same rows |
| bird-191 | pass | 12.4 | 26 | same rows |
| bird-192 | pass | 12.3 | 9 | same rows |
| bird-193 | pass | 21.3 | 42 | same rows |
| bird-194 | pass | 11.5 | 41 | same rows |
| bird-195 | pass | 9.5 | 8 | same rows |
| bird-196 | pass | 9.4 | 18 | same rows |
| bird-197 | pass | 13.8 | 11 | same rows |
| bird-198 | pass | 10.8 | 0 | same rows |
| bird-199 | pass | 10.1 | 21 | same rows |
| bird-200 | pass | 8.4 | 25 | same rows |
| bird-201 | pass | 11.3 | 39 | same rows |
| bird-202 | pass | 7.7 | 21 | same rows |
| bird-203 | pass | 9.4 | 20 | same rows |
| bird-204 | **FAIL** | 11.0 | 42 | rows differ (1 expected, 1 returned) |
| bird-205 | pass | 13.6 | 49 | same rows |
| bird-206 | pass | 12.0 | 66 | same rows |
| bird-207 | pass | 9.9 | 43 | same rows |
| bird-208 | pass | 10.9 | 54 | same rows |
| bird-209 | pass | 8.8 | 39 | same rows |
| bird-210 | pass | 8.5 | 14 | same rows |
| bird-211 | pass | 12.3 | 47 | same rows |
| bird-212 | pass | 16.5 | 31 | same rows |
| bird-213 | pass | 19.9 | 34 | same rows |
| bird-214 | **FAIL** | 22.2 | 66 | rows differ (1 expected, 11 returned) |
| bird-215 | pass | 10.3 | 47 | same rows |
| bird-216 | pass | 15.7 | 22 | same rows |
| bird-217 | pass | 12.7 | 17 | same rows |
| bird-218 | pass | 11.3 | 17 | same rows |
| bird-219 | pass | 22.3 | 44 | same rows |
| bird-220 | pass | 12.8 | 26 | same rows |
| bird-221 | pass | 15.8 | 27 | same rows |
| bird-222 | pass | 24.7 | 38 | same rows |
| bird-223 | pass | 13.2 | 26 | same rows |
| bird-224 | pass | 9.9 | 19 | same rows |
| bird-225 | **FAIL** | 14.7 | 41 | rows differ (21 expected, 21 returned) |
| bird-226 | pass | 9.6 | 25 | same rows |
| bird-227 | pass | 10.2 | 24 | same rows |
| bird-228 | pass | 11.8 | 45 | same rows |
| bird-229 | pass | 12.8 | 55 | same rows |
| bird-230 | pass | 23.4 | 28 | same rows |
| bird-231 | pass | 12.6 | 46 | same rows |
| bird-232 | pass | 10.0 | 31 | same rows |
| bird-233 | pass | 25.4 | 31 | same rows |
| bird-234 | pass | 24.7 | 22 | same rows |
| bird-235 | pass | 20.0 | 27 | same rows |
| bird-236 | pass | 14.3 | 39 | same rows |
| bird-237 | pass | 10.8 | 48 | same rows |
| bird-238 | pass | 11.8 | 59 | same rows |
| bird-239 | **FAIL** | 12.1 | 31 | rows differ (2 expected, 2 returned) |
| bird-240 | pass | 11.1 | 18 | same rows |
| bird-241 | pass | 10.5 | 36 | same rows |
| bird-242 | pass | 10.2 | 30 | same rows |
| bird-243 | pass | 11.3 | 34 | same rows |
| bird-244 | pass | 16.0 | 18 | same rows |
| bird-245 | **FAIL** | 15.1 | 26 | rows differ (25 expected, 25 returned) |
| bird-246 | pass | 7.4 | 34 | same rows |
| bird-247 | pass | 8.8 | 31 | same rows |
| bird-248 | pass | 9.1 | 8 | same rows |
| bird-249 | pass | 10.3 | 23 | same rows |
| bird-250 | pass | 11.9 | 16 | same rows |
| bird-251 | pass | 12.5 | 72 | same rows |
| bird-252 | pass | 12.2 | 34 | same rows |
| bird-253 | pass | 17.4 | 52 | same rows |
| bird-254 | pass | 14.0 | 50 | same rows |
| bird-255 | pass | 11.2 | 8 | same rows |
| bird-256 | pass | 11.8 | 33 | same rows |
| bird-257 | pass | 15.4 | 19 | same rows |
| bird-258 | pass | 11.5 | 28 | same rows |
| bird-259 | **FAIL** | 21.9 | 60 | rows differ (1 expected, 1 returned) |
| bird-260 | pass | 11.8 | 21 | same rows |
| bird-261 | pass | 16.2 | 33 | same rows |
| bird-262 | pass | 13.1 | 29 | same rows |
| bird-263 | pass | 12.1 | 60 | same rows |
| bird-264 | pass | 11.7 | 52 | same rows |
| bird-265 | pass | 15.8 | 40 | same rows |
| bird-266 | pass | 10.9 | 32 | same rows |
| bird-267 | pass | 19.9 | 30 | same rows |
| bird-268 | pass | 13.6 | 54 | same rows |
| bird-269 | pass | 16.7 | 50 | same rows |
| bird-270 | pass | 11.0 | 43 | same rows |
| bird-271 | pass | 12.2 | 11 | same rows |
| bird-272 | pass | 14.8 | 23 | same rows |
| bird-273 | **FAIL** | 12.8 | 33 | rows differ (2 expected, 1 returned) |
| bird-274 | pass | 11.7 | 26 | same rows |
| bird-275 | pass | 12.7 | 33 | same rows |
| bird-276 | pass | 19.4 | 33 | same rows |
| bird-277 | pass | 14.4 | 40 | same rows |
| bird-278 | pass | 11.2 | 24 | same rows |
| bird-279 | pass | 17.3 | 36 | same rows |
| bird-280 | pass | 10.7 | 33 | same rows |
| bird-281 | pass | 13.5 | 11 | same rows |
| bird-282 | pass | 15.6 | 66 | same rows |
| bird-283 | pass | 14.2 | 7 | same rows |
| bird-284 | pass | 12.6 | 18 | same rows |
| bird-285 | pass | 13.5 | 34 | same rows |
| bird-286 | pass | 17.8 | 63 | same rows |
| bird-287 | pass | 10.6 | 19 | same rows |
| bird-288 | **FAIL** | 17.2 | 71 | rows differ (4 expected, 10 returned) |
| bird-289 | pass | 13.3 | 45 | same rows |
| bird-290 | **FAIL** | 48.8 | 115 | rows differ (1 expected, 1 returned) |
| bird-291 | pass | 13.7 | 33 | same rows |
| bird-292 | pass | 12.0 | 20 | same rows |
| bird-293 | pass | 13.8 | 30 | same rows |
| bird-294 | **FAIL** | 17.8 | 60 | rows differ (1 expected, 1 returned) |
| bird-295 | pass | 10.0 | 33 | same rows |
| bird-296 | pass | 12.9 | 27 | same rows |
| bird-297 | pass | 7.7 | 11 | same rows |
| bird-298 | pass | 10.2 | 17 | same rows |
| bird-299 | pass | 12.8 | 27 | same rows |
| bird-300 | pass | 7.9 | 0 | same rows |
| bird-301 | pass | 8.1 | 0 | same rows |
| bird-302 | pass | 14.9 | 19 | same rows |
| bird-303 | pass | 13.8 | 27 | same rows |
| bird-304 | pass | 12.7 | 27 | same rows |
| bird-305 | pass | 12.4 | 32 | same rows |
| bird-306 | pass | 12.2 | 36 | same rows |
| bird-307 | pass | 10.4 | 34 | same rows |
| bird-308 | pass | 11.0 | 10 | same rows |
| bird-309 | pass | 11.7 | 50 | same rows |
| bird-310 | pass | 12.6 | 75 | same rows |
| bird-311 | pass | 17.6 | 39 | same rows |
| bird-312 | pass | 11.0 | 28 | same rows |
| bird-313 | pass | 12.3 | 38 | same rows |
| bird-314 | pass | 14.3 | 29 | same rows |
| bird-315 | pass | 13.5 | 30 | same rows |
| bird-316 | pass | 14.6 | 50 | same rows |
| bird-317 | pass | 13.1 | 33 | same rows |
| bird-318 | **FAIL** | 15.1 | 59 | rows differ (1 expected, 1 returned) |
| bird-319 | pass | 9.5 | 21 | same rows |
| bird-320 | pass | 17.2 | 59 | same rows |
| bird-321 | pass | 13.0 | 41 | same rows |
| bird-322 | pass | 11.1 | 14 | same rows |
| bird-323 | pass | 11.3 | 46 | same rows |
| bird-324 | pass | 19.7 | 34 | same rows |
| bird-325 | pass | 11.1 | 39 | same rows |
| bird-326 | pass | 13.1 | 30 | same rows |
| bird-327 | pass | 15.5 | 27 | same rows |
| bird-328 | pass | 12.7 | 11 | same rows |
| bird-329 | pass | 14.6 | 32 | same rows |
| bird-330 | pass | 20.5 | 35 | same rows |
| bird-331 | pass | 8.7 | 25 | same rows |
| bird-332 | pass | 10.9 | 23 | same rows |
| bird-333 | pass | 10.3 | 10 | same rows |
| bird-334 | pass | 15.0 | 33 | same rows |
| bird-335 | pass | 11.3 | 13 | same rows |
| bird-336 | pass | 9.8 | 25 | same rows |
| bird-337 | pass | 9.6 | 19 | same rows |
| bird-338 | pass | 13.8 | 40 | same rows |
| bird-339 | pass | 10.8 | 21 | same rows |
| bird-340 | pass | 12.9 | 25 | same rows |
| bird-341 | pass | 8.5 | 8 | same rows |
| bird-342 | pass | 9.8 | 13 | same rows |
| bird-343 | pass | 16.8 | 37 | same rows |
| bird-344 | pass | 13.7 | 15 | same rows |
| bird-345 | pass | 9.9 | 71 | same rows |
| bird-346 | **FAIL** | 11.3 | 32 | rows differ (1 expected, 1 returned) |
| bird-347 | pass | 12.2 | 52 | same rows |
| bird-348 | pass | 14.9 | 36 | same rows |
| bird-349 | pass | 16.5 | 42 | same rows |
| bird-350 | pass | 12.8 | 57 | same rows |
| bird-351 | pass | 10.3 | 10 | same rows |
| bird-352 | pass | 9.8 | 25 | same rows |
| bird-353 | pass | 14.5 | 29 | same rows |
| bird-354 | pass | 12.1 | 7 | same rows |
| bird-355 | pass | 13.0 | 32 | same rows |
| bird-356 | pass | 10.1 | 32 | same rows |
| bird-357 | pass | 12.3 | 49 | same rows |
| bird-358 | pass | 9.5 | 54 | same rows |
| bird-359 | pass | 9.7 | 27 | same rows |
| bird-360 | pass | 11.7 | 48 | same rows |
| bird-361 | pass | 13.0 | 58 | same rows |
| bird-362 | pass | 11.3 | 30 | same rows |
| bird-363 | pass | 10.9 | 38 | same rows |
| bird-364 | pass | 11.4 | 17 | same rows |
| bird-365 | pass | 23.9 | 73 | same rows |
| bird-366 | pass | 10.9 | 37 | same rows |
| bird-367 | pass | 10.2 | 40 | same rows |
| bird-368 | pass | 10.8 | 36 | same rows |
| bird-369 | pass | 11.6 | 38 | same rows |
| bird-370 | pass | 9.5 | 28 | same rows |
| bird-371 | pass | 11.6 | 40 | same rows |
| bird-372 | pass | 11.5 | 43 | same rows |
| bird-373 | pass | 14.3 | 39 | same rows |
| bird-374 | pass | 13.9 | 20 | same rows |
| bird-375 | pass | 13.0 | 21 | same rows |
| bird-376 | pass | 15.2 | 26 | same rows |
| bird-377 | pass | 15.3 | 31 | same rows |
| bird-378 | pass | 18.7 | 43 | same rows |
| bird-379 | pass | 12.4 | 38 | same rows |
| bird-380 | pass | 13.6 | 50 | same rows |
| bird-381 | pass | 11.9 | 39 | same rows |
| bird-382 | pass | 12.8 | 27 | same rows |
| bird-383 | pass | 14.4 | 34 | same rows |
| bird-384 | **FAIL** | 10.9 | 46 | rows differ (1 expected, 1 returned) |
| bird-385 | pass | 9.5 | 10 | same rows |
| bird-386 | pass | 11.0 | 0 | same rows |
| bird-387 | **FAIL** | 12.3 | 47 | rows differ (1 expected, 1 returned) |
| bird-388 | pass | 10.3 | 37 | same rows |
| bird-389 | pass | 18.7 | 36 | same rows |
| bird-390 | pass | 10.8 | 32 | same rows |
| bird-391 | pass | 16.6 | 25 | same rows |
| bird-392 | pass | 16.9 | 60 | same rows |
| bird-393 | pass | 16.0 | 57 | same rows |
| bird-394 | pass | 17.1 | 60 | same rows |
| bird-395 | **FAIL** | 18.5 | 51 | rows differ (2 expected, 1 returned) |
| bird-396 | pass | 13.3 | 46 | same rows |
| bird-397 | pass | 15.6 | 54 | same rows |
| bird-398 | pass | 10.4 | 47 | same rows |
| bird-399 | pass | 11.7 | 33 | same rows |
| bird-400 | **FAIL** | 26.9 | 55 | rows differ (1 expected, 1 returned) |
| bird-401 | pass | 9.9 | 42 | same rows |
| bird-402 | pass | 13.0 | 19 | same rows |
| bird-403 | pass | 8.4 | 28 | same rows |
| bird-404 | pass | 16.9 | 49 | same rows |
| bird-405 | pass | 12.4 | 43 | same rows |
| bird-406 | pass | 21.5 | 40 | same rows |
| bird-407 | pass | 9.7 | 5 | same rows |
| bird-408 | pass | 14.1 | 38 | same rows |
| bird-409 | pass | 9.5 | 31 | same rows |
| bird-410 | pass | 13.2 | 48 | same rows |
| bird-411 | **FAIL** | 15.3 | 99 | rows differ (1 expected, 1 returned) |
| bird-412 | pass | 12.4 | 45 | same rows |
| bird-413 | pass | 9.1 | 37 | same rows |
| bird-414 | pass | 22.8 | 36 | same rows |
| bird-415 | pass | 23.5 | 46 | same rows |
| bird-416 | pass | 21.8 | 53 | same rows |
| bird-417 | pass | 24.6 | 22 | same rows |
| bird-418 | pass | 22.9 | 27 | same rows |
| bird-419 | pass | 22.9 | 58 | same rows |
| bird-420 | pass | 26.5 | 110 | same rows |
| bird-421 | pass | 29.9 | 40 | same rows |
| bird-422 | pass | 14.1 | 24 | same rows |
| bird-423 | pass | 16.9 | 50 | same rows |
| bird-424 | pass | 12.3 | 39 | same rows |
| bird-425 | **FAIL** | 18.3 | 46 | rows differ (1 expected, 1 returned) |
| bird-426 | pass | 11.3 | 39 | same rows |
| bird-427 | pass | 12.4 | 17 | same rows |
| bird-428 | pass | 13.0 | 20 | same rows |
| bird-429 | pass | 20.3 | 55 | same rows |
| bird-430 | pass | 12.4 | 16 | same rows |
| bird-431 | pass | 16.1 | 59 | same rows |
| bird-432 | pass | 13.9 | 49 | same rows |
| bird-433 | pass | 18.3 | 32 | same rows |
| bird-434 | pass | 12.1 | 36 | same rows |
| bird-435 | pass | 13.5 | 28 | same rows |
| bird-436 | pass | 11.2 | 33 | same rows |
| bird-437 | pass | 9.8 | 38 | same rows |
| bird-438 | pass | 15.3 | 67 | same rows |
| bird-439 | pass | 10.1 | 40 | same rows |
| bird-440 | pass | 17.4 | 38 | same rows |
| bird-441 | pass | 16.2 | 21 | same rows |
| bird-442 | pass | 12.5 | 36 | same rows |
| bird-443 | pass | 8.4 | 45 | same rows |
| bird-444 | pass | 17.0 | 26 | same rows |
| bird-445 | pass | 12.4 | 27 | same rows |
| bird-446 | pass | 15.3 | 55 | same rows |
| bird-447 | pass | 16.4 | 53 | same rows |
| bird-448 | pass | 11.0 | 22 | same rows |
| bird-449 | pass | 15.0 | 26 | same rows |
| bird-450 | pass | 9.7 | 29 | same rows |
| bird-451 | pass | 10.1 | 39 | same rows |
| bird-452 | **FAIL** | 13.6 | 33 | rows differ (1 expected, 1 returned) |
| bird-453 | pass | 10.7 | 47 | same rows |
| bird-454 | pass | 12.8 | 35 | same rows |
| bird-455 | pass | 10.5 | 11 | same rows |
| bird-456 | **FAIL** | 8.6 | 33 | rows differ (2 expected, 1 returned) |
| bird-457 | pass | 10.4 | 20 | same rows |
| bird-458 | pass | 9.8 | 36 | same rows |
| bird-459 | pass | 15.7 | 48 | same rows |
| bird-460 | pass | 11.0 | 35 | same rows |
| bird-461 | pass | 9.2 | 23 | same rows |
| bird-462 | pass | 17.1 | 43 | same rows |
| bird-463 | pass | 9.4 | 15 | same rows |
| bird-464 | pass | 14.7 | 33 | same rows |
| bird-465 | pass | 14.2 | 49 | same rows |
| bird-466 | pass | 12.4 | 30 | same rows |
| bird-467 | pass | 14.9 | 44 | same rows |
| bird-468 | pass | 11.7 | 19 | same rows |
| bird-469 | pass | 8.1 | 16 | same rows |
| bird-470 | pass | 9.0 | 19 | same rows |
| bird-471 | pass | 10.5 | 16 | same rows |
| bird-472 | pass | 13.6 | 11 | same rows |
| bird-473 | pass | 8.3 | 17 | same rows |
| bird-474 | pass | 9.9 | 30 | same rows |
| bird-475 | pass | 7.8 | 0 | same rows |
| bird-476 | pass | 10.3 | 21 | same rows |
| bird-477 | pass | 9.6 | 14 | same rows |
| bird-478 | pass | 8.9 | 19 | same rows |
| bird-479 | pass | 19.2 | 38 | same rows |
| bird-480 | pass | 11.0 | 31 | same rows |
| bird-481 | pass | 16.1 | 43 | same rows |
| bird-482 | pass | 9.9 | 36 | same rows |
| bird-483 | **FAIL** | 16.4 | 29 | rows differ (2 expected, 3 returned) |
| bird-484 | pass | 13.9 | 30 | same rows |
| bird-485 | pass | 10.5 | 35 | same rows |
| bird-486 | pass | 10.9 | 27 | same rows |
| bird-487 | pass | 12.6 | 14 | same rows |
| bird-488 | pass | 10.2 | 28 | same rows |
| bird-489 | pass | 12.1 | 46 | same rows |
| bird-490 | pass | 18.7 | 18 | same rows |
| bird-491 | pass | 19.7 | 19 | same rows |
| bird-492 | pass | 10.0 | 14 | same rows |
| bird-493 | pass | 9.3 | 30 | same rows |
| bird-494 | pass | 12.9 | 22 | same rows |
| bird-495 | pass | 15.1 | 15 | same rows |
| bird-496 | pass | 11.2 | 26 | same rows |
| bird-497 | pass | 12.0 | 23 | same rows |
| bird-498 | pass | 13.6 | 19 | same rows |
| bird-499 | pass | 11.6 | 30 | same rows |

## Answers

### bird-000: pass

The highest ages 5-17 free-meal eligibility rate among these schools is about 0.905 (90.5%).

```sql
SELECT
    MAX(f.[Free Meal Count (Ages 5-17)] / NULLIF(f.[Enrollment (Ages 5-17)], 0)) AS HighestFreeMealRate
FROM dbo.frpm AS f
INNER JOIN dbo.satscores AS s
    ON s.cds = f.CDSCode
WHERE s.rtype = 'S'
    AND CAST(s.NumGE1500 AS float) / NULLIF(s.NumTstTakr, 0) > 0.3;
```

### bird-001: pass

```sql
SELECT
    s.School,
    s.DOCType
FROM dbo.schools AS s
INNER JOIN dbo.frpm AS f
    ON f.CDSCode = s.CDSCode
WHERE s.FundingType = 'Locally funded'
    AND f.[Enrollment (K-12)] - f.[Enrollment (Ages 5-17)] > (
        SELECT AVG(f2.[Enrollment (K-12)] - f2.[Enrollment (Ages 5-17)])
        FROM dbo.frpm AS f2
        INNER JOIN dbo.schools AS s2
            ON s2.CDSCode = f2.CDSCode
        WHERE s2.FundingType = 'Locally funded'
    );
```

"Locally funded" is taken from `schools.FundingType`; `frpm.[Charter Funding Type]` disagrees or is blank for some schools, so using it could change the list.

### bird-002: pass

```sql
SELECT TOP (5)
    ROUND(f.[FRPM Count (K-12)] / NULLIF(f.[Enrollment (K-12)], 0), 6) AS EligibleFRPMRate
FROM dbo.frpm AS f
INNER JOIN dbo.schools AS s
    ON s.CDSCode = f.CDSCode
WHERE s.SOC = N'66'
ORDER BY f.[FRPM Count (K-12)] DESC;
```

"Eligible meal rate" is read as free-or-reduced-price count divided by K-12 enrollment, returned as a fraction (0.917948 = 91.79%) without school names, highest meal count first.

### bird-003: pass

The ratio is about 0.57 (4 merged Unified School District schools to 7 merged Elementary School District schools).

```sql
SELECT
    CAST(SUM(CASE WHEN s.DOCType = 'Unified School District' THEN 1 ELSE 0 END) AS float)
        / NULLIF(SUM(CASE WHEN s.DOCType = 'Elementary School District' THEN 1 ELSE 0 END), 0) AS UnifiedToElementaryRatio
FROM dbo.schools AS s
WHERE s.County = 'Orange'
    AND s.StatusType = 'Merged';
```

Assumes both counts are limited to Orange County.

### bird-004: pass

```sql
SELECT s.MailStreet, s.School
FROM dbo.satscores AS t
INNER JOIN dbo.schools AS s
    ON s.CDSCode = t.cds
WHERE t.rtype = 'S'
ORDER BY t.AvgScrMath DESC
OFFSET 6 ROWS FETCH NEXT 1 ROWS ONLY;
```

This ranks schools only (`rtype = 'S'`). Without that filter, the seventh row is the Palo Alto Unified district record, which has no school name.

### bird-005: pass

**1** non-charter school in Los Angeles County has a K-12 free-meal percentage below 0.18%.

```sql
SELECT COUNT(*) AS SchoolCount
FROM dbo.frpm AS f
WHERE f.[County Name] = N'Los Angeles'
    AND f.[Charter School (Y/N)] = 0
    AND f.[Percent (%) Eligible Free (K-12)] * 100 < 0.18;
```

The column stores fractions (0.18% = 0.0018), so it is multiplied by 100; if you meant 18% (a fraction of 0.18), the count is 201.

### bird-006: pass

```sql
SELECT
    s.School,
    f.[FRPM Count (Ages 5-17)] * 100.0 / NULLIF(f.[Enrollment (Ages 5-17)], 0) AS [Percent (%) Eligible FRPM (Ages 5-17)]
FROM dbo.schools AS s
INNER JOIN dbo.frpm AS f
    ON f.CDSCode = s.CDSCode
WHERE s.County = N'Los Angeles'
    AND s.GSserved = N'K-9';
```

"Served" is read as `GSserved` (grades actually enrolled); `GSoffered` lists these two schools as K-5 and K-8.

### bird-007: pass

The school's K-12 free-meal eligibility is about 70.15%, and its district code is 64857.

```sql
SELECT
    f.[Free Meal Count (K-12)] * 100.0 / NULLIF(f.[Enrollment (K-12)], 0) AS [Percent (%) Eligible Free (K-12)],
    f.[District Code]
FROM dbo.schools AS s
INNER JOIN dbo.frpm AS f
    ON f.CDSCode = s.CDSCode
WHERE 'Alusine' IN (s.AdmFName1, s.AdmFName2, s.AdmFName3);
```

### bird-008: pass

```sql
SELECT DISTINCT e.AdmEmail
FROM dbo.schools AS s
CROSS APPLY (
    VALUES (s.AdmEmail1), (s.AdmEmail2), (s.AdmEmail3)
) AS e (AdmEmail)
WHERE s.County = N'San Bernardino'
    AND s.City = N'San Bernardino'
    AND s.DOCType = N'Unified School District'
    AND s.SOCType = N'Intermediate/Middle Schools (Public)'
    AND s.OpenDate >= '2009-01-01'
    AND s.OpenDate < '2011-01-01'
    AND e.AdmEmail IS NOT NULL;
```

This combines all three administrator email columns into one list, skipping empty ones.

### bird-009: pass

The school with the highest enrollment of students aged 5-17 is Amador Valley High, and its NCES school identification number is **09282**.

```sql
SELECT TOP (1) WITH TIES
    s.NCESSchool
FROM dbo.schools AS s
INNER JOIN dbo.frpm AS f
    ON f.CDSCode = s.CDSCode
WHERE s.CDSCode IN (N'01751010130583', N'01612910137588', N'01611760134270')
ORDER BY f.[Enrollment (Ages 5-17)] DESC;
```

The database stores CDS codes as 14-character text, so I added the leading zero missing from the codes you gave.

### bird-010: pass

The average is **41.33** SAT test takers per school: 248 test takers across 6 schools.

```sql
SELECT
    CAST(ROUND(AVG(CAST(COALESCE(sat.NumTstTakr, 0) AS decimal(19, 4))), 2) AS decimal(10, 2)) AS AvgTestTakersPerSchool
FROM dbo.schools AS s
LEFT JOIN dbo.satscores AS sat
    ON sat.cds = s.CDSCode
WHERE s.CharterNum = N'0756'
    AND s.MailCity = N'San Diego';
```

Charter 756 is stored as `0756`. Only two of the six schools have an SAT record; the other four count as zero.

### bird-011: pass

```sql
WITH Ranked AS (
    SELECT
        s.School,
        s.GSserved,
        RANK() OVER (
            ORDER BY
                CASE
                    WHEN s.GSserved LIKE 'P%' THEN -1
                    WHEN s.GSserved LIKE 'K%' THEN 0
                    ELSE TRY_CAST(LEFT(s.GSserved, CHARINDEX('-', s.GSserved + '-') - 1) AS int)
                END
        ) AS StartRank
    FROM dbo.schools AS s
    LEFT JOIN dbo.satscores AS t
        ON t.cds = s.CDSCode
    WHERE s.NCESDist = '0613360'
      AND s.StatusType = 'Active'
      AND s.School IS NOT NULL
      AND (s.GSserved = '12' OR s.GSserved LIKE '%-12')
      AND COALESCE(t.NumTstTakr, 0) = 0
)
SELECT
    School,
    GSserved
FROM Ranked
WHERE StartRank = 1
ORDER BY School;
```

"High school" here means any active school whose served grade span ends at 12, so combined-grade and special education schools count. The result, H. Glenn Richardson, is a special education school with no SAT record.

### bird-012: pass

San Francisco Flex Academy has the highest average SAT reading score (501), with no ties.

```sql
SELECT TOP (1) WITH TIES
    s.School,
    s.MailStreet
FROM dbo.schools AS s
INNER JOIN dbo.satscores AS sat
    ON sat.cds = s.CDSCode
WHERE s.DOCType = 'State Board of Education'
    AND sat.rtype = 'S'
    AND sat.AvgScrRead IS NOT NULL
ORDER BY sat.AvgScrRead DESC;
```

I read "full mailing street address" as the unabbreviated street line (`MailStreet`); city, state and ZIP are in `MailCity`, `MailState` and `MailZip`. The school is marked Closed in the data, and I didn't filter on status because you didn't ask for active schools only.

### bird-013: pass

The school is in **Hayward**.

```sql
SELECT s.City
FROM dbo.schools AS s
INNER JOIN dbo.frpm AS f
    ON f.CDSCode = s.CDSCode
WHERE s.CDSCode = N'01611920113902'
    AND s.County = N'Alameda'
    AND s.EILCode = N'HS'
    AND f.[NSLP Provision Status] = N'Breakfast Provision 2'
    AND f.[Low Grade] = N'9'
    AND f.[High Grade] = N'12';
```

The number you were given is missing its leading zero: the CDS code is stored as 14 characters, `01611920113902`. All the other details you listed match this school.

### bird-014: FAIL: rows differ (2 expected, 24 returned)

```sql
SELECT
    s.School,
    s.City
FROM dbo.schools AS s
INNER JOIN dbo.frpm AS f
    ON f.CDSCode = s.CDSCode
WHERE f.[NSLP Provision Status] = 'Provision 2'
    AND s.EILCode = 'HS'
    AND TRY_CAST(LEFT(s.GSserved, CHARINDEX('-', s.GSserved + '-') - 1) AS int) > 9
ORDER BY s.School;
```

"Lowest grade served" is taken from `schools.GSserved` (actual enrollment), which gives 24 schools; using `frpm.[Low Grade]` instead would return only City Honors College Preparatory Academy and Tule Continuation High.

```
expected:
City Honors College Preparatory Academy | Inglewood
Tule Continuation High | Alpaugh
got:
Adelante High | Kettleman City
American Legion High (Continuation) | Sacramento
Aurora High (Continuation) | Calexico
Benjamin Banneker Career and Transition Center | Los Angeles
Captain John Continuation High | Hoopa
Cesar Chavez Continuation High | Compton
Deep Creek Academy | Farmersville
Easton Continuation High | Fresno
```

### bird-015: pass

**High Tech High North County**, phone (619) 243-5014, had the most test takers scoring 1500 or above (56).

```sql
SELECT TOP (1) WITH TIES
    s.School,
    s.Phone
FROM dbo.schools AS s
INNER JOIN dbo.satscores AS ss
    ON ss.cds = s.CDSCode
WHERE s.DOCType = 'Statewide Benefit Charter'
    AND ss.rtype = 'S'
    AND ss.NumGE1500 IS NOT NULL
ORDER BY ss.NumGE1500 DESC;
```

The `rtype = 'S'` filter keeps only individual schools; without it, the High Tech High district total (102) would rank first.

### bird-016: pass

The school (Alameda Community Learning Center) is directly funded; its average SAT math score is 593, and 20 students took the SAT.

```sql
SELECT
    ss.AvgScrMath,
    ss.NumTstTakr
FROM dbo.schools AS s
INNER JOIN dbo.satscores AS ss
    ON ss.cds = s.CDSCode
WHERE s.CDSCode = N'01611190130609'
    AND s.FundingType = N'Directly funded';
```

CDS codes are stored as 14 characters, so the code you gave needs a leading zero (`01611190130609`).

### bird-017: pass

**1** school, Dougherty Valley High, had more SAT test takers (528) than California High (435), the school with that code.

```sql
SELECT COUNT(*) AS SchoolsAhead
FROM dbo.satscores AS s
WHERE s.cname = N'Contra Costa'
    AND s.rtype = N'S'
    AND s.NumTstTakr > (
        SELECT t.NumTstTakr
        FROM dbo.satscores AS t
        WHERE t.cds = N'07618040730051'
    );
```

The code you gave is stored with a leading zero (`07618040730051`), and district total rows (`rtype = 'D'`) are excluded so only schools are counted.

### bird-018: pass

**3** San Francisco schools qualify.

```sql
SELECT COUNT(*) AS SchoolCount
FROM dbo.schools AS s
INNER JOIN dbo.satscores AS sc
    ON sc.cds = s.CDSCode
WHERE s.MailCity = N'San Francisco'
    AND sc.rtype = N'S'
    AND s.DOCType IN (
        N'Unified School District',
        N'High School District',
        N'Elementary School District',
        N'County Office of Education (COE)'
    )
    AND sc.AvgScrRead + sc.AvgScrMath + sc.AvgScrWrite >= 1500;
```

`rtype = 'S'` limits the count to individual schools, leaving out district-level summary rows. Schools with no SAT averages recorded are not counted.

### bird-019: pass

The lowest grade level is **P (preschool)**.

```sql
SELECT TOP (1)
    f.[Low Grade]
FROM dbo.frpm AS f
INNER JOIN dbo.schools AS s
    ON s.CDSCode = f.CDSCode
WHERE s.NCESDist = '0632640'
    AND f.[Low Grade] IS NOT NULL
ORDER BY
    CASE f.[Low Grade]
        WHEN 'P' THEN -1
        WHEN 'K' THEN 0
        WHEN 'Adult' THEN 99
        ELSE TRY_CAST(f.[Low Grade] AS int)
    END;
```

This uses `frpm.[Low Grade]`. By `schools.GSserved` (grades with students actually enrolled), the lowest would be K, because the one P-6 school in the district reports K-6 there.

### bird-020: pass

```sql
WITH SchoolAdmins AS (
    SELECT DISTINCT
        s.CDSCode,
        LEFT(s.CDSCode, 7) AS DistrictCode,
        a.FirstName
    FROM dbo.schools AS s
    CROSS APPLY (
        VALUES (s.AdmFName1), (s.AdmFName2), (s.AdmFName3)
    ) AS a (FirstName)
    WHERE s.County IN (N'Amador', N'Madera')
        AND s.School IS NOT NULL
        AND a.FirstName IS NOT NULL
),
TopNames AS (
    SELECT TOP (2)
        FirstName
    FROM SchoolAdmins
    GROUP BY FirstName
    ORDER BY COUNT(*) DESC, FirstName
),
Districts AS (
    SELECT DISTINCT
        LEFT(CDSCode, 7) AS DistrictCode,
        District
    FROM dbo.schools
    WHERE County IN (N'Amador', N'Madera')
        AND DOCType IN (
            N'Unified School District',
            N'Elementary School District',
            N'High School District',
            N'County Office of Education (COE)'
        )
)
SELECT
    d.District,
    t.FirstName,
    COUNT(sa.CDSCode) AS SchoolCount
FROM Districts AS d
CROSS JOIN TopNames AS t
LEFT JOIN SchoolAdmins AS sa
    ON sa.DistrictCode = d.DistrictCode
    AND sa.FirstName = t.FirstName
GROUP BY d.DistrictCode, d.District, t.FirstName
ORDER BY d.District, t.FirstName;
```

District-office records (rows with no school name) are not counted as schools, and closed or merged districts are included with zeros because you asked for every district. Avetik takes second place only on the alphabetical tie-break, level with Gary and Kuljeet at 4 schools each. Two more Golden Valley schools list "Kulkeet" Mann, probably a typo for Kuljeet; if so, Kuljeet would have 6 and replace Avetik.

### bird-021: pass

The average was **5.42** students per Youth Authority school (233 eligible students across 43 schools, only 4 of which have a meal-program record).

```sql
SELECT CAST(ROUND(SUM(COALESCE(f.[FRPM Count (Ages 5-17)], 0)) / COUNT(*), 2) AS decimal(10, 2)) AS AvgFRPMCountAges5To17
FROM dbo.schools AS s
LEFT JOIN dbo.frpm AS f
    ON f.CDSCode = s.CDSCode
    AND f.[Academic Year] = '2014-2015'
WHERE s.SOCType = 'Youth Authority Facilities';
```

### bird-022: pass

```sql
SELECT
    s.School,
    s.EILName
FROM dbo.schools AS s
WHERE s.CDSCode = N'01612590136051';
```

The code in your list is missing its leading zero: CDS codes are stored here as 14 characters, so 1612590136051 is `01612590136051`. That record is in Alameda County and is on Breakfast Provision 2, matching your list.

### bird-023: pass

The school is **School of Arts and Enterprise**, and its administrator's email is gnesbitt@thesae.k12.ca.us. It had 10 students scoring at least 1500, with no tie.

```sql
SELECT TOP (1) WITH TIES
    s.School,
    s.AdmEmail1
FROM dbo.schools AS s
INNER JOIN dbo.satscores AS sa
    ON sa.cds = s.CDSCode
WHERE s.DOCType = N'State Board of Education'
    AND sa.rtype = N'S'
    AND sa.NumGE1500 IS NOT NULL
ORDER BY sa.NumGE1500 DESC;
```

This counts only school-level rows (`rtype = 'S'`). The district-level row "SBE - Livermore Valley Charter Preparatory High" has a higher count (45), but it has no school-level SAT row, school name or administrator email.

### bird-024: pass

The furthest-north middle school is **Butte Valley Middle** (Junior High Schools (Public)), at latitude **41.964204°**, with no ties.

```sql
SELECT TOP (1) WITH TIES
    v.SchoolType AS [School Type],
    v.SchoolName AS [School Name],
    s.Latitude
FROM dbo.schools AS s
LEFT JOIN dbo.frpm AS f
    ON f.CDSCode = s.CDSCode
CROSS APPLY (
    VALUES (
        COALESCE(f.[School Type], s.SOCType),
        COALESCE(f.[School Name], s.School)
    )
) AS v (SchoolType, SchoolName)
WHERE s.State = 'CA'
    AND s.Latitude IS NOT NULL
    AND (
        v.SchoolType LIKE '%Middle%'
        OR v.SchoolType LIKE '%Junior High%'
        OR v.SchoolName LIKE '%Middle%'
        OR v.SchoolName LIKE '%Junior High%'
        OR v.SchoolName LIKE '%Intermediate%'
    )
ORDER BY s.Latitude DESC;
```

Most closed schools are missing from `frpm`, which holds the `School Type` field, so the query uses `SOCType` and `School` from `schools` for those. The `schools` table lists this same school as "Butte Valley Elementary" (K-8, in Dorris), so check which grades it serves before relying on it.

### bird-025: pass

The average was **14.57** SAT test takers per school, across 47 schools (685 test takers in total).

```sql
SELECT
    CAST(AVG(CAST(COALESCE(ss.NumTstTakr, 0) AS decimal(19, 4))) AS decimal(10, 2)) AS AvgSatTestTakers
FROM dbo.schools AS s
LEFT JOIN dbo.satscores AS ss
    ON ss.cds = s.CDSCode
WHERE s.County = N'Los Angeles'
    AND s.OpenDate >= '2007-01-01'
    AND s.OpenDate < '2008-01-01'
    AND s.DOCType IN (
        N'County Office of Education (COE)',
        N'Elementary School District',
        N'Unified School District',
        N'High School District'
    );
```

I took "run by a school district" from the ownership type (`DOCType`), so the 47 include 35 charters listed under a district, schools that have since closed, and elementary schools and preschools; one State Board of Education charter is excluded. Counting only the 12 non-charter schools would give 17.67.

### bird-026: pass

```sql
SELECT
    s.FundingType,
    COUNT(*) AS ActiveCharterSchools,
    SUM(f.[Enrollment (K-12)]) AS TotalEnrollmentK12,
    ROUND(AVG(f.[Percent (%) Eligible FRPM (K-12)]) * 100, 2) AS AvgFRPMPercent,
    CAST(ROUND(AVG(CAST(sat.AvgScrRead + sat.AvgScrMath + sat.AvgScrWrite AS float)), 2) AS decimal(10, 2)) AS AvgCombinedSAT
FROM dbo.schools AS s
LEFT JOIN dbo.frpm AS f
    ON f.CDSCode = s.CDSCode
    AND f.[Academic Year] = '2014-2015'
LEFT JOIN dbo.satscores AS sat
    ON sat.cds = s.CDSCode
WHERE s.Charter = 1
    AND s.StatusType = 'Active'
    AND s.FundingType IN ('Directly funded', 'Locally funded')
GROUP BY s.FundingType
ORDER BY s.FundingType;
```

Charter status and funding type come from the directory (`dbo.schools`). The school counts include 144 active charters (123 directly funded, 21 locally funded) with no 2014-2015 enrollment or meal record, so they add nothing to those two figures.

### bird-027: pass

```sql
SELECT TOP (1)
    s.School AS SchoolName,
    f.[Low Grade] AS LowestGrade,
    f.[Enrollment (K-12)] AS K12Enrollment,
    COALESCE(t.NumTstTakr, 0) AS SATTestTakers
FROM dbo.frpm AS f
INNER JOIN dbo.schools AS s
    ON s.CDSCode = f.CDSCode
LEFT JOIN dbo.satscores AS t
    ON t.cds = f.CDSCode
WHERE f.[School Type] = N'State Special Schools'
    AND f.[Academic Year] = N'2014-2015'
ORDER BY
    CASE f.[Low Grade]
        WHEN N'P' THEN -1
        WHEN N'K' THEN 0
        ELSE TRY_CAST(f.[Low Grade] AS int)
    END DESC,
    f.[Enrollment (K-12)] DESC,
    s.School ASC;
```

The answer is the California School for the Blind, which starts at grade 1. It has 60 K-12 students and no SAT record, so its test takers show as 0.

### bird-028: pass

**4,237** named school sites with K-12 enrollment over 500 and a highest grade of 8 or below had no SAT test takers.

```sql
SELECT COUNT(*) AS school_count
FROM dbo.frpm AS f
INNER JOIN dbo.schools AS s
    ON s.CDSCode = f.CDSCode
LEFT JOIN dbo.satscores AS sat
    ON sat.cds = f.CDSCode
WHERE s.School IS NOT NULL
    AND f.[Enrollment (K-12)] > 500
    AND TRY_CAST(f.[High Grade] AS int) BETWEEN 1 AND 8
    AND COALESCE(sat.NumTstTakr, 0) = 0;
```

This takes the highest grade from `frpm.[High Grade]`, the same 2014-15 table as the enrollment figure; using the top of the `schools.GSserved` range instead gives 4,236.

### bird-029: pass

```sql
SELECT
    f.[Charter Funding Type] AS FundingType,
    COUNT(*) AS ActiveSchools,
    SUM(f.[Enrollment (K-12)]) AS TotalEnrollment,
    SUM(f.[FRPM Count (K-12)]) AS TotalFRPMEligible
FROM dbo.frpm AS f
INNER JOIN dbo.schools AS s
    ON s.CDSCode = f.CDSCode
WHERE f.[District Type] = 'County Office of Education (COE)'
    AND f.[Charter School (Y/N)] = 1
    AND f.[Charter Funding Type] IN ('Directly funded', 'Locally funded')
    AND s.StatusType = 'Active'
GROUP BY f.[Charter Funding Type]
ORDER BY CASE f.[Charter Funding Type] WHEN 'Directly funded' THEN 1 ELSE 2 END;
```

I assumed the enrollment and FRPM totals cover only the Active schools, which leaves out 11 closed ones (10 directly funded, 1 locally funded). Funding type comes from the meal program records, which disagree with `dbo.schools` for three of the schools counted here.

### bird-030: pass

The runner-up is **FAME Public Charter** (Alameda County Office of Education, Alameda County), with an average SAT writing score of 505.

```sql
WITH Ranked AS (
    SELECT
        s.School,
        s.District,
        s.County,
        sc.AvgScrWrite,
        DENSE_RANK() OVER (ORDER BY sc.AvgScrWrite DESC) AS ScoreRank
    FROM dbo.schools AS s
    INNER JOIN dbo.satscores AS sc
        ON sc.cds = s.CDSCode
    WHERE s.StatusType = N'Closed'
        AND sc.rtype = N'S'
        AND sc.AvgScrWrite IS NOT NULL
)
SELECT
    School,
    District,
    County,
    AvgScrWrite
FROM Ranked
WHERE ScoreRank = 2
ORDER BY School;
```

`rtype = N'S'` keeps only school rows. Without it, a district-level row with no school name (SBE - Livermore Valley Charter Preparatory High, 515) would take second place.

### bird-031: pass

**952** currently open public high schools in California had zero SAT test takers.

```sql
SELECT COUNT(*) AS HighSchoolsWithZeroTestTakers
FROM dbo.schools AS s
LEFT JOIN dbo.satscores AS ss
    ON ss.cds = s.CDSCode
WHERE s.StatusType = N'Active'
    AND s.EILName = N'High School'
    AND COALESCE(ss.NumTstTakr, 0) = 0;
```

Only 98 of these have a recorded count of zero. The other 854 have no SAT record at all, and many of those are continuation, juvenile court, adult education or similar programs rather than traditional high schools.

### bird-032: pass

```sql
SELECT
    c.County AS CountyName,
    COUNT(*) AS NumberOfSchools,
    ROUND(AVG(ROUND(f.[Free Meal Count (K-12)] * 100.0 / NULLIF(f.[Enrollment (K-12)], 0), 2)), 2) AS AvgFreeMealPct,
    ROUND(AVG(ROUND(f.[FRPM Count (K-12)] * 100.0 / NULLIF(f.[Enrollment (K-12)], 0), 2)), 2) AS AvgFRPMPct,
    COUNT(CASE WHEN f.[Charter School (Y/N)] = 1 THEN 1 END) AS CharterSchools,
    COUNT(CASE WHEN f.[Charter School (Y/N)] = 0 THEN 1 END) AS NonCharterSchools,
    ROUND(AVG(CAST(t.AvgScrRead + t.AvgScrMath + t.AvgScrWrite AS float)), 2) AS AvgSATScore
FROM dbo.schools AS c
INNER JOIN dbo.frpm AS f
    ON f.[County Name] = c.County
LEFT JOIN dbo.satscores AS t
    ON t.cds = f.CDSCode
WHERE c.CDSCode = N'01612590125716'
    AND f.[Free Meal Count (K-12)] > 500
    AND f.[FRPM Count (K-12)] < 700
GROUP BY c.County;
```

- **SAT average:** it rests on one school, Fremont High itself, because none of the other 12 schools has a SAT record. It therefore can't serve as a peer comparison.
- **"K-12 schools":** I read this as schools of any grade span, using the K-12 count columns. None of the 13 matches has the school type "K-12 Schools (Public)".
- **CDS code:** the database stores it with a leading zero (`01612590125716`), so the query uses that form.

### bird-033: pass

The average was 47.666… schools per month (572 openings / 12 months).

```sql
SELECT CAST(COUNT(*) AS float) / 12 AS AvgSchoolsOpenedPerMonth
FROM dbo.schools
WHERE County = 'San Diego'
    AND School IS NOT NULL
    AND DOCType IN ('Elementary School District', 'High School District', 'Unified School District')
    AND OpenDate >= '1980-01-01'
    AND OpenDate < '1981-01-01';
```

### bird-034: pass

The answer is **30.4%** of schools.

```sql
SELECT
    CAST(ROUND(100.0 * SUM(CASE WHEN s.Virtual IN ('F', 'P') THEN 1 ELSE 0 END) / NULLIF(COUNT(*), 0), 1) AS decimal(4, 1)) AS VirtualPercentage
FROM dbo.satscores AS ss
INNER JOIN dbo.schools AS s
    ON s.CDSCode = ss.cds
WHERE ss.AvgScrMath > 400
    AND ss.rtype = 'S';
```

`dbo.satscores` also holds district-level summary rows, which I excluded with `rtype = 'S'`. Counting those 411 rows as schools would lower the result to 22.3%.

### bird-035: pass

The school is Skyline High in Oakland (Oakland Unified, Alameda County): 1,438 of its 1,845 K-12 students (0.77940379403794) are eligible for free or reduced price meals. It had 179 SAT takers, averaging 447 in reading, 446 in math and 447 in writing, and 49 of them scored at least 1500.

```sql
SELECT
    s.School,
    s.County,
    s.District,
    s.City,
    f.[Enrollment (K-12)],
    f.[FRPM Count (K-12)],
    f.[Percent (%) Eligible FRPM (K-12)],
    sat.NumTstTakr,
    sat.AvgScrRead,
    sat.AvgScrMath,
    sat.AvgScrWrite,
    sat.NumGE1500
FROM dbo.schools AS s
LEFT JOIN dbo.frpm AS f
    ON f.CDSCode = s.CDSCode
LEFT JOIN dbo.satscores AS sat
    ON sat.cds = s.CDSCode
WHERE s.CDSCode = N'01612590137943';
```

The code you were given is missing its leading zero; the database stores it as 14 digits, `01612590137943`, and only this school matches. The percentage is stored as a fraction, so it means about 77.9%.

### bird-036: pass

**California School for the Blind** has the highest free meal rate, at 0.9833, with no ties. It is not a charter school, serves K-12, and has no SAT data.

```sql
WITH Ranked AS (
    SELECT
        s.CDSCode,
        s.School,
        s.Charter,
        s.GSserved,
        f.[Free Meal Count (K-12)] / NULLIF(f.[Enrollment (K-12)], 0) AS FreeMealRate,
        RANK() OVER (
            ORDER BY f.[Free Meal Count (K-12)] / NULLIF(f.[Enrollment (K-12)], 0) DESC
        ) AS RateRank
    FROM dbo.schools AS s
    INNER JOIN dbo.frpm AS f
        ON f.CDSCode = s.CDSCode
    WHERE s.County = N'Alameda'
        AND (s.GSserved = N'12' OR s.GSserved LIKE N'%-12')
)
SELECT
    r.School AS SchoolName,
    CAST(r.FreeMealRate AS decimal(9, 4)) AS FreeMealRate,
    CASE r.Charter
        WHEN 1 THEN 'Yes'
        WHEN 0 THEN 'No'
        ELSE 'Unknown'
    END AS CharterSchool,
    r.GSserved AS GradesServed,
    CASE
        WHEN sat.AvgScrRead + sat.AvgScrMath + sat.AvgScrWrite < 1200 THEN 'Below Average'
        WHEN sat.AvgScrRead + sat.AvgScrMath + sat.AvgScrWrite <= 1500 THEN 'Average'
        WHEN sat.AvgScrRead + sat.AvgScrMath + sat.AvgScrWrite > 1500 THEN 'Above Average'
        ELSE 'No SAT Data'
    END AS SATPerformanceLevel
FROM Ranked AS r
LEFT JOIN dbo.satscores AS sat
    ON sat.cds = r.CDSCode
WHERE r.RateRank = 1
    AND r.FreeMealRate IS NOT NULL
ORDER BY r.School;
```

I counted any Alameda County school whose `GSserved` span ends at grade 12 as a high school, including K-12 schools. If you want only schools the directory classifies as "High School", the top one is Civicorps Corpsmember Academy at 0.9000.

### bird-037: FAIL: rows differ (1 expected, 1 returned)

```sql
SELECT
    s.School AS SchoolName,
    s.Phone,
    s.Website,
    t.AvgScrRead AS AvgSatReading,
    t.AvgScrMath AS AvgSatMath,
    t.AvgScrWrite AS AvgSatWriting,
    CASE WHEN s.Charter = 1 THEN 'Yes' ELSE 'No' END AS IsCharter,
    f.[Enrollment (K-12)] AS EnrollmentK12,
    CAST(100.0 * f.[Percent (%) Eligible FRPM (K-12)] AS decimal(5, 2)) AS FrpmPercent,
    m.HighestAvgSatMath,
    m.HighestAvgSatMath - t.AvgScrMath AS PointsBelowHighest
FROM dbo.schools AS s
LEFT JOIN dbo.satscores AS t
    ON t.cds = s.CDSCode
LEFT JOIN dbo.frpm AS f
    ON f.CDSCode = s.CDSCode
    AND f.[Academic Year] = N'2014-2015'
CROSS JOIN (
    SELECT MAX(t2.AvgScrMath) AS HighestAvgSatMath
    FROM dbo.satscores AS t2
    INNER JOIN dbo.schools AS s2
        ON s2.CDSCode = t2.cds
    WHERE s2.StatusType = N'Active'
        AND t2.rtype = N'S'
        AND t2.NumTstTakr >= 10
) AS m
WHERE s.CDSCode = N'07618040113118';
```

The code you gave has 13 digits; the database stores it with a leading zero, as `07618040113118` (Dougherty Valley High). The meal percentage uses the K-12 figure, not ages 5-17, and district-level SAT rows are excluded from the highest score.

```
expected:
Dougherty Valley High | (925) 479-6400 | www.srvusd.net | 604 | 651 | 613 | 0 | 2645 | 5.9 | 699 | 48
got:
Dougherty Valley High | (925) 479-6400 | www.srvusd.net | 604 | 651 | 613 | No | 2645 | 5.9 | 699 | 48
```

### bird-038: pass

```sql
WITH VirtualSchools AS (
    SELECT
        s.CDSCode,
        s.County,
        s.School,
        sat.AvgScrRead,
        RANK() OVER (PARTITION BY s.County ORDER BY sat.AvgScrRead DESC) AS ReadRank
    FROM dbo.schools AS s
    LEFT JOIN dbo.satscores AS sat
        ON sat.cds = s.CDSCode
    WHERE s.Virtual = 'F'
),
TopCounties AS (
    SELECT TOP (5) WITH TIES
        County,
        COUNT(*) AS VirtualSchoolCount
    FROM VirtualSchools
    GROUP BY County
    ORDER BY COUNT(*) DESC
)
SELECT
    tc.County,
    tc.VirtualSchoolCount,
    COALESCE(vs.School, 'None') AS TopReadingSchool
FROM TopCounties AS tc
LEFT JOIN VirtualSchools AS vs
    ON vs.County = tc.County
    AND vs.ReadRank = 1
    AND vs.AvgScrRead IS NOT NULL
ORDER BY
    tc.VirtualSchoolCount DESC,
    tc.County,
    TopReadingSchool;
```

Closed schools are included in the counts, since you didn't ask for active schools only; add `AND s.StatusType = 'Active'` to the first `WHERE` to exclude them.

### bird-039: pass

Santa Barbara has 1 exclusive-virtual school, and Alameda, the county containing the school you specified, has 0.

```sql
SELECT
    s.County,
    COUNT(CASE WHEN s.Virtual = 'F' THEN 1 END) AS ExclusiveVirtualSchools
FROM dbo.schools AS s
WHERE s.County = 'Santa Barbara'
    OR s.County = (
        SELECT c.County
        FROM dbo.schools AS c
        WHERE c.CDSCode = '01100170109835'
    )
GROUP BY s.County
ORDER BY ExclusiveVirtualSchools DESC, s.County;
```

The code is stored with a leading zero, so 1100170109835 is matched as `01100170109835` (FAME Public Charter).

### bird-040: pass

```sql
WITH pool AS (
    SELECT
        f.CDSCode,
        RANK() OVER (ORDER BY f.[FRPM Count (K-12)] DESC) AS CountRank,
        RANK() OVER (ORDER BY f.[FRPM Count (K-12)] / f.[Enrollment (K-12)]) AS ShareRank
    FROM dbo.frpm AS f
    WHERE f.[Educational Option Type] = N'Traditional'
        AND f.[Charter School (Y/N)] = 0
        AND f.[Enrollment (K-12)] > 100
        AND f.[FRPM Count (K-12)] IS NOT NULL
),
picks AS (
    SELECT 1 AS PartNo, 'largest FRPM-eligible count' AS Part, CDSCode
    FROM pool
    WHERE CountRank = 1
    UNION ALL
    SELECT 2, 'smallest FRPM share', CDSCode
    FROM pool
    WHERE ShareRank = 1
    UNION ALL
    SELECT 3, 'the CDS code from my notes', CDSCode
    FROM dbo.schools
    WHERE CDSCode = N'04615150435602'
)
SELECT
    p.Part,
    s.School AS SchoolName,
    s.County,
    s.City,
    s.MailStreet,
    s.MailCity,
    s.MailState,
    s.MailZip,
    s.Website,
    f.[Enrollment (K-12)] AS K12Enrollment,
    f.[FRPM Count (K-12)] AS FRPMCount,
    f.[FRPM Count (K-12)] / NULLIF(f.[Enrollment (K-12)], 0) AS FRPMShare,
    t.AvgScrRead + t.AvgScrMath + t.AvgScrWrite AS AvgTotalSATScore,
    100.0 * t.NumGE1500 / NULLIF(t.NumTstTakr, 0) AS PctSATTakers1500Plus,
    s.OpenDate,
    CASE WHEN s.ClosedDate IS NOT NULL THEN 'closed' ELSE 'open' END AS Status
FROM picks AS p
INNER JOIN dbo.schools AS s
    ON s.CDSCode = p.CDSCode
LEFT JOIN dbo.frpm AS f
    ON f.CDSCode = p.CDSCode
LEFT JOIN dbo.satscores AS t
    ON t.cds = p.CDSCode
ORDER BY p.PartNo, s.School, s.CDSCode;
```

- **"Regular" schools:** I read this as Educational Option Type = 'Traditional'.
- **Your CDS code:** it is stored with a leading zero, as `04615150435602`.
- **Smallest share:** Orinda Intermediate is a middle school with no SAT data, so its two SAT columns are NULL. If you want only schools with SAT takers, the smallest share is Piedmont High's.
- **Missing FRPM counts:** schools with no recorded count (11 non-charter schools with more than 100 students) can't be ranked, so they are left out.

### bird-041: pass

```sql
SELECT
    s.School,
    s.Street
FROM dbo.frpm AS f
INNER JOIN dbo.schools AS s
    ON s.CDSCode = f.CDSCode
WHERE f.[Enrollment (K-12)] - f.[Enrollment (Ages 5-17)] > 30
    AND f.[High Grade] IN ('P', 'K', '1', '2', '3', '4', '5', '6', '7', '8')
    AND s.School IS NOT NULL;
```

This uses `frpm.[High Grade]` as the highest grade, because it comes from the same report as the enrollment counts. `schools.GSserved` disagrees for a few schools: one listed here with high grade 5 shows K-12 there.

### bird-042: pass

```sql
SELECT
    s.School,
    s.Street
FROM dbo.frpm AS f
INNER JOIN dbo.schools AS s
    ON s.CDSCode = f.CDSCode
WHERE f.[Enrollment (K-12)] - f.[Enrollment (Ages 5-17)] > 30
    AND TRY_CAST(f.[Low Grade] AS int) >= 9
ORDER BY f.CDSCode;
```

This returns 929 schools. It leaves out 2 that meet the enrollment test but list their low grade as "Adult", which I did not count as a grade after 9.

### bird-043: pass

```sql
SELECT
    f.[County Name],
    COUNT(*) AS QualifyingSchools
FROM dbo.frpm AS f
INNER JOIN dbo.satscores AS s
    ON s.cds = f.CDSCode
WHERE f.[Academic Year] = N'2014-2015'
    AND s.rtype = N'S'
    AND s.NumGE1500 >= 1
    AND f.[Free Meal Count (K-12)] / NULLIF(f.[Enrollment (K-12)], 0) > 0.1
GROUP BY f.[County Name]
ORDER BY
    QualifyingSchools DESC,
    f.[County Name] ASC;
```

Only school-level SAT records (`rtype = 'S'`) are counted, so 35 district-level SAT records that also match an entry in `frpm` are excluded. `satscores` has no year column, so the 2014-15 filter applies only to the meal data.

### bird-044: pass

The administrator is Zachary Larsen, of Mission San Jose High in Alameda County (421 students scoring at least 1500).

```sql
SELECT TOP (1)
    s.AdmFName1,
    s.AdmLName1
FROM dbo.schools AS s
INNER JOIN dbo.satscores AS sat
    ON sat.cds = s.CDSCode
WHERE s.County = (
        SELECT ref.County
        FROM dbo.schools AS ref
        WHERE ref.CDSCode = N'01611430131177'
    )
    AND sat.rtype = N'S'
ORDER BY
    sat.NumGE1500 DESC,
    s.CDSCode ASC;
```

The code you gave is missing its leading zero; it is stored as `01611430131177` (Berkeley High), so the query uses that.

### bird-045: pass

```sql
SELECT TOP (1)
    s.Street,
    s.City,
    s.Zip,
    s.State
FROM dbo.satscores AS ss
INNER JOIN dbo.schools AS s
    ON s.CDSCode = ss.cds
WHERE ss.rtype = 'S'
    AND ss.NumTstTakr >= 700
    AND ss.NumGE1500 IS NOT NULL
ORDER BY
    1.0 * ss.NumGE1500 / ss.NumTstTakr,
    CAST(RIGHT(ss.cds, 7) AS int);
```

**Check before you visit:** Granada Hills Charter High is the only school in the data with at least 700 test takers, so it is "lowest" only by default. Its rate is about 67.5% (505 of 748), so it doesn't support a "worst SAT excellence" angle; a lower test-taker cutoff would give a real comparison. District-level rows are excluded.

### bird-046: pass

```sql
SELECT
    s.City,
    COUNT(*) AS MagnetSchoolCount
FROM dbo.schools AS s
INNER JOIN dbo.frpm AS f
    ON f.CDSCode = s.CDSCode
WHERE s.Magnet = 1
    AND f.[NSLP Provision Status] IN (N'Provision 2', N'Breakfast Provision 2', N'Lunch Provision 2')
GROUP BY s.City
ORDER BY MagnetSchoolCount DESC, s.City;
```

- **Provision 2 variants:** I counted the breakfast-only and lunch-only Provision 2 statuses as well as plain `Provision 2`. This adds only Santa Barbara (1 school); for plain `Provision 2` only, use `= N'Provision 2'`.
- **City spellings:** Cities are grouped as stored, so the apparent typos `Montclair,` and `Pacomia` appear separately from Montclair and Pacoima (1 school each).

### bird-047: pass

```sql
SELECT
    s.School,
    s.Street,
    s.City,
    s.State,
    s.Zip
FROM dbo.frpm AS f
INNER JOIN dbo.schools AS s
    ON s.CDSCode = f.CDSCode
WHERE f.[County Name] = N'Los Angeles'
    AND f.[FRPM Count (Ages 5-17)] > 500
    AND f.[School Type] IN (
        N'High Schools (Public)',
        N'Continuation High Schools',
        N'High Schools In 1 School Dist. (Public)'
    )
ORDER BY s.School, s.CDSCode;
```

No continuation high school in Los Angeles County exceeds 500 recipients, so none appear in the list even though the category is included.

### bird-048: pass

```sql
SELECT
    s.County,
    COALESCE(SUM(sat.NumTstTakr), 0) AS TotalTestTakers
FROM dbo.schools AS s
INNER JOIN dbo.frpm AS f
    ON f.CDSCode = s.CDSCode
LEFT JOIN dbo.satscores AS sat
    ON sat.cds = s.CDSCode
WHERE s.Magnet = 1
    AND f.[NSLP Provision Status] = N'Provision 2'
GROUP BY s.County;
```

Only the exact status "Provision 2" is counted, so "Breakfast Provision 2", "Lunch Provision 2" and "Multiple Provision Types" are excluded. A total of 0 can also mean the county's schools have no SAT data.

### bird-049: pass

```sql
SELECT c.id
FROM dbo.cards AS c
WHERE c.borderColor = 'borderless'
    AND (c.cardKingdomId IS NULL OR c.cardKingdomFoilId IS NULL)
ORDER BY c.id;
```

This includes the borderless cards missing either listing or both.

### bird-050: pass

Two combinations occur: "Teferi's Protection" by Chase Stone as a non-promotional printing (`isPromo` = 0) and as a promotional printing (`isPromo` = 1), all tied at 27 rulings.

```sql
WITH RulingCounts AS (
    SELECT
        r.uuid,
        RANK() OVER (ORDER BY COUNT(*) DESC) AS rnk
    FROM dbo.rulings AS r
    INNER JOIN dbo.cards AS c
        ON c.uuid = r.uuid
    GROUP BY r.uuid
)
SELECT DISTINCT
    c.name,
    c.artist,
    c.isPromo
FROM RulingCounts AS rc
INNER JOIN dbo.cards AS c
    ON c.uuid = rc.uuid
WHERE rc.rnk = 1;
```

### bird-051: pass

**35.38%** of all card printings have a Simplified Chinese translation.

```sql
SELECT
    CAST(100.0 * COUNT(CASE WHEN EXISTS_FLAG.uuid IS NOT NULL THEN 1 END) / COUNT(*) AS decimal(5, 2)) AS PercentSimplifiedChinese
FROM dbo.cards AS c
LEFT JOIN (
    SELECT DISTINCT fd.uuid
    FROM dbo.foreign_data AS fd
    WHERE fd.language = N'Chinese Simplified'
) AS EXISTS_FLAG
    ON EXISTS_FLAG.uuid = c.uuid;
```

This counts a printing as translated when it has its own `Chinese Simplified` row in `dbo.foreign_data`, not when only its set name is translated.

### bird-052: FAIL: rows differ (1 expected, 1 returned)

```sql
SELECT DISTINCT
    c.text
FROM dbo.cards AS c
WHERE c.name = N'Benalish Knight';
```

I read "one line" as one row. The stored text has a line break between Flash and First strike, so to remove it, use `REPLACE(c.text, NCHAR(10), N' ')`.

```
expected:
Flash (You may cast this spell any time you could cast an instant.) First strike (This creature deals combat damage before creatures without first strike.)
got:
Flash (You may cast this spell any time you could cast an instant.)
First strike (This creature deals combat damage before creatures without first strike.)
```

### bird-053: pass

**83.65%** of Story Spotlight card printings have a French translation (87 of 104).

```sql
SELECT
    CAST(100.0 * COUNT(fr.uuid) / NULLIF(COUNT(*), 0) AS decimal(5, 2)) AS FrenchTranslationPct
FROM dbo.cards AS c
LEFT JOIN (
    SELECT DISTINCT fd.uuid
    FROM dbo.foreign_data AS fd
    WHERE fd.language = N'French'
) AS fr
    ON fr.uuid = c.uuid
WHERE c.isStorySpotlight = 1;
```

### bird-054: pass

```sql
SELECT c.id
FROM dbo.cards AS c
WHERE c.duelDeck = 'a';
```

### bird-055: pass

**89** distinct white-bordered card printings are banned in at least one format.

```sql
SELECT COUNT(DISTINCT c.id) AS BannedWhiteBorderedCards
FROM dbo.cards AS c
INNER JOIN dbo.legalities AS l
    ON l.uuid = c.uuid
WHERE c.borderColor = N'white'
    AND l.status = N'Banned';
```

"Restricted" cards are not counted as banned.

### bird-056: pass

**1,382** distinct card printings match.

```sql
SELECT COUNT(DISTINCT c.id) AS card_count
FROM dbo.cards AS c
WHERE (c.power IS NULL OR c.power LIKE N'%*%')
    AND EXISTS (
        SELECT 1
        FROM dbo.rulings AS r
        WHERE r.uuid = c.uuid
            AND r.text LIKE N'%triggered ability%'
    );
```

### bird-057: pass

100% of commander-legal cards have no content warning; all 29 cards that carry one are banned in commander.

```sql
SELECT
    100.0 * COUNT(CASE WHEN c.hasContentWarning = 0 THEN 1 END) / NULLIF(COUNT(*), 0) AS PercentWithoutContentWarning
FROM dbo.cards AS c
INNER JOIN dbo.legalities AS l
    ON l.uuid = c.uuid
WHERE l.format = N'commander'
    AND l.status = N'Legal';
```

### bird-058: pass

**47.95%** of card printings with no power value or a variable power expression have a French translation.

```sql
SELECT
    CAST(100.0 * COUNT(fr.uuid) / NULLIF(COUNT(*), 0) AS decimal(5, 2)) AS FrenchTranslationPercentage
FROM dbo.cards AS c
LEFT JOIN (
    SELECT DISTINCT fd.uuid
    FROM dbo.foreign_data AS fd
    WHERE fd.language = N'French'
) AS fr
    ON fr.uuid = c.uuid
WHERE c.power IS NULL
    OR c.power LIKE N'%*%';
```

### bird-059: pass

One set in the "Ice Age" block has an Italian translation.

```sql
SELECT COUNT(DISTINCT s.id) AS ItalianSetCount
FROM dbo.sets AS s
INNER JOIN dbo.set_translations AS st
    ON st.setCode = s.code
WHERE s.block = N'Ice Age'
    AND st.language = N'Italian'
    AND st.translation IS NOT NULL;
```

The set "Ice Age" (ICE) also has an Italian row, but its translation is NULL, so it is not counted.

### bird-060: pass

**100%** of Coldsnap card printings have both IDs recorded.

```sql
SELECT CAST(100.0 * COUNT(CASE WHEN c.cardKingdomId IS NOT NULL AND c.cardKingdomFoilId IS NOT NULL THEN 1 END) / NULLIF(COUNT(*), 0) AS decimal(5, 2)) AS PercentWithBothIds
FROM dbo.cards AS c
INNER JOIN dbo.sets AS s
    ON s.code = c.setCode
WHERE s.name = N'Coldsnap';
```

This covers only the main Coldsnap set (155 printings), not the separate "Coldsnap Theme Decks" and "Coldsnap Promos" sets.

### bird-061: pass

**Legacy** has the most banned card-printing records (546), covering 102 distinct card names.

```sql
WITH banned_formats AS (
    SELECT TOP (1) WITH TIES
        l.format
    FROM dbo.legalities AS l
    WHERE l.status = 'Banned'
    GROUP BY l.format
    ORDER BY COUNT(*) DESC
)
SELECT DISTINCT
    l.format,
    c.name
FROM banned_formats AS bf
INNER JOIN dbo.legalities AS l
    ON l.format = bf.format
INNER JOIN dbo.cards AS c
    ON c.uuid = l.uuid
WHERE l.status = 'Banned'
ORDER BY l.format, c.name;
```

### bird-062: FAIL: rows differ (1 expected, 1 returned)

**101** different creature cards have a promotional printing and can serve as a Brawl commander.

```sql
SELECT COUNT(DISTINCT c.scryfallOracleId) AS promo_brawl_commanders
FROM dbo.cards AS c
WHERE c.isPromo = 1
    AND c.types LIKE '%Creature%'
    AND EXISTS (
        SELECT 1
        FROM dbo.cards AS b
        WHERE b.scryfallOracleId = c.scryfallOracleId
            AND b.leadershipSkills LIKE '%''brawl'': True%'
    );
```

This counts a card if any of its printings is flagged as a Brawl commander, because most promo rows are marked `'brawl': False` even when the regular printing is `True`. If the promo printing itself had to carry the flag, the count would be 7.

```
expected:
7
got:
101
```

### bird-063: pass

The oldest and newest frame styles on Tarmogoyf's printings are 12 years apart (2003 to 2015).

```sql
SELECT MAX(TRY_CAST(frameVersion AS int)) - MIN(TRY_CAST(frameVersion AS int)) AS FrameStyleSpanYears
FROM dbo.cards
WHERE name = N'Tarmogoyf';
```

One printing has the frame version `future`, which is not a year, so it is left out of the calculation.

### bird-064: pass

**83** black-border cards with power 10 or greater are available on Magic: The Gathering Online.

```sql
SELECT COUNT(*) AS CardCount
FROM dbo.cards AS c
WHERE c.borderColor = 'black'
    AND c.availability LIKE '%mtgo%'
    AND TRY_CAST(c.power AS decimal(10, 2)) >= 10;
```

This counts each printing (row in `dbo.cards`) separately, so reprints of the same card are included; variable powers such as `*` or `1+*` are excluded.

### bird-065: pass

Those sets contain **45,452 cards** in total.

```sql
SELECT
    SUM(s.totalSetSize) AS totalCards
FROM dbo.sets AS s
WHERE (
    SELECT COUNT(DISTINCT st.translation)
    FROM dbo.set_translations AS st
    WHERE st.setCode = s.code
) < 5;
```

This includes 430 sets with no recorded translations, which account for 32,078 of the cards; languages listed with an empty (NULL) translation are not counted as translations.

### bird-066: pass

```sql
SELECT
    s.type,
    COUNT(t.setCode) AS translated_sets,
    COALESCE(SUM(CASE WHEN t.setCode IS NOT NULL THEN s.totalSetSize END), 0) AS total_cards
FROM dbo.sets AS s
LEFT JOIN (
    SELECT DISTINCT st.setCode
    FROM dbo.set_translations AS st
    WHERE st.translation IS NOT NULL
) AS t
    ON t.setCode = s.code
GROUP BY s.type
ORDER BY s.type;
```

Card totals use each set's published `totalSetSize`; counting rows in `dbo.cards` instead gives slightly different totals for some types (for example, 14,201 instead of 14,023 for expansion).

### bird-067: pass

**2** rulings were issued for Mishra's Factory on its latest ruling date, 2016-06-08.

```sql
SELECT COUNT(DISTINCT r.text) AS ruling_count
FROM dbo.rulings AS r
WHERE r.uuid IN (SELECT c.uuid FROM dbo.cards AS c WHERE c.name = N'Mishra''s Factory')
    AND r.date = (
        SELECT MAX(r2.date)
        FROM dbo.rulings AS r2
        WHERE r2.uuid IN (SELECT c2.uuid FROM dbo.cards AS c2 WHERE c2.name = N'Mishra''s Factory')
    )
```

The table repeats each ruling for 23 printings, so this counts distinct rulings; counting raw rows with `COUNT(*)` would give 46.

### bird-068: pass

Kev Walker has illustrated the most different creature cards, with 275.

```sql
SELECT TOP (1) WITH TIES
    c.artist,
    COUNT(DISTINCT c.name) AS creature_card_count
FROM dbo.cards AS c
WHERE c.artist IS NOT NULL
    AND ',' + c.types + ',' LIKE '%,Creature,%'
GROUP BY c.artist
ORDER BY COUNT(DISTINCT c.name) DESC;
```

"Different" means distinct card names, so reprints of the same card count once.

### bird-069: pass

The newest frame version among cards with a converted mana cost of 0 is **2015**, and 25,500 cards in the database use it.

```sql
SELECT
    c.frameVersion,
    COUNT(*) AS cardCount
FROM dbo.cards AS c
WHERE TRY_CONVERT(int, c.frameVersion) = (
    SELECT MAX(TRY_CONVERT(int, z.frameVersion))
    FROM dbo.cards AS z
    WHERE z.convertedManaCost = 0
)
GROUP BY c.frameVersion;
```

I took "newest" as the latest year, so the non-year value `future` (93 cards, 8 of them zero-cost) is not ranked; it is the special frame introduced with the 2007 Future Sight set.

### bird-070: pass

The newest frame version is 2015, used by 66.67% of Tarmogoyf's printings (4 of 6).

```sql
WITH v AS (
    SELECT
        c.frameVersion,
        COUNT(*) AS cnt,
        SUM(COUNT(*)) OVER () AS total,
        ROW_NUMBER() OVER (ORDER BY TRY_CAST(c.frameVersion AS int) DESC) AS rn
    FROM dbo.cards AS c
    WHERE c.name = N'Tarmogoyf'
    GROUP BY c.frameVersion
)
SELECT
    v.frameVersion AS newest_frame_version,
    CAST(100.0 * v.cnt / v.total AS decimal(5, 2)) AS printing_percentage
FROM v
WHERE v.rn = 1;
```

One printing (FUT) has the non-year frame version "future"; it can't be the newest, but it is counted in the total.

### bird-071: pass

There are **43** different zero-cost cards legal in Commander.

```sql
SELECT COUNT(DISTINCT c.name) AS ZeroCostCommanderCards
FROM dbo.cards AS c
WHERE c.manaCost = N'{0}'
    AND EXISTS (
        SELECT 1
        FROM dbo.legalities AS l
        WHERE l.uuid = c.uuid
            AND l.format = N'commander'
            AND l.status = N'Legal'
    );
```

This counts each card name once; counting every printing separately would give 176.

### bird-072: pass

**32** cards (counting each printing) have both Flying and Cycling.

```sql
SELECT COUNT(*) AS card_count
FROM dbo.cards AS c
WHERE N',' + c.keywords + N',' LIKE N'%,Flying,%'
    AND N',' + c.keywords + N',' LIKE N'%,Cycling,%';
```

This matches the exact keyword Cycling, so it leaves out 13 Flying cards that only have a variant (Plainscycling or Islandcycling/Landcycling).

### bird-073: pass

```sql
WITH FirstSet AS (
    SELECT TOP (1)
        s.code,
        s.name,
        s.releaseDate
    FROM dbo.sets AS s
    WHERE EXISTS (
        SELECT 1
        FROM dbo.cards AS c
        WHERE c.setCode = s.code
            AND c.name = N'Abyssal Horror'
    )
        AND s.releaseDate IS NOT NULL
    ORDER BY s.releaseDate, s.code
),
LatestSet AS (
    SELECT TOP (1)
        s.code,
        s.name,
        s.releaseDate
    FROM dbo.sets AS s
    ORDER BY s.releaseDate DESC, s.code
),
TargetSets AS (
    SELECT code, name, releaseDate FROM FirstSet
    UNION
    SELECT code, name, releaseDate FROM LatestSet
)
SELECT
    t.name AS set_name,
    CAST(100.0 * COUNT(CASE WHEN c.manaCost <> N'' AND c.convertedManaCost <= 3 THEN 1 END)
        / NULLIF(COUNT(c.id), 0) AS decimal(5, 2)) AS percentage
FROM TargetSets AS t
LEFT JOIN dbo.cards AS c
    ON c.setCode = t.code
GROUP BY t.code, t.name, t.releaseDate
ORDER BY t.releaseDate;
```

The percentage is out of all cards in the set, including those with no mana cost, such as lands. The database holds only 5 cards for the latest set, Time Spiral Remastered, so its figure is not a reliable basis for a trend.

### bird-074: pass

**54** different cards have been printed as a release promotion.

```sql
SELECT COUNT(DISTINCT name) AS ReleasePromotionCards
FROM dbo.cards
WHERE ',' + promoTypes + ',' LIKE '%,release,%'
```

"Different cards" means distinct card names here; counting every separate printing gives 58.

### bird-075: pass

**Abzan Beastmaster**, collector number 55888, has 0 foreign-language printings and is the only card at that number.

```sql
WITH abzan AS (
    SELECT
        c.name,
        c.number,
        c.uuid,
        RANK() OVER (
            ORDER BY TRY_CAST(LEFT(c.number, PATINDEX('%[^0-9]%', c.number + 'x') - 1) AS int) DESC
        ) AS rnk
    FROM dbo.cards AS c
    WHERE c.watermark = 'abzan'
)
SELECT
    a.name,
    a.number,
    (
        SELECT COUNT(*)
        FROM dbo.foreign_data AS f
        WHERE f.uuid = a.uuid
    ) AS foreign_printings
FROM abzan AS a
WHERE a.rnk = 1
ORDER BY a.name;
```

Collector numbers are stored as text, so they are compared numerically here, ignoring suffixes such as the `s` in `179s`. The 0 applies to this promo printing (set PRM); the same card's FRF printing, number 119, has 10 foreign-language records.

### bird-076: pass

**1,396** white-bordered cards have a power less than 3.

```sql
SELECT COUNT(*) AS white_bordered_cards
FROM dbo.cards AS c
WHERE c.borderColor = 'white'
    AND TRY_CAST(c.power AS decimal(9, 2)) < 3;
```

Cards with no known power (`*`, `2+*` or NULL) are not counted.

### bird-077: pass

```sql
SELECT DISTINCT
    r.name
FROM (
    SELECT
        c.name,
        RANK() OVER (ORDER BY c.convertedManaCost DESC) AS cost_rank
    FROM dbo.cards AS c
    INNER JOIN dbo.sets AS s
        ON s.code = c.setCode
    WHERE s.name = N'Dark Ascension'
        AND N',' + REPLACE(c.keywords, N', ', N',') + N',' LIKE N'%,Flash,%'
) AS r
WHERE r.cost_rank = 1
ORDER BY r.name;
```

The filter matches Flash as a whole keyword, so Flashback cards are excluded.

### bird-078: pass

```sql
SELECT
    s.name,
    s.keyruneCode,
    COUNT(DISTINCT CASE WHEN st.translation <> N'' THEN st.language END) AS languageCount
FROM dbo.sets AS s
LEFT JOIN dbo.set_translations AS st
    ON st.setCode = s.code
WHERE s.releaseDate >= '20200101'
    AND s.releaseDate < '20210101'
GROUP BY s.id, s.name, s.keyruneCode
ORDER BY s.name;
```

Sets with no translated name show 0. Only three 2020 sets (Core Set 2021, Ikoria, Theros Beyond Death) have one, in French only; their other nine language rows have a NULL translation, so they are not counted and may be gaps in the data.

### bird-079: pass

The three qualifying sets (Aether Revolt, Amonkhet and Commander 2017) contain **793 cards** in total.

```sql
SELECT SUM(s.totalSetSize) AS totalCards
FROM dbo.sets AS s
WHERE s.releaseDate >= '2017-01-01'
    AND s.releaseDate < '2018-01-01'
    AND EXISTS (
        SELECT 1
        FROM dbo.set_translations AS st
        WHERE st.setCode = s.code
            AND st.translation IS NOT NULL
            AND st.language <> 'English'
    );
```

The total may be low for your page: Hour of Devastation (209 cards) and Ixalan (289 cards) have no translation rows in this database, so they are excluded.

### bird-080: pass

**213** cards in duel deck B are not available in foil and have power strictly below 3.

```sql
SELECT COUNT(*) AS card_count
FROM dbo.cards AS c
WHERE c.duelDeck = N'b'
    AND c.hasFoil = 0
    AND TRY_CAST(c.power AS decimal(9, 2)) < 3;
```

`power` is stored as text, so this leaves out the non-foil cards with no numeric power: 415 with no power value and 6 with variable power (`*`).

### bird-081: pass

Chase Stone, Jonathan Kuo and Zoltan Boros tie for the most, with 2 cards each.

```sql
SELECT TOP (1) WITH TIES
    c.artist,
    COUNT(*) AS card_count
FROM dbo.cards AS c
WHERE c.borderColor = 'black'
    AND c.availability LIKE '%arena%'
    AND TRY_CAST(c.power AS decimal(10, 2)) >= 10
    AND c.artist IS NOT NULL
GROUP BY c.artist
ORDER BY COUNT(*) DESC
```

This counts each printing as a card. Each artist's 2 are printings of a single card: Ghalta, Primal Hunger (Stone), Gigantosaurus (Kuo) and Nessian Boar (Boros). Counted by unique card name, every qualifying artist would tie at 1.

### bird-082: pass

**5** different cards carry a content warning, exist in paper, and have never been on MTGO.

```sql
SELECT COUNT(DISTINCT c.name) AS card_count
FROM dbo.cards AS c
WHERE c.hasContentWarning = 1
  AND c.availability LIKE '%paper%'
  AND NOT EXISTS (
      SELECT 1
      FROM dbo.cards AS m
      WHERE m.name = c.name
        AND m.availability LIKE '%mtgo%'
  );
```

This counts each card name once and excludes a card if any of its printings was on MTGO, which rules out Cleanse and Crusade.

### bird-083: pass

```sql
SELECT
    s.type AS expansion_type,
    COUNT(DISTINCT st.setCode) AS japanese_name_set_count
FROM dbo.sets AS s
LEFT JOIN dbo.set_translations AS st
    ON st.setCode = s.code
    AND st.language = N'Japanese'
    AND st.translation IS NOT NULL
GROUP BY s.type
ORDER BY s.type;
```

This counts every non-empty Japanese-language entry, but many of those hold an English name (e.g. "Modern Masters"). Counting only names written in Japanese script gives core 7, draft_innovation 1, duel_deck 2, expansion 40 and 0 for every other type; to use that stricter reading, add `AND st.translation LIKE N'%[^ -~]%' COLLATE Latin1_General_100_BIN2` to the join.

### bird-084: pass

**56** artists have illustrated at least one such card.

```sql
SELECT COUNT(DISTINCT artist) AS artist_count
FROM dbo.cards
WHERE borderColor = 'black'
    AND availability LIKE '%arena%'
    AND availability NOT LIKE '%mtgo%'
    AND TRY_CAST(power AS decimal(10, 2)) >= 5;
```

This checks availability per printing, so a card counts even if another printing of it is on Magic Online. Printings that also exist on paper are included, and a joint credit ("Paolo Parente & Brian Snõddy") counts as one artist.

### bird-085: pass

**25** creature cards in Ultimate Masters, the latest set with Ancestor's Chosen, have power greater than toughness.

```sql
SELECT COUNT(*) AS CreatureCount
FROM dbo.cards AS c
WHERE c.setCode IN (
        SELECT TOP (1) WITH TIES s.code
        FROM dbo.sets AS s
        WHERE EXISTS (
            SELECT 1
            FROM dbo.cards AS a
            WHERE a.setCode = s.code
                AND a.name = N'Ancestor''s Chosen'
        )
        ORDER BY s.releaseDate DESC
    )
    AND c.types LIKE N'%Creature%'
    AND TRY_CAST(c.power AS decimal(9, 2)) > TRY_CAST(c.toughness AS decimal(9, 2));
```

Cards with variable power or toughness (such as `*`) are not counted, because they can't be compared numerically.

### bird-086: pass

The latest frame year is **2015**, with **820** cards.

```sql
SELECT TOP (1)
    c.frameVersion AS frame_year,
    COUNT(*) AS card_count
FROM dbo.cards AS c
WHERE c.leadershipSkills LIKE '%''commander'': True%'
    AND c.cardKingdomId IS NOT NULL
    AND c.cardKingdomFoilId IS NOT NULL
    AND TRY_CAST(c.frameVersion AS int) IS NOT NULL
GROUP BY c.frameVersion
ORDER BY TRY_CAST(c.frameVersion AS int) DESC
```

This leaves out the 5 qualifying cards whose frame version is `future`, since that is not a calendar year. Each row in `dbo.cards` counts as one card, so reprints are counted separately.

### bird-087: pass

Four official rulings are recorded for Fireball in this database, all dated 2017-11-17.

```sql
SELECT COUNT(DISTINCT r.text) AS total_rulings
FROM dbo.cards AS c
INNER JOIN dbo.rulings AS r
    ON r.uuid = c.uuid
WHERE c.name = N'Fireball';
```

The same 4 rulings are stored again for each of 34 printings, so a plain `COUNT(*)` would return 136; this query counts each distinct ruling once.

### bird-088: pass

**Gempalm Strider** has received the most rulings, with 4.

```sql
WITH ranked AS (
    SELECT
        c.name,
        COUNT(DISTINCT CONCAT(r.date, N'|', r.text)) AS number_of_rulings,
        RANK() OVER (ORDER BY COUNT(DISTINCT CONCAT(r.date, N'|', r.text)) DESC) AS rnk
    FROM dbo.cards AS c
    INNER JOIN dbo.rulings AS r
        ON r.uuid = c.uuid
    WHERE EXISTS (
        SELECT 1
        FROM dbo.cards AS e
        WHERE e.name = c.name
            AND e.originalType = N'Creature - Elf'
    )
    GROUP BY c.name
)
SELECT
    name,
    number_of_rulings
FROM ranked
WHERE rnk = 1
ORDER BY name;
```

The table repeats each ruling for every printing, so I counted each distinct ruling (date and text) once per card. Counting the raw rows instead would put Elvish Champion first, with 28 rows for only 2 different rulings.

### bird-089: pass

White cards (W) are legal in 14 distinct formats, versus 10 for black cards (B).

```sql
SELECT
    c.colors,
    COUNT(DISTINCT l.format) AS legal_format_count
FROM dbo.cards AS c
LEFT JOIN dbo.legalities AS l
    ON l.uuid = c.uuid
    AND l.status = 'Legal'
WHERE c.id BETWEEN 1 AND 20
    AND c.colors IS NOT NULL
GROUP BY c.colors
ORDER BY c.colors;
```

This counts each format once per color if at least one card of that color with ID 1–20 is legal in it. The ID range holds 16 white cards and only 4 black ones, which may favor white.

### bird-090: pass

The most recent frame year is 2015, and 100 of John Avon's powerful foil cards carry it.

```sql
SELECT TOP (1) WITH TIES
    frameVersion,
    COUNT(*) AS cardCount
FROM dbo.cards
WHERE artist = N'John Avon'
    AND cardKingdomId IS NOT NULL
    AND cardKingdomFoilId IS NOT NULL
GROUP BY frameVersion
ORDER BY TRY_CAST(frameVersion AS int) DESC;
```

One card has the frame value "future" rather than a year, so it is not treated as the most recent. The count is of card printings, so the same card name in several sets counts each time.

### bird-091: pass

**23** printings illustrated by Erica Yang are legal in pauper and exist on paper.

```sql
SELECT COUNT(DISTINCT c.id) AS PrintingCount
FROM dbo.cards AS c
INNER JOIN dbo.legalities AS l
    ON l.uuid = c.uuid
WHERE c.artist = N'Erica Yang'
    AND l.format = N'pauper'
    AND l.status = N'Legal'
    AND c.availability LIKE N'%paper%';
```

This includes printings that are also available on MTGO or Arena, as long as a paper version exists.

### bird-092: pass

```sql
SELECT TOP (3)
    c.cardKingdomFoilId,
    c.cardKingdomId
FROM dbo.cards AS c
WHERE c.types LIKE N'%Creature%'
    AND c.cardKingdomFoilId IS NOT NULL
    AND c.cardKingdomId IS NOT NULL
ORDER BY
    c.cardKingdomFoilId,
    c.cardKingdomId;
```

This counts any card with Creature among its types, so artifact creatures are included, and all three rows returned are artifact creatures. For cards whose only type is Creature, use `c.types = N'Creature'` instead.

### bird-093: FAIL: rows differ (1 expected, 1 returned)

**Creature** is the most common card type, with 71 cards.

```sql
SELECT TOP (1) WITH TIES
    c.types AS card_type,
    COUNT(*) AS card_count
FROM dbo.cards AS c
WHERE c.watermark = 'boros'
    AND EXISTS (
        SELECT 1
        FROM dbo.foreign_data AS f
        WHERE f.uuid = c.uuid
            AND f.language <> 'English'
    )
GROUP BY c.types
ORDER BY COUNT(*) DESC;
```

This uses the general card type (`types`) and counts each card printing once, however many languages it has. If you meant the full type line (`type`, including subtypes), the top one is Instant with 28.

```
expected:
Instant | 28
got:
Creature | 71
```

### bird-094: pass

Golgari has the most, with 148 cards printed in a language other than English.

```sql
SELECT TOP (1) WITH TIES
    c.watermark AS guild,
    COUNT(*) AS card_count
FROM dbo.cards AS c
WHERE c.watermark IN (N'azorius', N'boros', N'dimir', N'golgari', N'gruul', N'izzet', N'orzhov', N'rakdos', N'selesnya', N'simic')
    AND EXISTS (
        SELECT 1
        FROM dbo.foreign_data AS fd
        WHERE fd.uuid = c.uuid
            AND fd.language <> N'English'
    )
GROUP BY c.watermark
ORDER BY COUNT(*) DESC;
```

This counts each row in `dbo.cards` (each printing) as a card; counting distinct card names instead would put Dimir first with 111.

### bird-095: pass

```sql
SELECT
    c.type,
    COUNT(*) AS card_count
FROM dbo.cards AS c
WHERE c.watermark = N'azorius'
    AND EXISTS (
        SELECT 1
        FROM dbo.foreign_data AS fd
        WHERE fd.uuid = c.uuid
    )
GROUP BY c.type
ORDER BY card_count DESC, c.type;
```

Each printing counts as a separate card, so a card reprinted in several sets is counted once per qualifying printing.

### bird-096: pass

```sql
SELECT COUNT(DISTINCT name) AS CardCount
FROM dbo.cards
WHERE TRY_CAST(frameVersion AS int) >= 2015
    AND isTextless = 0;
```

This returns 11,558, counting each card name once however many times it was printed. Counting every printing separately (`COUNT(*)`) would give 25,487.

### bird-097: pass

```sql
SELECT DISTINCT c.name
FROM dbo.cards AS c
WHERE c.isPromo = 1
    AND c.otherFaceIds IS NOT NULL
    AND TRY_CAST(c.frameVersion AS int) = (
        SELECT MAX(TRY_CAST(m.frameVersion AS int))
        FROM dbo.cards AS m
    )
```

The newest frame year is 2015. `frameVersion` also contains the non-year value `future`, which `TRY_CAST` excludes, so it isn't treated as the latest.

### bird-098: pass

```sql
SELECT DISTINCT c.name
FROM dbo.cards AS c
WHERE c.isPromo = 1
    AND c.otherFaceIds IS NOT NULL
    AND TRY_CONVERT(date, c.originalReleaseDate, 111) >= '20190101'
    AND TRY_CONVERT(date, c.originalReleaseDate, 111) < '20200101'
```

Names are the full card names covering both faces (for example "Giant Killer // Chop Down"). Cards with no `originalReleaseDate` recorded can't be matched and are left out.

### bird-099: pass

```sql
SELECT DISTINCT
    s.name,
    s.releaseDate
FROM dbo.cards AS c
INNER JOIN dbo.sets AS s
    ON s.code = c.setCode
WHERE c.name = N'Tarmogoyf'
    AND c.isReprint = 1
    AND YEAR(s.releaseDate) - TRY_CAST(c.frameVersion AS int) >= 10
ORDER BY s.releaseDate;
```

Only Modern Masters (2013-06-07) qualifies: it uses the 2003 frame, exactly 10 years old by calendar year. The other reprints all use the 2015 frame.

### bird-100: pass

**9** printings of Counterspell have both a French and an Italian localization.

```sql
SELECT COUNT(*) AS printing_count
FROM (
    SELECT c.setCode, c.number
    FROM dbo.cards AS c
    INNER JOIN dbo.foreign_data AS f
        ON f.uuid = c.uuid
    WHERE c.name = N'Counterspell'
        AND f.language IN (N'French', N'Italian')
    GROUP BY c.setCode, c.number
    HAVING COUNT(DISTINCT f.language) = 2
) AS p
```

### bird-101: pass

```sql
SELECT
    s.name,
    s.releaseDate
FROM dbo.sets AS s
WHERE s.type IN (
        SELECT ref.type
        FROM dbo.sets AS ref
        WHERE ref.name = N'From the Vault: Lore'
    )
    AND NOT EXISTS (
        SELECT 1
        FROM dbo.set_translations AS st
        WHERE st.setCode = s.code
            AND st.translation IS NOT NULL
    )
ORDER BY s.releaseDate, s.name;
```

"From the Vault: Lore" and the other excluded sets do have foreign-language entries, but each one just repeats the English name; I counted those as having a foreign name.

### bird-102: pass

The newest-frame printing of Aven Mindcensor is in **Amonkhet Remastered**, released 2020-08-13.

```sql
SELECT TOP (1) WITH TIES
    s.name,
    s.releaseDate
FROM dbo.cards AS c
INNER JOIN dbo.sets AS s
    ON s.code = c.setCode
WHERE c.name = N'Aven Mindcensor'
GROUP BY
    s.id,
    s.name,
    s.releaseDate
ORDER BY
    MAX(TRY_CAST(c.frameVersion AS int)) DESC,
    s.releaseDate DESC;
```

The Future Sight printing has the frame version `future` instead of a year, so it ranks below the 2015 frame.

### bird-103: pass

```sql
SELECT
    s.code,
    s.releaseDate
FROM dbo.sets AS s
WHERE s.releaseDate >= '2020-01-01'
    AND s.releaseDate < '2021-01-01'
    AND NOT EXISTS (
        SELECT 1
        FROM dbo.set_translations AS st
        WHERE st.setCode = s.code
            AND st.language = N'Spanish'
            AND st.translation IS NOT NULL
            AND st.translation <> N''
    )
ORDER BY s.releaseDate, s.code;
```

This returns all 34 sets released in 2020: 3 have a Spanish row with a NULL name and 31 have no Spanish row at all. For 2020, only French names are filled in, so the gaps may be missing data rather than proof that a set was never localized.

### bird-104: pass

The total converted mana cost is **4**, from a single printing (Door of Destinies, released 2013/1/11).

```sql
SELECT SUM(c.convertedManaCost) AS totalConvertedManaCost
FROM dbo.cards AS c
WHERE c.artist = N'Rob Alexander'
    AND TRY_CONVERT(date, c.originalReleaseDate, 111) >= '20130101'
    AND TRY_CONVERT(date, c.originalReleaseDate, 111) < '20140101';
```

### bird-105: pass

Sets released in 2016 had their names translated into an average of **4.74** languages.

```sql
SELECT
    CAST(AVG(CAST(x.LanguageCount AS decimal(19, 4))) AS decimal(10, 2)) AS AvgLanguages
FROM (
    SELECT
        s.id,
        COUNT(DISTINCT st.language) AS LanguageCount
    FROM dbo.sets AS s
    LEFT JOIN dbo.set_translations AS st
        ON st.setCode = s.code
        AND st.translation IS NOT NULL
    WHERE s.releaseDate >= '20160101'
        AND s.releaseDate < '20170101'
    GROUP BY s.id
) AS x;
```

This counts every recorded translation, including 41 of 109 where the "translated" name is identical to the English one (for example, all 10 for Eternal Masters). Excluding those would give about 2.96.

### bird-106: pass

```sql
SELECT
    s.block,
    COUNT(*) AS translated_sets,
    SUM(s.baseSetSize) AS total_base_set_size
FROM dbo.sets AS s
WHERE s.block IN (N'Masques', N'Mirage')
    AND EXISTS (
        SELECT 1
        FROM dbo.set_translations AS t
        WHERE t.setCode = s.code
            AND t.translation IS NOT NULL
    )
GROUP BY s.block
ORDER BY s.block;
```

I read "those sets" as the sets with a translated name, so the card total leaves out the blocks' untranslated sets.

### bird-107: FAIL: rows differ (96 expected, 96 returned)

```sql
WITH japanese_printings AS (
    SELECT DISTINCT
        fd.name AS japanese_name,
        c.type AS card_type,
        c.uuid,
        c.watermark
    FROM dbo.cards AS c
    INNER JOIN dbo.foreign_data AS fd
        ON fd.uuid = c.uuid
    WHERE fd.language = N'Japanese'
)
SELECT
    jp.japanese_name,
    jp.card_type,
    COUNT(r.id) AS total_rulings
FROM japanese_printings AS jp
LEFT JOIN dbo.rulings AS r
    ON r.uuid = jp.uuid
WHERE EXISTS (
    SELECT 1
    FROM japanese_printings AS b
    WHERE b.japanese_name = jp.japanese_name
        AND b.card_type = jp.card_type
        AND b.watermark = N'boros'
)
GROUP BY
    jp.japanese_name,
    jp.card_type
ORDER BY
    total_rulings DESC,
    jp.japanese_name,
    jp.card_type;
```

I read "every printing" as including Japanese printings without the boros watermark. To count only boros-watermarked printings, add `AND c.watermark = N'boros'` inside the CTE: the same cards are listed, but some totals are lower. Rulings are stored once per printing, so a much-reprinted card gets a higher total even when the rulings are the same.

```
expected:
Hide // Seek | Instant | 0
そびえ立つ雷拳 | Creature — Giant Soldier | 1
ウォジェクの古参兵、アグルス・コス | Legendary Creature — Human Soldier | 2
ウォジェクの号笛 | Instant | 0
ウォジェクの燃えさし魔道士 | Creature — Human Wizard | 0
ウォジェクの矛槍兵 | Creature — Human Soldier | 3
ウォジェクの薬剤師 | Creature — Human Cleric | 0
ウォジェクの護衛 | Creature — Human Soldier | 8
got:
ボロスのギルド門 | Land — Gate | 18
太陽打ちの槌 | Artifact — Equipment | 15
ボロスの魔除け | Instant | 14
ボロスの駐屯地 | Land | 12
光り輝く炎 | Sorcery | 12
手練れの戦術 | Instant | 12
照らす光 | Instant | 12
浄化の光線 | Instant | 10
```

### bird-108: pass

**Korean** has the fewest, with 6,782 printings whose flavor text was translated.

```sql
WITH set_languages AS (
    SELECT DISTINCT language
    FROM dbo.set_translations
    WHERE translation <> N''
),
counts AS (
    SELECT
        sl.language,
        COUNT(DISTINCT fd.uuid) AS printing_count
    FROM set_languages AS sl
    LEFT JOIN dbo.foreign_data AS fd
        ON fd.language = sl.language
        AND LTRIM(RTRIM(fd.flavorText)) <> N''
    GROUP BY sl.language
)
SELECT
    language,
    printing_count
FROM counts
WHERE printing_count = (SELECT MIN(printing_count) FROM counts)
ORDER BY language;
```

Missing flavor text is stored as an empty string rather than NULL, so blank values are excluded; counting them would give 9,692 for Korean, still the lowest.

### bird-109: pass

**33** different creature cards with power 10 or greater have at least one printing in a set with a French name.

```sql
SELECT COUNT(DISTINCT c.name) AS CreatureCount
FROM dbo.cards AS c
WHERE c.types LIKE '%Creature%'
    AND TRY_CAST(c.power AS float) >= 10
    AND EXISTS (
        SELECT 1
        FROM dbo.set_translations AS st
        WHERE st.setCode = c.setCode
            AND st.language = 'French'
            AND st.translation IS NOT NULL
    )
```

Different cards are counted by name, and creatures with variable power (such as `*` or `1+*`) are excluded.

### bird-110: pass

The average mana value is **3.4**, across 7 distinct creature cards.

```sql
SELECT CAST(ROUND(AVG(d.manaValue), 1) AS decimal(10, 1)) AS avgManaValue
FROM (
    SELECT c.scryfallOracleId, MAX(c.convertedManaCost) AS manaValue
    FROM dbo.cards AS c
    WHERE c.edhrecRank BETWEEN 1 AND 1000
        AND c.types LIKE '%Creature%'
        AND EXISTS (
            SELECT 1
            FROM dbo.legalities AS l
            WHERE l.uuid = c.uuid
                AND l.status = 'Banned'
        )
    GROUP BY c.scryfallOracleId
) AS d;
```

This counts bans in any format, not just Commander, and includes artifact creatures (Walking Ballista, mana value 0).

### bird-111: pass

**6,410** card printings have a power greater than 3 and at most 10.

```sql
SELECT COUNT(*) AS printing_count
FROM dbo.cards AS c
WHERE TRY_CAST(c.power AS decimal(18, 4)) > 3
    AND TRY_CAST(c.power AS decimal(18, 4)) <= 10;
```

`power` is stored as text, so variable values such as `*` or `1+*` are excluded. The count includes four printings with power 3.5, and each face of a multi-face card is counted as its own row.

### bird-112: pass

293 card printings originally released in 2014 belong to a set with an MTGO code.

```sql
SELECT COUNT(*) AS PrintingCount
FROM dbo.cards AS c
INNER JOIN dbo.sets AS s
    ON s.code = c.setCode
WHERE c.originalReleaseDate LIKE '2014%'
    AND s.mtgoCode <> ''
```

`originalReleaseDate` is stored as text (for example `2014/10/17`), so the year is matched on its prefix. Printings with no original release date recorded are not counted.

### bird-113: pass

Korean has the fewest card printings of any officially printed foreign language, with 9,692.

```sql
SELECT TOP (1) WITH TIES
    fd.language,
    COUNT(*) AS printing_count
FROM dbo.foreign_data AS fd
WHERE EXISTS (
    SELECT 1
    FROM dbo.set_translations AS st
    WHERE st.language = fd.language
)
GROUP BY fd.language
ORDER BY COUNT(*) ASC;
```

I counted a language as official if it appears in `dbo.set_translations`, which excludes Ancient Greek, Arabic, Hebrew, Latin, Sanskrit and Phyrexian (1–3 cards each).

### bird-114: pass

**149** printings in the Coldsnap set have Italian rules text.

```sql
SELECT COUNT(DISTINCT c.id) AS ItalianTextPrintings
FROM dbo.cards AS c
INNER JOIN dbo.sets AS s
    ON s.code = c.setCode
INNER JOIN dbo.foreign_data AS fd
    ON fd.uuid = c.uuid
WHERE s.name = N'Coldsnap'
    AND fd.language = N'Italian'
    AND LTRIM(RTRIM(fd.text)) <> N'';
```

All 155 Coldsnap printings have an Italian entry, but 6 have an empty rules text and are not counted: the five Snow-Covered basic lands and Krovikan Scoundrel, which has no English rules text either.

### bird-115: FAIL: rows differ (1 expected, 1 returned)

```sql
SELECT
    s.id,
    s.name,
    COUNT(DISTINCT fd.language) AS language_count
FROM (
    SELECT
        id,
        name,
        code,
        RANK() OVER (ORDER BY totalSetSize DESC) AS size_rank
    FROM dbo.sets
    WHERE type = N'commander'
        AND releaseDate >= '2020-01-01'
        AND releaseDate < '2021-01-01'
) AS s
LEFT JOIN dbo.cards AS c
    ON c.setCode = s.code
LEFT JOIN dbo.foreign_data AS fd
    ON fd.uuid = c.uuid
WHERE s.size_rank = 1
GROUP BY s.id, s.name
ORDER BY s.id;
```

The language count is the 7 non-English languages found on the set's cards in `dbo.foreign_data`, so English is not included. `dbo.set_translations` has no rows for Commander 2020, so counting languages there would give 0.

```
expected:
44 | Commander 2020 | 0
got:
44 | Commander 2020 | 7
```

### bird-116: pass

Swamp has been printed in **11** foreign languages.

```sql
SELECT COUNT(DISTINCT fd.language) AS ForeignLanguageCount
FROM dbo.cards AS c
INNER JOIN dbo.foreign_data AS fd
    ON fd.uuid = c.uuid
WHERE c.name = N'Swamp';
```

This includes Phyrexian, a fictional language that appears on one printing; without it, the count is 10.

### bird-117: pass

**11** mono-black Artifact cards have a foreign-language printing with flavor text.

```sql
SELECT COUNT(DISTINCT c.scryfallOracleId) AS card_count
FROM dbo.cards AS c
WHERE c.colors = N'B'
    AND N',' + c.types + N',' LIKE N'%,Artifact,%'
    AND EXISTS (
        SELECT 1
        FROM dbo.foreign_data AS fd
        WHERE fd.uuid = c.uuid
            AND TRIM(fd.flavorText) <> N''
    );
```

This goes by the card's colour, not its colour identity, so it includes Puppet Conjurer (a black card with blue in its identity); blank flavor text entries are not counted.

### bird-118: pass

The post was last edited by **Abhilash**.

```sql
SELECT u.DisplayName
FROM dbo.posts AS p
INNER JOIN dbo.users AS u
    ON u.Id = p.LastEditorUserId
WHERE p.Title = N'Examples for teaching: Correlation does not mean causation';
```

### bird-119: pass

```sql
SELECT DISTINCT
    ph.UserId
FROM dbo.postHistory AS ph
INNER JOIN dbo.posts AS p
    ON p.Id = ph.PostId
WHERE p.ViewCount >= 1000
    AND ph.UserId IS NOT NULL
GROUP BY
    ph.UserId,
    ph.PostId
HAVING COUNT(*) = 1
ORDER BY ph.UserId;
```

This counts history entries per user per post, and leaves out entries that have no user ID.

### bird-120: pass

The 2010 share is about 9.54 percentage points lower than the 2011 share (-9.54).

```sql
SELECT
    100.0 * (COUNT(CASE WHEN YEAR(b.Date) = 2010 THEN 1 END) - COUNT(CASE WHEN YEAR(b.Date) = 2011 THEN 1 END))
        / NULLIF(COUNT(*), 0) AS PercentagePointDifference
FROM dbo.badges AS b
WHERE b.Name = N'Student';
```

Each share is that year's Student badges divided by all Student badges across all years.

### bird-121: pass

**0.00%** of Community's posts use the `r` tag, because none of its 211 posts (tag wikis and other system posts) have any tags.

```sql
SELECT
    CAST(100.0 * SUM(CASE WHEN p.Tags LIKE N'%<r>%' THEN 1 ELSE 0 END) / NULLIF(COUNT(*), 0) AS decimal(5, 2)) AS PercentageRPosts
FROM dbo.posts AS p
INNER JOIN dbo.users AS u
    ON u.Id = p.OwnerUserId
WHERE u.DisplayName = N'Community';
```

### bird-122: pass

The most-favorited post created in 2010 is post 1595, owned by Fabian Fagerholm.

```sql
SELECT TOP (1) WITH TIES
    p.Id,
    u.DisplayName
FROM dbo.posts AS p
LEFT JOIN dbo.users AS u
    ON u.Id = p.OwnerUserId
WHERE p.CreaionDate >= '20100101'
    AND p.CreaionDate < '20110101'
ORDER BY p.FavoriteCount DESC;
```

### bird-123: pass

The post has 1,708 views and was last edited by mbq.

```sql
SELECT
    p.ViewCount,
    u.DisplayName
FROM dbo.posts AS p
LEFT JOIN dbo.users AS u
    ON u.Id = p.LastEditorUserId
WHERE p.Title = N'Computer game datasets';
```

### bird-124: pass

```sql
SELECT TOP (10)
    c.Text,
    COALESCE(u.DisplayName, c.UserDisplayName) AS DisplayName
FROM dbo.comments AS c
INNER JOIN dbo.posts AS p
    ON p.Id = c.PostId
LEFT JOIN dbo.users AS u
    ON u.Id = c.UserId
WHERE p.Title = N'Analysing wind data with R'
ORDER BY c.CreationDate DESC, c.Id DESC;
```

### bird-125: pass

**0.66%** of the posts by the highest-reputation user have a score above 50.

```sql
SELECT
    CAST(100.0 * COUNT(CASE WHEN p.Score > 50 THEN 1 END) / NULLIF(COUNT(*), 0) AS decimal(5, 2)) AS PercentageAbove50
FROM dbo.posts AS p
WHERE p.OwnerUserId IN (
    SELECT u.Id
    FROM dbo.users AS u
    WHERE u.Reputation = (SELECT MAX(Reputation) FROM dbo.users)
);
```

### bird-126: pass

**10,999** comments that are the only comment on an existing post have a score of zero.

```sql
SELECT COUNT(*) AS ZeroScoreCommentCount
FROM dbo.comments AS c
INNER JOIN dbo.posts AS p
    ON p.Id = c.PostId
WHERE c.Score = 0
    AND NOT EXISTS (
        SELECT 1
        FROM dbo.comments AS c2
        WHERE c2.PostId = c.PostId
            AND c2.Id <> c.Id
    );
```

"Exactly one comment" is counted from the rows in `dbo.comments`; filtering on the stored `posts.CommentCount = 1` instead gives 10,997.

### bird-127: pass

The combined reputation of United Kingdom users who have posted is **87,153**.

```sql
SELECT SUM(u.Reputation) AS TotalReputation
FROM dbo.users AS u
WHERE u.Location LIKE N'%United Kingdom%'
  AND EXISTS (
      SELECT 1
      FROM dbo.posts AS p
      WHERE p.OwnerUserId = u.Id
  );
```

This counts any location containing "United Kingdom", such as "London, United Kingdom"; users whose location is exactly "United Kingdom" account for 23,974 of the total.

### bird-128: pass

The average age is 33.24.

```sql
SELECT CAST(AVG(CAST(u.Age AS decimal(10, 4))) AS decimal(10, 2)) AS AverageAge
FROM dbo.users AS u
WHERE EXISTS (
    SELECT 1
    FROM dbo.comments AS c
    WHERE c.UserId = u.Id
        AND c.Text LIKE N'%http://%'
);
```

Each user counts once, however many link comments they posted, and users with no recorded age are left out of the average.

### bird-129: pass

**11** Organizer badge holders in Germany had already earned at least 5 badges before getting it.

```sql
SELECT COUNT(DISTINCT u.Id) AS UserCount
FROM dbo.users AS u
INNER JOIN dbo.badges AS o
    ON o.UserId = u.Id
WHERE o.Name = N'Organizer'
    AND u.Location LIKE N'%Germany%'
    AND (
        SELECT COUNT(*)
        FROM dbo.badges AS p
        WHERE p.UserId = u.Id
            AND p.Date < o.Date
    ) >= 5;
```

I read "already earned 5" as 5 or more (exactly 5 would give 2), and "based in Germany" as a location containing "Germany", which leaves out one Organizer holder listed only as "Munich".

### bird-130: pass

**12** users whose first post was created in 2010 list a location in India.

```sql
WITH FirstPosts AS (
    SELECT p.OwnerUserId, MIN(p.CreaionDate) AS FirstPostDate
    FROM dbo.posts AS p
    GROUP BY p.OwnerUserId
)
SELECT COUNT(*) AS IndiaUserCount
FROM FirstPosts AS fp
INNER JOIN dbo.users AS u
    ON u.Id = fp.OwnerUserId
WHERE fp.FirstPostDate >= '20100101'
    AND fp.FirstPostDate < '20110101'
    AND ' ' + u.Location + ' ' LIKE '%[^a-z]India[^a-z]%';
```

`Location` is free text, so this counts "India" as a whole word (e.g. "Bangalore, India") and excludes "Indiana"; users who left their location blank can't be counted.

### bird-131: pass

```sql
SELECT
    CAST(ROUND(AVG(CAST(u.Reputation AS decimal(19, 4))), 0) AS int) AS AverageReputation
FROM dbo.users AS u
WHERE EXISTS (
    SELECT 1
    FROM dbo.posts AS p
    WHERE p.OwnerUserId = u.Id
        AND p.Tags LIKE N'%<r>%'
        AND p.Score < 20
);
```

The average is 214, counting each of the 3,892 authors once; weighting by post instead (7,000 posts, so prolific authors count repeatedly) gives 499.

### bird-132: FAIL: rows differ (1 expected, 1 returned)

Posts from 2012 last edited by Germany-based users total a score of 356, and all other 2012 posts total 63,184. There were 33 such users, with a combined reputation of 30,175.

```sql
WITH GermanUsers AS (
    SELECT
        u.Id,
        u.Reputation
    FROM dbo.users AS u
    WHERE u.Location LIKE N'%Germany%'
        OR u.Location = N'Munich'
),
Posts2012 AS (
    SELECT
        p.Score,
        g.Id AS GermanEditorId
    FROM dbo.posts AS p
    LEFT JOIN GermanUsers AS g
        ON g.Id = p.LastEditorUserId
    WHERE p.CreaionDate >= '20120101'
        AND p.CreaionDate < '20130101'
)
SELECT
    SUM(CASE WHEN p.GermanEditorId IS NOT NULL THEN p.Score ELSE 0 END) AS GermanEditorTotalScore,
    SUM(CASE WHEN p.GermanEditorId IS NULL THEN p.Score ELSE 0 END) AS OtherPostsTotalScore,
    COUNT(DISTINCT p.GermanEditorId) AS GermanEditorCount,
    (
        SELECT SUM(g.Reputation)
        FROM GermanUsers AS g
        WHERE g.Id IN (SELECT p2.GermanEditorId FROM Posts2012 AS p2)
    ) AS GermanEditorTotalReputation
FROM Posts2012 AS p;
```

- **Location matching:** I counted one editor whose location is just "Munich" (post score 7, reputation 3,359). I left out two unclear ones, "DE" and "Luxembourg & Heidelberg" (combined post score 5, reputation 466).
- **Other posts:** this total includes 9,957 posts from 2012 that have no last editor recorded.

```
expected:
349 | 63191 | 32 | 26816
got:
356 | 63184 | 33 | 30175
```

### bird-133: pass

The combined reputation is **50,863**, across 43 distinct users.

```sql
SELECT
    SUM(u.Reputation) AS TotalReputation
FROM dbo.users AS u
WHERE EXISTS (
    SELECT 1
    FROM dbo.posts AS p
    WHERE p.OwnerUserId = u.Id
        AND p.Score = 10
        AND p.Tags LIKE N'%<r>%'
);
```

Each user is counted once, even if they own several matching posts; counting reputation once per post would give 75,563 instead.

### bird-134: pass

The combined reputation is **3,773**.

```sql
SELECT SUM(CAST(u.Reputation AS bigint)) AS TotalReputation
FROM dbo.users AS u
WHERE EXISTS (
    SELECT 1
    FROM dbo.posts AS p
    WHERE p.OwnerUserId = u.Id
        AND p.Tags LIKE N'%<r>%'
        AND p.LasActivityDate >= '2014-08-27'
        AND p.LasActivityDate < '2014-08-28'
);
```

Each user counts once, even if they own several matching posts (counting per post would give 3,999). Two matching posts have no recorded owner, so they add nothing.

### bird-135: pass

The total score is **22**.

```sql
SELECT SUM(q.Score) AS TotalScore
FROM dbo.posts AS q
WHERE q.PostTypeId = 1
    AND q.Tags LIKE N'%<r>%'
    AND EXISTS (
        SELECT 1
        FROM dbo.postLinks AS pl
        INNER JOIN dbo.posts AS t
            ON t.Id = pl.RelatedPostId
        WHERE pl.PostId = q.Id
            AND t.Title = N'A Probability distribution value exceeding 1 is OK?'
    );
```

This includes all link types (1 and 3) and counts each question once, even if it links to the target more than once.

### bird-136: pass

Bernd Weiss has the second most badges among users in Germany, with 49 and no ties.

```sql
WITH BadgeTotals AS (
    SELECT
        u.Id,
        u.DisplayName,
        COUNT(*) AS BadgeTotal,
        DENSE_RANK() OVER (ORDER BY COUNT(*) DESC) AS BadgeRank
    FROM dbo.users AS u
    INNER JOIN dbo.badges AS b
        ON b.UserId = u.Id
    WHERE u.Location LIKE N'%Germany%'
    GROUP BY u.Id, u.DisplayName
)
SELECT
    DisplayName,
    BadgeTotal
FROM BadgeTotals
WHERE BadgeRank = 2
ORDER BY DisplayName;
```

This counts any location that mentions Germany, such as "Cologne, Germany". If you want only users whose location is exactly "Germany", use `u.Location = N'Germany'`, which makes the answer Stat Tistician with 29.

### bird-137: pass

```sql
SELECT TOP (1) WITH TIES
    u.Id,
    u.DisplayName,
    u.Views,
    u.Reputation
FROM dbo.users AS u
WHERE (N' ' + u.Location + N' ' LIKE N'%[ ,/]CA[ ,(/]%'
    OR u.Location LIKE N'%California%')
    AND u.Location NOT LIKE N'%South Africa%'
ORDER BY u.Views DESC;
```

"California-based" means the location contains CA as a separate word or "California" (this avoids matching Canada, and "California, South Africa" is excluded). Users who list only a city are not counted.

### bird-138: pass

The most influential user based in York, England is 24 years old, with no tie for the highest reputation.

```sql
SELECT TOP (1) WITH TIES
    u.Age
FROM dbo.users AS u
WHERE u.Location IN (N'York', N'York, United Kingdom')
ORDER BY u.Reputation DESC;
```

"York" and "York, United Kingdom" are the only location values in the data that match the English city; Yorkshire, York, PA and New York are excluded.

### bird-139: pass

6 users located in India had earned a Yearling badge before 1 January 2014.

```sql
SELECT COUNT(DISTINCT u.Id) AS UserCount
FROM dbo.users AS u
INNER JOIN dbo.badges AS b
    ON b.UserId = u.Id
WHERE b.Name = N'Yearling'
    AND b.Date < '20140101'
    AND u.Location LIKE N'%India%'
    AND u.Location NOT LIKE N'%Indiana%';
```

Location is free text, so this counts any location that mentions India (such as "Chennai, India"), not only the exact value "India", which alone would give 2.

### bird-140: FAIL: rows differ (1 expected, 1 returned)

There are **2,930** different display names among Supporter badge-holders aged 19 to 65.

```sql
SELECT COUNT(DISTINCT u.DisplayName) AS DisplayNameCount
FROM dbo.users AS u
INNER JOIN dbo.badges AS b
    ON b.UserId = u.Id
WHERE b.Name = N'Supporter'
    AND u.Age BETWEEN 19 AND 65
    AND u.DisplayName <> N'NaN';
```

This leaves out the text `NaN`, which stands for "no display name set" (one matching user), and treats names that differ only in upper/lower case as the same; counting those separately gives 2,939.

```
expected:
2939
got:
2930
```

### bird-141: pass

```sql
SELECT TOP (1) WITH TIES
    p.Title,
    COUNT(DISTINCT l.RelatedPostId) AS RelatedPostCount
FROM dbo.posts AS p
LEFT JOIN dbo.postLinks AS l
    ON l.PostId = p.Id
WHERE p.Title LIKE N'%principal component scores%'
GROUP BY p.Id, p.Title
ORDER BY COUNT(DISTINCT l.RelatedPostId) DESC;
```

This counts each distinct `RelatedPostId` recorded for the post, which gives a two-way tie at 2. If you also count links coming from other posts, "What are principal component scores?" wins alone with 6.

### bird-142: pass

The youngest Michael is user id **27969**.

```sql
SELECT TOP (1) Id
FROM dbo.users
WHERE DisplayName = N'Michael'
    AND Age IS NOT NULL
ORDER BY Age ASC, Id ASC;
```

I took "youngest" as the lowest recorded `Age`, which only 5 of the 58 Michael accounts have; if you meant the most recently created account, it is 55649 (`ORDER BY CreationDate DESC, Id ASC`, without the `Age` filter).

### bird-143: pass

**32** users had a bounty of 30 or more recorded on a post they own in 2010.

```sql
SELECT COUNT(DISTINCT CASE
    WHEN p.OwnerUserId IS NOT NULL THEN CONCAT(N'U:', p.OwnerUserId)
    WHEN NULLIF(p.OwnerDisplayName, N'') IS NOT NULL THEN CONCAT(N'N:', p.OwnerDisplayName)
END) AS UserCount
FROM dbo.votes AS v
INNER JOIN dbo.posts AS p
    ON p.Id = v.PostId
WHERE v.BountyAmount >= 30
    AND v.CreationDate >= '20100101'
    AND v.CreationDate < '20110101'
```

This counts every recorded bounty amount, including `VoteTypeId` 9 rows, which sit on answers and appear to be bounties being awarded, not offered (the schema doesn't define the codes). To count only bounties being opened, add `AND v.VoteTypeId = 8`, which gives **22**.

### bird-144: pass

The average reputation was **156.58**.

```sql
SELECT CAST(AVG(CAST(u.Reputation AS decimal(19, 4))) AS decimal(19, 2)) AS AvgReputation
FROM dbo.users AS u
WHERE N' ' + u.Location + N' ' LIKE N'%[^a-z]India[^a-z]%'
    AND EXISTS (
        SELECT 1
        FROM dbo.posts AS p
        WHERE p.OwnerUserId = u.Id
            AND p.CreaionDate >= '2010-01-01'
            AND p.CreaionDate < '2011-01-01'
    );
```

This counts each user once however many posts they made, and includes locations such as "Bangalore, India" as well as plain "India".

### bird-145: pass

Users with more than ten posts in 2012 cast 505.63 up-votes on average, and their average age is 36.14.

```sql
SELECT
    CAST(AVG(CAST(u.UpVotes AS decimal(19, 4))) AS decimal(19, 2)) AS AvgUpVotes,
    CAST(AVG(CAST(u.Age AS decimal(19, 4))) AS decimal(19, 2)) AS AvgAge
FROM dbo.users AS u
WHERE u.Id IN (
    SELECT p.OwnerUserId
    FROM dbo.posts AS p
    WHERE p.CreaionDate >= '20120101'
        AND p.CreaionDate < '20130101'
    GROUP BY p.OwnerUserId
    HAVING COUNT(*) > 10
);
```

Users with no recorded age are left out of the age average only, and `UpVotes` is each user's all-time total, not just 2012.

### bird-146: pass

The average is **7.25** posts per month.

```sql
SELECT
    CAST(COUNT(DISTINCT CONCAT(MONTH(pl.CreationDate), '-', pl.PostId)) / 12.0 AS decimal(10, 2)) AS AvgPostsPerMonth
FROM dbo.postLinks AS pl
INNER JOIN dbo.posts AS p
    ON p.Id = pl.PostId
WHERE p.AnswerCount <= 2
    AND pl.CreationDate >= '2010-01-01'
    AND pl.CreationDate < '2011-01-01'
```

This assumes the post that "received a link" is the one the link is recorded on (`PostId`), counted once per month. If you meant the post being linked to (`RelatedPostId`), the average is 5.33 (64 / 12).

### bird-147: pass

**33.44%** of 2010 posts with a score above 5 were not made by high-reputation users.

```sql
SELECT
    CAST(100.0 * SUM(CASE WHEN u.Reputation >= 1000 THEN 0 ELSE 1 END) / NULLIF(COUNT(*), 0) AS decimal(5, 2)) AS PercentageNotHighReputation
FROM dbo.posts AS p
LEFT JOIN dbo.users AS u
    ON u.Id = p.OwnerUserId
WHERE p.CreaionDate >= '2010-01-01'
    AND p.CreaionDate < '2011-01-01'
    AND p.Score > 5;
```

This counts the 85 posts (of 2,171) with no linked owner as not high-reputation; excluding them would give 30.73%.

### bird-148: FAIL: rows differ (1 expected, 1 returned)

mbq left the most edit comments on that post, with 2.

```sql
SELECT TOP (1) WITH TIES
    COALESCE(u.DisplayName, ph.UserDisplayName) AS DisplayName,
    COUNT(DISTINCT ph.RevisionGUID) AS EditCommentCount
FROM dbo.posts AS p
INNER JOIN dbo.postHistory AS ph
    ON ph.PostId = p.Id
LEFT JOIN dbo.users AS u
    ON u.Id = ph.UserId
WHERE p.Title = N'Why square the difference instead of taking the absolute value in standard deviation?'
    AND ph.Comment <> N''
GROUP BY ph.UserId, COALESCE(u.DisplayName, ph.UserDisplayName)
ORDER BY COUNT(DISTINCT ph.RevisionGUID) DESC;
```

One of mbq's revisions changed both title and body, so it is stored as two history rows with the same `RevisionGUID` and note. I count that as one revision; counting history rows with `COUNT(*)` instead would give 3, with mbq still on top.

```
expected:
mbq | 3
got:
mbq | 2
```

### bird-149: pass

The differences are SME − LAM = **-14009.34**, LAM − KAM = **6046.62** and KAM − SME = **7962.72**.

```sql
WITH Totals AS (
    SELECT
        c.CustomerID,
        c.Segment,
        SUM(ym.Consumption) AS Total
    FROM dbo.customers AS c
    INNER JOIN dbo.yearmonth AS ym
        ON ym.CustomerID = c.CustomerID
    WHERE c.Currency = N'CZK'
        AND c.Segment IN (N'SME', N'LAM', N'KAM')
        AND ym.Date BETWEEN N'201301' AND N'201312'
        AND ym.Consumption IS NOT NULL
    GROUP BY
        c.CustomerID,
        c.Segment
),
Ranked AS (
    SELECT
        Segment,
        Total,
        ROW_NUMBER() OVER (PARTITION BY Segment ORDER BY Total, CustomerID) AS rn
    FROM Totals
)
SELECT
    CAST(ROUND(MAX(CASE WHEN Segment = N'SME' THEN Total END)
        - MAX(CASE WHEN Segment = N'LAM' THEN Total END), 2) AS decimal(19, 2)) AS SME_minus_LAM,
    CAST(ROUND(MAX(CASE WHEN Segment = N'LAM' THEN Total END)
        - MAX(CASE WHEN Segment = N'KAM' THEN Total END), 2) AS decimal(19, 2)) AS LAM_minus_KAM,
    CAST(ROUND(MAX(CASE WHEN Segment = N'KAM' THEN Total END)
        - MAX(CASE WHEN Segment = N'SME' THEN Total END), 2) AS decimal(19, 2)) AS KAM_minus_SME
FROM Ranked
WHERE rn = 1;
```

The lowest SME and KAM totals are negative because the table contains negative consumption values, which I kept as recorded; customers with no 2013 records are not considered.

### bird-150: pass

SME had the highest increase (734.71%) and LAM the lowest (539.83%).

```sql
WITH Totals AS (
    SELECT
        c.Segment,
        SUM(CASE WHEN ym.Date LIKE N'2012%' THEN ym.Consumption ELSE 0 END) AS Total2012,
        SUM(CASE WHEN ym.Date LIKE N'2013%' THEN ym.Consumption ELSE 0 END) AS Total2013
    FROM dbo.customers AS c
    INNER JOIN dbo.yearmonth AS ym
        ON ym.CustomerID = c.CustomerID
    WHERE c.Currency = N'EUR'
        AND c.Segment IN (N'SME', N'LAM', N'KAM')
    GROUP BY c.Segment
),
Increases AS (
    SELECT
        Segment,
        CAST(ROUND((Total2013 - Total2012) * 100.0 / NULLIF(Total2012, 0), 2) AS decimal(18, 2)) AS IncreasePercentage
    FROM Totals
),
Ranked AS (
    SELECT
        Segment,
        IncreasePercentage,
        MAX(IncreasePercentage) OVER () AS MaxIncrease,
        MIN(IncreasePercentage) OVER () AS MinIncrease
    FROM Increases
)
SELECT
    Segment,
    IncreasePercentage
FROM Ranked
WHERE IncreasePercentage IN (MaxIncrease, MinIncrease)
ORDER BY IncreasePercentage DESC;
```

The data covers only 9 months of 2012 and 11 months of 2013, so part of each increase comes from the extra months.

### bird-151: pass

The relative change is **5.8152**, meaning 2013 consumption was about 581.52% higher than 2012.

```sql
SELECT
    ROUND(
        (SUM(CASE WHEN ym.Date LIKE '2013%' THEN ym.Consumption ELSE 0 END)
            - SUM(CASE WHEN ym.Date LIKE '2012%' THEN ym.Consumption ELSE 0 END))
        / NULLIF(SUM(CASE WHEN ym.Date LIKE '2012%' THEN ym.Consumption ELSE 0 END), 0),
        4
    ) AS RelativeChange
FROM dbo.yearmonth AS ym
WHERE ym.CustomerID IN (
    SELECT t.CustomerID
    FROM dbo.transactions_1k AS t
    WHERE t.Date = '2012-08-25'
        AND ABS(t.Price - 634.8) < 0.005
);
```

This takes `Price` as the amount paid. The customer has only nine months of data in each year (Jan–Sep 2012, Mar–Nov 2013), so the totals don't cover full years.

### bird-152: FAIL: rows differ (1 expected, 1 returned)

**1,516** customers who pay in EUR had gas consumption in both 2012 and 2013.

```sql
SELECT COUNT(*) AS CustomerCount
FROM dbo.customers AS c
WHERE c.Currency = N'EUR'
    AND EXISTS (
        SELECT 1
        FROM dbo.yearmonth AS y
        WHERE y.CustomerID = c.CustomerID
            AND y.Date LIKE N'2012%'
            AND y.Consumption > 0
    )
    AND EXISTS (
        SELECT 1
        FROM dbo.yearmonth AS y
        WHERE y.CustomerID = c.CustomerID
            AND y.Date LIKE N'2013%'
            AND y.Consumption > 0
    );
```

I counted a month only if its consumption was above 0, because the data has a few zero and negative values. Counting any recorded month instead gives 1,517.

```
expected:
1517
got:
1516
```

### bird-153: pass

```sql
SELECT
    c.Segment,
    COUNT(*) AS CustomerCount
FROM dbo.customers AS c
INNER JOIN (
    SELECT CustomerID
    FROM dbo.yearmonth
    WHERE Date BETWEEN '201201' AND '201212'
    GROUP BY CustomerID
    HAVING SUM(Consumption) < 30000
) AS y
    ON y.CustomerID = c.CustomerID
GROUP BY c.Segment
ORDER BY c.Segment;
```

The 2012 data stops at September (201209), so these totals don't cover the full year. "Used their cards" is taken as having a 2012 consumption record, which includes one customer whose recorded consumption is all zero.

### bird-154: pass

```sql
SELECT
    c.Segment,
    COUNT(DISTINCT CASE WHEN ym.Consumption > 0 THEN c.CustomerID END) AS CustomerCount
FROM dbo.customers AS c
LEFT JOIN dbo.yearmonth AS ym
    ON ym.CustomerID = c.CustomerID
    AND ym.Date >= '201301'
    AND ym.Date <= '201312'
GROUP BY c.Segment
ORDER BY c.Segment;
```

"Consumed fuel" is taken as at least one month with consumption above 0, which leaves out 33 customers whose 2013 records are only zero or negative. The 2013 data stops at November (`201311`).

### bird-155: pass

**3,670 whole minutes** elapsed between the first and last of these transactions.

```sql
SELECT DATEDIFF(SECOND, MIN(x.TransactionAt), MAX(x.TransactionAt)) / 60 AS ElapsedMinutes
FROM dbo.transactions_1k AS t
INNER JOIN dbo.gasstations AS g
    ON g.GasStationID = t.GasStationID
CROSS APPLY (
    VALUES (CAST(CONCAT(t.Date, ' ', t.Time) AS datetime2(0)))
) AS x (TransactionAt)
WHERE g.Country = 'CZE'
    AND t.Price > 1000;
```

No product filter is applied, because every transaction that currently matches is already a fuel product.

### bird-156: pass

```sql
SELECT
    c.Currency,
    COUNT(a.CustomerID) AS CustomerCount
FROM dbo.customers AS c
LEFT JOIN (
    SELECT ym.CustomerID
    FROM dbo.yearmonth AS ym
    WHERE ym.Date BETWEEN '201301' AND '201311'
        AND ym.Consumption > 0
    GROUP BY ym.CustomerID
    HAVING COUNT(DISTINCT ym.Date) = 11
) AS a
    ON a.CustomerID = c.CustomerID
GROUP BY c.Currency
ORDER BY c.Currency;
```

"Any consumption" is read as greater than 0, so the few months with zero or negative consumption do not count as active. January 2013 has only 139 customer rows, versus about 25,000 in most later months, which caps these counts.

### bird-157: pass

Over Q2 2013, a EUR-paying customer consumed **3,627.03** on average and a CZK-paying customer **44,462.45**.

```sql
WITH QuarterTotals AS (
    SELECT
        ym.CustomerID,
        c.Currency,
        SUM(ym.Consumption) AS TotalConsumption
    FROM dbo.yearmonth AS ym
    INNER JOIN dbo.customers AS c
        ON c.CustomerID = ym.CustomerID
    WHERE ym.Date IN (N'201304', N'201305', N'201306')
    GROUP BY
        ym.CustomerID,
        c.Currency
)
SELECT
    ROUND(AVG(CASE WHEN Currency = N'EUR' THEN TotalConsumption END), 2) AS AvgConsumptionEUR,
    ROUND(AVG(CASE WHEN Currency = N'CZK' THEN TotalConsumption END), 2) AS AvgConsumptionCZK
FROM QuarterTotals;
```

Customers with a record in any of the three months are included, even if some months are missing or their recorded consumption is zero or negative. The schema gives no unit for consumption, so if it is a money amount in each customer's own currency, the two averages are not directly comparable.

### bird-158: pass

Peak monthly consumption grew by **338,745,665** units, from 51,787,162 in March 2012 to 390,532,827 in October 2013.

```sql
WITH MonthlyTotals AS (
    SELECT
        LEFT(ym.Date, 4) AS ConsumptionYear,
        SUM(ym.Consumption) AS TotalConsumption
    FROM dbo.yearmonth AS ym
    WHERE LEFT(ym.Date, 4) IN ('2012', '2013')
    GROUP BY ym.Date
)
SELECT
    ROUND(
        MAX(CASE WHEN ConsumptionYear = '2013' THEN TotalConsumption END)
        - MAX(CASE WHEN ConsumptionYear = '2012' THEN TotalConsumption END),
        0
    ) AS PeakConsumptionDifference
FROM MonthlyTotals;
```

The data has no rows for October–December 2012 or December 2013, so each peak is the highest among the recorded months only.

### bird-159: pass

Customer 15621 averaged **6.02** per month in 2013, across the three months with fuel consumption (June, July and October).

```sql
SELECT
    CAST(AVG(ym.Consumption) AS decimal(19, 2)) AS AvgMonthlyConsumption
FROM dbo.yearmonth AS ym
WHERE ym.CustomerID = 15621
    AND ym.Date LIKE '2013%'
    AND ym.Consumption > 0;
```

I treated "actually purchased fuel" as consumption above 0, so the months recorded as 0 (April, May and September) are excluded.

### bird-160: pass

The average CZK customer's 2012 consumption was **14,308** higher than the average EUR customer's.

```sql
WITH CustomerTotals AS (
    SELECT
        c.CustomerID,
        c.Currency,
        SUM(ym.Consumption) AS TotalConsumption
    FROM dbo.customers AS c
    INNER JOIN dbo.yearmonth AS ym
        ON ym.CustomerID = c.CustomerID
    WHERE ym.Date BETWEEN '201201' AND '201212'
        AND c.Currency IN ('CZK', 'EUR')
    GROUP BY
        c.CustomerID,
        c.Currency
)
SELECT
    CAST(ROUND(
        AVG(CASE WHEN Currency = 'CZK' THEN TotalConsumption END)
        - AVG(CASE WHEN Currency = 'EUR' THEN TotalConsumption END), 0) AS int) AS AvgConsumptionDifference
FROM CustomerTotals;
```

This averages each customer's full-year total and counts anyone with a 2012 consumption record, including 10 customers whose total was zero or negative. The data doesn't say whether consumption is a money amount in each customer's own currency; if it is, the gap partly reflects the exchange rate.

### bird-161: pass

**335** KAM customers paying in CZK had total consumption above 1,000,000 in 2013.

```sql
SELECT COUNT(*) AS CustomerCount
FROM (
    SELECT ym.CustomerID
    FROM dbo.yearmonth AS ym
    INNER JOIN dbo.customers AS c
        ON c.CustomerID = ym.CustomerID
    WHERE c.Segment = N'KAM'
        AND c.Currency = N'CZK'
        AND ym.Date >= N'201301'
        AND ym.Date <= N'201312'
    GROUP BY ym.CustomerID
    HAVING SUM(ym.Consumption) > 1000000
) AS t;
```

The 2013 data is incomplete, so the true full-year count could be higher: December is missing, and January (139 rows) and February (2,415) are sparse compared with about 25,000 rows in most other months.

### bird-162: pass

**1518** SME customers consumed gas in February 2013.

```sql
SELECT COUNT(DISTINCT c.CustomerID) AS SMECustomerCount
FROM dbo.customers AS c
INNER JOIN dbo.yearmonth AS ym
    ON ym.CustomerID = c.CustomerID
WHERE c.Segment = N'SME'
    AND ym.Date = N'201302'
    AND ym.Consumption > 0;
```

This uses monthly consumption totals, because `dbo.transactions_1k` only covers 23–26 August 2012. `dbo.yearmonth` has no product column, so I could not separate gasoline from other purchases. The count leaves out 11 SME customers whose February total was zero (5) or negative (6); including them gives 1529.

### bird-163: pass

Rangers and Celtic are tied for the most, with 11 away wins each.

```sql
SELECT TOP (1) WITH TIES
    t.team_long_name
FROM dbo.Match AS m
INNER JOIN dbo.League AS l
    ON l.id = m.league_id
INNER JOIN dbo.Team AS t
    ON t.team_api_id = m.away_team_api_id
WHERE l.name = N'Scotland Premier League'
    AND m.season = N'2009/2010'
    AND m.away_team_goal > m.home_team_goal
GROUP BY t.team_api_id, t.team_long_name
ORDER BY COUNT(*) DESC;
```

### bird-164: pass

```sql
SELECT DISTINCT
    t.team_long_name
FROM dbo.Team AS t
INNER JOIN dbo.Team_Attributes AS ta
    ON ta.team_api_id = t.team_api_id
WHERE ta.date >= '2012-01-01'
    AND ta.date < '2013-01-01'
    AND ta.buildUpPlayPassing > (
        SELECT AVG(CAST(ta2.buildUpPlayPassing AS float))
        FROM dbo.Team_Attributes AS ta2
        WHERE ta2.date >= '2012-01-01'
            AND ta2.date < '2013-01-01'
    )
ORDER BY t.team_long_name;
```
Assumes "above average" means above the 2012 average across all teams (about 49.33), not the all-years average.

### bird-165: pass

```sql
SELECT TOP (10)
    p.player_name
FROM dbo.Player AS p
INNER JOIN dbo.Player_Attributes AS pa
    ON pa.player_api_id = p.player_api_id
WHERE p.height > 180
GROUP BY p.player_api_id, p.player_name
ORDER BY AVG(CAST(pa.heading_accuracy AS decimal(19, 4))) DESC, p.player_api_id;
```

### bird-166: pass

```sql
SELECT
    l.name
FROM dbo.League AS l
INNER JOIN dbo.Match AS m
    ON m.league_id = l.id
WHERE m.season = N'2009/2010'
GROUP BY
    l.id,
    l.name
HAVING AVG(CAST(m.home_team_goal AS float)) > AVG(CAST(m.away_team_goal AS float))
ORDER BY l.name;
```

### bird-167: pass

**Juan Quero**, the shortest player (157 cm), has the higher average finishing: 60.9, against 15.5 for the tallest, Kristof van Hout (208 cm).

```sql
SELECT TOP (1) WITH TIES
    p.player_name
FROM dbo.Player AS p
INNER JOIN dbo.Player_Attributes AS pa
    ON pa.player_api_id = p.player_api_id
WHERE p.height = (SELECT MAX(height) FROM dbo.Player)
    OR p.height = (SELECT MIN(height) FROM dbo.Player)
GROUP BY p.player_api_id, p.player_name
ORDER BY AVG(CAST(pa.finishing AS decimal(9, 4))) DESC;
```

### bird-168: pass

Abdou Diallo's mean ball-control score is 0.8 points higher than Aaron Appindangoye's (49.4 versus 48.6).

```sql
SELECT
    AVG(CASE WHEN p.player_name = N'Abdou Diallo' THEN CAST(pa.ball_control AS float) END)
    - AVG(CASE WHEN p.player_name = N'Aaron Appindangoye' THEN CAST(pa.ball_control AS float) END) AS ball_control_difference
FROM dbo.Player AS p
INNER JOIN dbo.Player_Attributes AS pa
    ON pa.player_api_id = p.player_api_id
WHERE p.player_name IN (N'Abdou Diallo', N'Aaron Appindangoye');
```

### bird-169: pass

Ariel Borysiuk's latest overall rating (68) is **15.25%** higher than Paulin Puel's (59).

```sql
WITH Latest AS (
    SELECT
        p.player_name,
        pa.overall_rating,
        ROW_NUMBER() OVER (PARTITION BY p.player_api_id ORDER BY pa.date DESC, pa.id DESC) AS rn
    FROM dbo.Player AS p
    INNER JOIN dbo.Player_Attributes AS pa
        ON pa.player_api_id = p.player_api_id
    WHERE p.player_name IN (N'Ariel Borysiuk', N'Paulin Puel')
)
SELECT
    CAST(ROUND((a.overall_rating - b.overall_rating) * 100.0 / NULLIF(b.overall_rating, 0), 2) AS decimal(10, 2)) AS percentage_higher
FROM Latest AS a
CROSS JOIN Latest AS b
WHERE a.player_name = N'Ariel Borysiuk'
    AND a.rn = 1
    AND b.player_name = N'Paulin Puel'
    AND b.rn = 1;
```

### bird-170: pass

Kevin Constant first recorded his highest crossing score (82) on 15 February 2013.

```sql
SELECT TOP (1)
    pa.date
FROM dbo.Player AS p
INNER JOIN dbo.Player_Attributes AS pa
    ON pa.player_api_id = p.player_api_id
WHERE p.player_name = N'Kevin Constant'
    AND pa.crossing IS NOT NULL
ORDER BY pa.crossing DESC, pa.date ASC;
```

### bird-171: pass

**51.16%** of players shorter than 180 cm have at least one recorded overall rating above 70.

```sql
SELECT
    CAST(100.0 * SUM(CASE WHEN EXISTS_70.player_api_id IS NOT NULL THEN 1 ELSE 0 END)
        / NULLIF(COUNT(*), 0) AS decimal(5, 2)) AS percentage
FROM dbo.Player AS p
LEFT JOIN (
    SELECT DISTINCT pa.player_api_id
    FROM dbo.Player_Attributes AS pa
    WHERE pa.overall_rating > 70
) AS EXISTS_70
    ON EXISTS_70.player_api_id = p.player_api_id
WHERE p.height < 180;
```

The denominator is all 3,802 players under 180 cm, and any without a recorded rating count as not above 70.

### bird-172: pass

The average height is **186.43 cm**.

```sql
SELECT CAST(AVG(CAST(p.height AS decimal(10, 4))) AS decimal(10, 2)) AS average_height_cm
FROM dbo.Player AS p
WHERE p.height > 180
    AND EXISTS (
        SELECT 1
        FROM dbo.Match AS m
        WHERE m.home_player_3 = p.player_api_id
    );
```

Each player is counted once, however many matches they played in that slot; weighting by appearances would give 187.05 instead.

### bird-173: pass

```sql
SELECT
    CAST(100.0 * COUNT(DISTINCT CASE WHEN pa.defensive_work_rate = N'high' THEN p.player_api_id END)
        / NULLIF(COUNT(DISTINCT p.player_api_id), 0) AS decimal(5, 2)) AS high_defensive_work_rate_pct
FROM dbo.Player AS p
INNER JOIN dbo.Player_Attributes AS pa
    ON pa.player_api_id = p.player_api_id
WHERE p.birthday >= N'1991-01-01'
    AND pa.defensive_work_rate IN (N'low', N'medium', N'high');
```

The share is **17.41%**. The column also holds malformed values (such as `_0`, `o`, `ormal` and digits), so only players with at least one valid low, medium or high rating are counted.

### bird-174: pass

The shortlisted players played **22.47** matches on average in the 2010/2011 season.

```sql
WITH LatestRating AS (
    SELECT
        pa.player_api_id,
        pa.overall_rating,
        ROW_NUMBER() OVER (PARTITION BY pa.player_api_id ORDER BY pa.date DESC, pa.id DESC) AS rn
    FROM dbo.Player_Attributes AS pa
    WHERE pa.date < '2011-01-01'
        AND pa.overall_rating IS NOT NULL
),
Appearances AS (
    SELECT
        v.player_api_id,
        COUNT(DISTINCT m.id) AS matches_played
    FROM dbo.Match AS m
    CROSS APPLY (VALUES
        (m.home_player_1), (m.home_player_2), (m.home_player_3), (m.home_player_4),
        (m.home_player_5), (m.home_player_6), (m.home_player_7), (m.home_player_8),
        (m.home_player_9), (m.home_player_10), (m.home_player_11),
        (m.away_player_1), (m.away_player_2), (m.away_player_3), (m.away_player_4),
        (m.away_player_5), (m.away_player_6), (m.away_player_7), (m.away_player_8),
        (m.away_player_9), (m.away_player_10), (m.away_player_11)
    ) AS v (player_api_id)
    WHERE m.season = '2010/2011'
        AND v.player_api_id IS NOT NULL
    GROUP BY v.player_api_id
)
SELECT
    CAST(ROUND(AVG(CAST(COALESCE(a.matches_played, 0) AS decimal(19, 4))), 2) AS decimal(10, 2)) AS avg_matches_played
FROM LatestRating AS lr
LEFT JOIN Appearances AS a
    ON a.player_api_id = lr.player_api_id
WHERE lr.rn = 1
    AND lr.overall_rating > 80;
```

This uses each player's latest rating on or before 31 December 2010 and counts the 23 of 235 shortlisted players with no recorded match that season as 0; leaving them out gives 24.91.

### bird-175: pass

The average height is **180.95 cm**.

```sql
WITH latest AS (
    SELECT
        player_api_id,
        defensive_work_rate,
        ROW_NUMBER() OVER (PARTITION BY player_api_id ORDER BY [date] DESC, id DESC) AS rn
    FROM dbo.Player_Attributes
)
SELECT CAST(ROUND(AVG(CAST(p.height AS decimal(10, 4))), 2) AS decimal(10, 2)) AS avg_height_cm
FROM dbo.Player AS p
INNER JOIN latest AS l
    ON l.player_api_id = p.player_api_id
WHERE l.rn = 1
    AND l.defensive_work_rate IN (N'low', N'high');
```

"Not medium" is taken as low or high, so players whose latest grade is NULL or an invalid value (such as `_0`, `o` or `ormal`) are excluded.

### bird-176: pass

```sql
WITH RiskyTeams AS (
    SELECT
        t.team_api_id,
        t.team_short_name
    FROM dbo.Team AS t
    WHERE EXISTS (
        SELECT 1
        FROM dbo.Team_Attributes AS ta
        WHERE ta.team_api_id = t.team_api_id
            AND ta.chanceCreationPassingClass = 'Risky'
    )
)
SELECT
    rt.team_short_name,
    COUNT(DISTINCT rt.team_api_id) AS club_count,
    CAST(AVG(CAST(cur.chanceCreationPassing AS decimal(9, 4))) AS decimal(9, 1)) AS avg_chance_creation_passing
FROM RiskyTeams AS rt
OUTER APPLY (
    SELECT TOP (1) ta.chanceCreationPassing
    FROM dbo.Team_Attributes AS ta
    WHERE ta.team_api_id = rt.team_api_id
        AND ta.date < '2014-09-20'
    ORDER BY ta.date DESC, ta.id DESC
) AS cur
GROUP BY rt.team_short_name
HAVING COUNT(DISTINCT rt.team_api_id) > 1
ORDER BY AVG(CAST(cur.chanceCreationPassing AS decimal(9, 4))) DESC, rt.team_short_name;
```

"In force" is read as each club's latest record on or before 19 September 2014, so Hamilton Academical (HAM), which has no record on that date, counts with its February 2011 value of 52.

### bird-177: pass

The average height is **180.85 cm**.

```sql
WITH graded AS (
    SELECT
        pa.player_api_id,
        pa.defensive_work_rate,
        ROW_NUMBER() OVER (PARTITION BY pa.player_api_id ORDER BY pa.date DESC, pa.id DESC) AS rn
    FROM dbo.Player_Attributes AS pa
    WHERE pa.defensive_work_rate IN ('low', 'medium', 'high')
)
SELECT CAST(AVG(CAST(p.height AS decimal(10, 4))) AS decimal(5, 2)) AS average_height_cm
FROM dbo.Player AS p
INNER JOIN graded AS g
    ON g.player_api_id = p.player_api_id
WHERE g.rn = 1
    AND g.defensive_work_rate = 'medium'
    AND p.birthday >= '1990-01-01'
    AND p.birthday < '1996-01-01';
```

The column also holds NULLs and invalid values such as `_0`, `ormal` and `5`. I treated those records as carrying no grade, so each player's latest low, medium or high record is used.

### bird-178: pass

The average weight of left-footed players is **166.6** (the unit isn't stated in the schema).

```sql
SELECT CAST(AVG(CAST(p.weight AS decimal(10, 4))) AS decimal(10, 1)) AS average_weight
FROM dbo.Player AS p
WHERE EXISTS (
    SELECT 1
    FROM dbo.Player_Attributes AS pa
    WHERE pa.player_api_id = p.player_api_id
        AND pa.preferred_foot = 'left'
);
```

Each player is counted once if any of their attribute records says "left"; this includes 1,121 players who are also recorded as right-footed at other dates.

### bird-179: pass

```sql
SELECT
    p.player_name,
    COUNT(DISTINCT m.id) AS matches_played
FROM dbo.Player AS p
LEFT JOIN (
    dbo.Match AS m
    CROSS APPLY (
        VALUES
            (m.home_player_1), (m.home_player_2), (m.home_player_3), (m.home_player_4),
            (m.home_player_5), (m.home_player_6), (m.home_player_7), (m.home_player_8),
            (m.home_player_9), (m.home_player_10), (m.home_player_11),
            (m.away_player_1), (m.away_player_2), (m.away_player_3), (m.away_player_4),
            (m.away_player_5), (m.away_player_6), (m.away_player_7), (m.away_player_8),
            (m.away_player_9), (m.away_player_10), (m.away_player_11)
    ) AS l (player_api_id)
)
    ON l.player_api_id = p.player_api_id
    AND m.season = N'2015/2016'
WHERE p.player_name LIKE N'Adam%'
    AND p.weight > 170
GROUP BY p.id, p.player_name
ORDER BY p.player_name;
```

Players with no 2015/2016 matches are listed with 0, and "starts with Adam" also matches names like Adama and Adamo; use `LIKE N'Adam %'` for the first name Adam only.

### bird-180: pass

The build-up play dribbling class was **Little** (the team is Portsmouth).

```sql
SELECT ta.buildUpPlayDribblingClass
FROM dbo.Team_Attributes AS ta
WHERE ta.date LIKE '2015-09-10%'
    AND EXISTS (
        SELECT 1
        FROM dbo.Team AS t
        INNER JOIN dbo.Match AS m
            ON t.team_api_id IN (m.home_team_api_id, m.away_team_api_id)
        INNER JOIN dbo.Country AS c
            ON c.id = m.country_id
        WHERE t.team_api_id = ta.team_api_id
            AND t.team_short_name = 'POR'
            AND c.name = 'England'
    );
```

The country is taken from the team's matches, because FC Porto and Portimonense also use the short name POR.

### bird-181: pass

```sql
SELECT
    t.team_long_name,
    t.team_short_name,
    COUNT(*) AS home_wins
FROM dbo.Match AS m
INNER JOIN dbo.Team AS t
    ON t.team_api_id = m.home_team_api_id
CROSS APPLY (
    SELECT TOP (1)
        ta.buildUpPlaySpeedClass
    FROM dbo.Team_Attributes AS ta
    WHERE ta.team_api_id = m.home_team_api_id
        AND ta.date <= m.date
    ORDER BY ta.date DESC, ta.id DESC
) AS r
WHERE m.home_team_goal - m.away_team_goal >= 3
    AND r.buildUpPlaySpeedClass = N'Fast'
GROUP BY t.team_api_id, t.team_long_name, t.team_short_name
ORDER BY home_wins DESC, t.team_long_name;
```

Matches played before a club's first rating are not counted, because no speed class was known at that time.

### bird-182: pass

```sql
SELECT
    m.season,
    COUNT(DISTINCT p.player_api_id) AS player_count
FROM dbo.Match AS m
CROSS APPLY (
    VALUES
        (m.away_player_1),
        (m.away_player_2),
        (m.away_player_3),
        (m.away_player_4),
        (m.away_player_5),
        (m.away_player_6),
        (m.away_player_7),
        (m.away_player_8),
        (m.away_player_9),
        (m.away_player_10),
        (m.away_player_11)
) AS p (player_api_id)
WHERE m.home_team_goal - m.away_team_goal >= 5
GROUP BY m.season
ORDER BY m.season;
```

Some of these matches have missing lineup entries, so the counts cover recorded players only. 2008/2009 is the most affected: about a third of its 35 matches have gaps, so its figure is likely too low.

### bird-183: pass

England had the most, with 12 distinct players weighing 210 pounds or more.

```sql
WITH HeavyPlayers AS (
    SELECT
        m.country_id,
        COUNT(DISTINCT p.player_api_id) AS player_count
    FROM dbo.Match AS m
    CROSS APPLY (
        VALUES
            (m.home_player_1), (m.home_player_2), (m.home_player_3), (m.home_player_4),
            (m.home_player_5), (m.home_player_6), (m.home_player_7), (m.home_player_8),
            (m.home_player_9), (m.home_player_10), (m.home_player_11),
            (m.away_player_1), (m.away_player_2), (m.away_player_3), (m.away_player_4),
            (m.away_player_5), (m.away_player_6), (m.away_player_7), (m.away_player_8),
            (m.away_player_9), (m.away_player_10), (m.away_player_11)
    ) AS x (player_api_id)
    INNER JOIN dbo.Player AS p
        ON p.player_api_id = x.player_api_id
    WHERE p.weight >= 210
    GROUP BY m.country_id
),
Ranked AS (
    SELECT
        c.name,
        h.player_count,
        RANK() OVER (ORDER BY h.player_count DESC) AS rnk
    FROM HeavyPlayers AS h
    INNER JOIN dbo.Country AS c
        ON c.id = h.country_id
)
SELECT
    name AS country_name,
    player_count
FROM Ranked
WHERE rnk = 1
ORDER BY country_name;
```

Each player is counted once per country, however many matches they played.

### bird-184: pass

In 2008/2009, 472 players appeared, with an average height of 181.79 cm; in 2015/2016, 508 players appeared, averaging 182.14 cm.

```sql
WITH Lineup AS (
    SELECT DISTINCT
        m.season,
        v.player_api_id
    FROM dbo.Match AS m
    INNER JOIN dbo.League AS l
        ON l.id = m.league_id
    INNER JOIN dbo.Country AS c
        ON c.id = l.country_id
    CROSS APPLY (VALUES
        (m.home_player_1), (m.home_player_2), (m.home_player_3), (m.home_player_4),
        (m.home_player_5), (m.home_player_6), (m.home_player_7), (m.home_player_8),
        (m.home_player_9), (m.home_player_10), (m.home_player_11),
        (m.away_player_1), (m.away_player_2), (m.away_player_3), (m.away_player_4),
        (m.away_player_5), (m.away_player_6), (m.away_player_7), (m.away_player_8),
        (m.away_player_9), (m.away_player_10), (m.away_player_11)
    ) AS v (player_api_id)
    WHERE c.name = N'Italy'
        AND m.season IN (N'2008/2009', N'2015/2016')
        AND v.player_api_id IS NOT NULL
)
SELECT
    lu.season,
    COUNT(*) AS player_count,
    CAST(AVG(CAST(p.height AS decimal(10, 4))) AS decimal(5, 2)) AS avg_height_cm
FROM Lineup AS lu
INNER JOIN dbo.Player AS p
    ON p.player_api_id = lu.player_api_id
GROUP BY lu.season
ORDER BY lu.season;
```

Each player counts once per season, however many matches he played; players in both seasons count in each.

### bird-185: pass

**416** players are over 180 cm tall and have a volley score above 70 on their most recent rating record.

```sql
WITH RankedRatings AS (
    SELECT
        pa.player_api_id,
        pa.volleys,
        ROW_NUMBER() OVER (
            PARTITION BY pa.player_api_id
            ORDER BY pa.date DESC, pa.id DESC
        ) AS rn
    FROM dbo.Player_Attributes AS pa
)
SELECT COUNT(*) AS player_count
FROM dbo.Player AS p
INNER JOIN RankedRatings AS r
    ON r.player_api_id = p.player_api_id
WHERE r.rn = 1
    AND p.height > 180
    AND r.volleys > 70;
```

### bird-186: pass

The average is **3.46** home-team goals per player.

```sql
SELECT
    CAST(ROUND(AVG(CAST(t.total_goals AS decimal(19, 4))), 2) AS decimal(10, 2)) AS avg_home_team_goals
FROM (
    SELECT
        p.id,
        COALESCE(SUM(m.home_team_goal), 0) AS total_goals
    FROM dbo.Player AS p
    LEFT JOIN dbo.Match AS m
        ON m.home_player_3 = p.player_api_id
    GROUP BY p.id
) AS t;
```

This covers all 11,060 players. The 8,685 who were never the home team's third listed player count as 0; averaging only the 2,375 who were would give about 16.12.

### bird-187: pass

**Poland** had the fewest, with 206 different players weighing 160 pounds or less.

```sql
SELECT TOP (1) WITH TIES
    c.name
FROM dbo.Country AS c
LEFT JOIN dbo.League AS l
    ON l.country_id = c.id
LEFT JOIN dbo.Match AS m
    ON m.league_id = l.id
OUTER APPLY (
    VALUES
        (m.home_player_1), (m.home_player_2), (m.home_player_3), (m.home_player_4),
        (m.home_player_5), (m.home_player_6), (m.home_player_7), (m.home_player_8),
        (m.home_player_9), (m.home_player_10), (m.home_player_11),
        (m.away_player_1), (m.away_player_2), (m.away_player_3), (m.away_player_4),
        (m.away_player_5), (m.away_player_6), (m.away_player_7), (m.away_player_8),
        (m.away_player_9), (m.away_player_10), (m.away_player_11)
) AS v (player_api_id)
LEFT JOIN dbo.Player AS p
    ON p.player_api_id = v.player_api_id
    AND p.weight <= 160
GROUP BY
    c.id,
    c.name
ORDER BY COUNT(DISTINCT p.player_api_id);
```

Each player is counted once per country. Counting every match appearance instead would make Switzerland the lowest (7,646, against 7,858 for Poland), though some matches have missing lineups.

### bird-188: pass

As of 1 January 2015, **1,795** players preferred their left foot and had a low or medium attacking work rate.

```sql
WITH latest AS (
    SELECT
        pa.player_api_id,
        pa.preferred_foot,
        pa.attacking_work_rate,
        ROW_NUMBER() OVER (
            PARTITION BY pa.player_api_id
            ORDER BY pa.date DESC, pa.id DESC
        ) AS rn
    FROM dbo.Player_Attributes AS pa
    WHERE pa.date < '2015-01-02'
)
SELECT COUNT(*) AS player_count
FROM latest AS l
WHERE l.rn = 1
    AND l.preferred_foot = 'left'
    AND l.attacking_work_rate IN ('low', 'medium');
```

This uses each player's most recent record on or before that date. Players whose work rate in that record is missing or invalid (such as `None` or `norm`) are not counted.

### bird-189: pass

**3.9%** of left-footed players with a current attacking work rate rating are rated low.

```sql
WITH latest AS (
    SELECT
        preferred_foot,
        attacking_work_rate,
        ROW_NUMBER() OVER (
            PARTITION BY player_api_id
            ORDER BY
                date DESC,
                CASE WHEN preferred_foot IS NULL THEN 1 ELSE 0 END,
                id DESC
        ) AS rn
    FROM dbo.Player_Attributes
)
SELECT
    CAST(100.0 * SUM(CASE WHEN attacking_work_rate = 'low' THEN 1 ELSE 0 END)
        / NULLIF(COUNT(*), 0) AS decimal(5, 1)) AS low_attacking_work_rate_pct
FROM latest
WHERE rn = 1
    AND preferred_foot = 'left'
    AND attacking_work_rate IN ('low', 'medium', 'high');
```

I counted only low, medium and high as ratings, so NULL, the text `None` and stray codes (`norm`, `stoc`, `y`) are left out; including the stray codes would still give 3.9%.

### bird-190: pass

```sql
SELECT
    p.player_name,
    COUNT(DISTINCT m.id) AS matches_played
FROM dbo.Player AS p
LEFT JOIN dbo.Match AS m
    ON m.season = '2015/2016'
    AND p.player_api_id IN (
        m.home_player_1, m.home_player_2, m.home_player_3, m.home_player_4,
        m.home_player_5, m.home_player_6, m.home_player_7, m.home_player_8,
        m.home_player_9, m.home_player_10, m.home_player_11,
        m.away_player_1, m.away_player_2, m.away_player_3, m.away_player_4,
        m.away_player_5, m.away_player_6, m.away_player_7, m.away_player_8,
        m.away_player_9, m.away_player_10, m.away_player_11
    )
WHERE p.player_name LIKE 'Aaron%'
    AND p.birthday >= '1991-01-01'
GROUP BY
    p.id,
    p.player_name
ORDER BY p.player_name;
```

"Born after 1990" is read as born in 1991 or later, and players with no 2015/2016 matches are listed with 0; change `LEFT JOIN` to `INNER JOIN` to drop them.

### bird-191: pass

**654** players had a jumping score of 80 or higher in that period.

```sql
SELECT COUNT(DISTINCT pa.player_api_id) AS player_count
FROM dbo.Player_Attributes AS pa
WHERE pa.jumping >= 80
    AND pa.date >= '2007-02-22 00:00:00'
    AND pa.date < '2007-08-31 00:00:00';
```

Each player is counted once, even with several qualifying assessments in the period.

### bird-192: pass

KSV Cercle Brugge's build-up-play speed class was **Fast**.

```sql
SELECT TOP (1)
    ta.buildUpPlaySpeedClass
FROM dbo.Team AS t
JOIN dbo.Team_Attributes AS ta
    ON ta.team_api_id = t.team_api_id
WHERE t.team_long_name = N'KSV Cercle Brugge'
    AND ta.date <= (
        SELECT MAX(m.date)
        FROM dbo.Match AS m
        WHERE m.season = N'2012/2013'
            AND t.team_api_id IN (m.home_team_api_id, m.away_team_api_id)
    )
ORDER BY ta.date DESC;
```

### bird-193: pass

Landon Donovan's overall rating was **18.67%** higher than the average on 12 July 2013.

```sql
WITH RankedRatings AS (
    SELECT
        pa.player_api_id,
        pa.overall_rating,
        pa.defensive_work_rate,
        ROW_NUMBER() OVER (
            PARTITION BY pa.player_api_id
            ORDER BY pa.date DESC, pa.id DESC
        ) AS rn
    FROM dbo.Player_Attributes AS pa
    WHERE pa.date < '2013-07-13'
        AND pa.overall_rating IS NOT NULL
)
SELECT CAST(
        (MAX(CASE WHEN p.player_name = N'Landon Donovan' THEN r.overall_rating END)
            / AVG(CAST(r.overall_rating AS float)) - 1) * 100
        AS decimal(10, 2)) AS pct_higher
FROM RankedRatings AS r
INNER JOIN dbo.Player AS p
    ON p.player_api_id = r.player_api_id
WHERE r.rn = 1
    AND r.defensive_work_rate IN (N'low', N'medium', N'high')
```

Each player counts once, using their latest non-NULL rating on or before that date. The work-rate filter applies to that same record, and the average includes Donovan himself.

### bird-194: pass

The oldest such client is linked to account 3214, and the gap between the highest and lowest district-average salaries is 4,431.

```sql
WITH oldest_client AS (
    SELECT TOP (1) WITH TIES
        c.client_id
    FROM dbo.client AS c
    INNER JOIN dbo.district AS d
        ON d.district_id = c.district_id
    WHERE c.gender = 'F'
        AND d.A11 = (SELECT MIN(A11) FROM dbo.district)
    ORDER BY c.birth_date
)
SELECT
    dp.account_id,
    (SELECT MAX(A11) - MIN(A11) FROM dbo.district) AS salary_difference
FROM oldest_client AS oc
INNER JOIN dbo.disp AS dp
    ON dp.client_id = oc.client_id
ORDER BY dp.account_id;
```

She is a DISPONENT (authorised user) on that account, not its OWNER; the salary difference is taken across all districts.

### bird-195: pass

She opened her account in the **Tachov** district.

```sql
SELECT d.A2
FROM dbo.client AS c
INNER JOIN dbo.disp AS dp
    ON dp.client_id = c.client_id
INNER JOIN dbo.account AS a
    ON a.account_id = dp.account_id
INNER JOIN dbo.district AS d
    ON d.district_id = a.district_id
WHERE c.gender = 'F'
    AND c.birth_date = '1976-01-29'
    AND dp.type = 'OWNER';
```

### bird-196: pass

In Ceske Budejovice, the most populous south Bohemia district, 40.00% of resident clients are male (18 of 45).

```sql
SELECT CAST(100.0 * SUM(CASE WHEN c.gender = 'M' THEN 1 ELSE 0 END) / COUNT(*) AS decimal(5, 2)) AS male_percentage
FROM dbo.client AS c
WHERE c.district_id = (
    SELECT TOP (1) d.district_id
    FROM dbo.district AS d
    WHERE d.A3 = 'south Bohemia'
    ORDER BY TRY_CAST(d.A4 AS int) DESC
);
```

### bird-197: pass

The recorded balance rose by about 430.45%, from 1,100 to 5,835.

```sql
SELECT
    CAST((MAX(CASE WHEN t.date = '1998-12-27' THEN t.balance END)
        - MAX(CASE WHEN t.date = '1993-03-22' THEN t.balance END)) * 100.0
        / NULLIF(MAX(CASE WHEN t.date = '1993-03-22' THEN t.balance END), 0) AS decimal(19, 4)) AS percentage_increase
FROM dbo.loan AS l
INNER JOIN dbo.trans AS t
    ON t.account_id = l.account_id
WHERE l.date = '1993-07-05'
    AND t.date IN ('1993-03-22', '1998-12-27')
GROUP BY l.loan_id;
```

### bird-198: pass

```sql
SELECT
    a.account_id,
    a.frequency
FROM dbo.account AS a
INNER JOIN dbo.district AS d
    ON d.district_id = a.district_id
WHERE d.A3 = N'east Bohemia'
    AND a.date >= '19950101'
    AND a.date < '20010101'
ORDER BY a.account_id;
```

### bird-199: pass

```sql
SELECT
    d.A2 AS district_name,
    CAST(ROUND((d.A13 - d.A12) * 100.0 / NULLIF(d.A12, 0), 2) AS decimal(10, 2)) AS unemployment_pct_change
FROM dbo.district AS d
WHERE d.A12 IS NOT NULL
    AND d.A13 IS NOT NULL
    AND EXISTS (
        SELECT 1
        FROM dbo.account AS a
        INNER JOIN dbo.loan AS l
            ON l.account_id = a.account_id
        WHERE a.district_id = d.district_id
            AND l.status = 'D'
    )
ORDER BY d.A2;
```

Each district is listed once, and the change is relative to the 1995 rate: (1996 − 1995) / 1995 × 100.

### bird-200: pass

The only non-OWNER type in those districts is DISPONENT, with 461 distinct accounts.

```sql
SELECT
    dp.type,
    COUNT(DISTINCT dp.account_id) AS account_count
FROM dbo.disp AS dp
INNER JOIN dbo.account AS a
    ON a.account_id = dp.account_id
INNER JOIN dbo.district AS d
    ON d.district_id = a.district_id
WHERE dp.type <> 'OWNER'
    AND d.A11 > 8000
    AND d.A11 <= 9000
GROUP BY dp.type;
```

This uses the district of the account's branch, not the client's district.

### bird-201: pass

The total loan amount grew by about **25.30%** from 1996 to 1997.

```sql
SELECT
    100.0 * (SUM(CASE WHEN l.date >= '19970101' THEN CAST(l.amount AS float) ELSE 0 END)
           - SUM(CASE WHEN l.date < '19970101' THEN CAST(l.amount AS float) ELSE 0 END))
    / NULLIF(SUM(CASE WHEN l.date < '19970101' THEN CAST(l.amount AS float) ELSE 0 END), 0) AS growth_percentage
FROM dbo.loan AS l
WHERE l.date >= '19960101'
    AND l.date < '19980101'
    AND EXISTS (
        SELECT 1
        FROM dbo.disp AS d
        INNER JOIN dbo.client AS c
            ON c.client_id = d.client_id
        WHERE d.account_id = l.account_id
            AND d.type = 'OWNER'
            AND c.gender = 'M'
    );
```

"Owned by" is read as `disp.type = 'OWNER'`, so accounts where a male client is only a `DISPONENT` (authorised user) are not counted on that basis.

### bird-202: pass

Account 3 receives statements monthly (`POPLATEK MESICNE`), and the payment-purpose code for the 3,539 total is `POJISTNE` (insurance payment).

```sql
SELECT
    a.frequency,
    o.k_symbol
FROM dbo.account AS a
INNER JOIN dbo.[order] AS o
    ON o.account_id = a.account_id
WHERE a.account_id = 3
GROUP BY
    a.account_id,
    a.frequency,
    o.k_symbol
HAVING CAST(SUM(o.amount) AS decimal(19, 4)) = 3539;
```

### bird-203: pass

**Hl.m. Praha** had the largest population, with 1,204,953 inhabitants. The first month was January 1993, and no other district tied.

```sql
WITH first_month AS (
    SELECT DATEFROMPARTS(YEAR(MIN(a.date)), MONTH(MIN(a.date)), 1) AS month_start
    FROM dbo.account AS a
)
SELECT TOP (1) WITH TIES
    d.A2 AS district_name,
    TRY_CAST(d.A4 AS int) AS inhabitants
FROM dbo.district AS d
WHERE EXISTS (
    SELECT 1
    FROM dbo.account AS a
    CROSS JOIN first_month AS fm
    WHERE a.district_id = d.district_id
        AND a.date >= fm.month_start
        AND a.date < DATEADD(MONTH, 1, fm.month_start)
)
ORDER BY TRY_CAST(d.A4 AS int) DESC;
```

### bird-204: FAIL: rows differ (1 expected, 1 returned)

17,195 transactions have no payment purpose noted.

```sql
SELECT COUNT(*) AS transaction_count
FROM dbo.trans AS t
WHERE (t.k_symbol IS NULL OR LTRIM(RTRIM(t.k_symbol)) = '')
    AND EXISTS (
        SELECT 1
        FROM dbo.disp AS d
        INNER JOIN dbo.client AS c
            ON c.client_id = d.client_id
        WHERE d.account_id = t.account_id
            AND d.type = 'OWNER'
            AND c.gender = 'M'
            AND c.birth_date >= '19740101'
            AND c.birth_date < '19770101'
    );
```

"Held by" is read as the account's `OWNER`, so accounts where the customer is only a `DISPONENT` (authorised user) are excluded. "Not noted" covers both NULL (15,466) and blank (1,729) values of `k_symbol`.

```
expected:
19143
got:
17195
```

### bird-205: pass

Brno - mesto carries the heaviest burden, at 27,752 koruna of active loans per account, with no tie for first place.

```sql
WITH top_districts AS (
    SELECT TOP (5) WITH TIES
        d.district_id,
        d.A2
    FROM dbo.district AS d
    ORDER BY TRY_CAST(d.A4 AS int) DESC
),
active_loans AS (
    SELECT
        l.account_id,
        SUM(CAST(l.amount AS bigint)) AS active_amount
    FROM dbo.loan AS l
    WHERE l.status IN (N'C', N'D')
    GROUP BY l.account_id
)
SELECT
    td.A2 AS district_name,
    CAST(ROUND(SUM(COALESCE(al.active_amount, 0)) * 1.0 / NULLIF(COUNT(a.account_id), 0), 0) AS int) AS avg_active_loan_per_account
FROM top_districts AS td
LEFT JOIN dbo.account AS a
    ON a.district_id = td.district_id
LEFT JOIN active_loans AS al
    ON al.account_id = a.account_id
GROUP BY
    td.district_id,
    td.A2
ORDER BY SUM(COALESCE(al.active_amount, 0)) * 1.0 / NULLIF(COUNT(a.account_id), 0) DESC;
```

The query returns all five districts, heaviest first, and uses the approved loan amount (`amount`), not the outstanding balance, which the `loan` table does not hold.

### bird-206: pass

**Prague** has the largest total, with 4,760,472 in approved loans still being repaid on 31 December 1995.

```sql
SELECT TOP (1) WITH TIES
    d.A3 AS region,
    SUM(CAST(l.amount AS bigint)) AS total_approved_amount
FROM dbo.loan AS l
INNER JOIN dbo.account AS a
    ON a.account_id = l.account_id
INNER JOIN dbo.district AS d
    ON d.district_id = a.district_id
WHERE l.date <= '1995-12-31'
    AND DATEADD(MONTH, l.duration, l.date) > '1995-12-31'
GROUP BY d.A3
ORDER BY SUM(CAST(l.amount AS bigint)) DESC;
```

Region means the account's branch district. I did not filter on `status`: it holds one undated value per loan, so loans marked finished (A or B) are included if their term covered that day. Counting only C and D would change the winner to north Moravia, with 2,398,224.

### bird-207: pass

**32** North Bohemia accounts opened on or before 31 December 1995 have had at least one transaction with partner bank AB.

```sql
SELECT COUNT(*) AS account_count
FROM dbo.account AS a
INNER JOIN dbo.district AS d
    ON d.district_id = a.district_id
WHERE d.A3 = N'north Bohemia'
    AND a.date <= '1995-12-31'
    AND EXISTS (
        SELECT 1
        FROM dbo.trans AS t
        WHERE t.account_id = a.account_id
            AND t.bank = N'AB'
    );
```

This treats every account opened by that date as existing at the end of 1995, because the table has no closing date.

### bird-208: pass

The 10 East Bohemia districts that serve at least one client born in the 1980s have an average salary of 8,618.20.

```sql
SELECT
    CAST(ROUND(AVG(CAST(d.A11 AS decimal(19, 4))), 2) AS decimal(19, 2)) AS avg_salary,
    COUNT(*) AS district_count
FROM dbo.district AS d
WHERE d.A3 = N'east Bohemia'
    AND EXISTS (
        SELECT 1
        FROM dbo.account AS a
        INNER JOIN dbo.disp AS dp
            ON dp.account_id = a.account_id
        INNER JOIN dbo.client AS c
            ON c.client_id = dp.client_id
        WHERE a.district_id = d.district_id
            AND dp.type = N'OWNER'
            AND c.birth_date >= '19800101'
            AND c.birth_date < '19900101'
    );
```

"Holds an account" is read as being its owner (`OWNER`); including `DISPONENT` clients gives the same result. Each district counts once in the average, regardless of how many clients it serves.

### bird-209: pass

The average is **9357.25**, across the districts in central Bohemia where at least one such client lives.

```sql
SELECT
    CAST(AVG(CAST(di.A11 AS decimal(19, 4))) AS decimal(10, 2)) AS avg_district_salary
FROM dbo.district AS di
WHERE di.A3 = 'central Bohemia'
    AND EXISTS (
        SELECT 1
        FROM dbo.client AS c
        INNER JOIN dbo.disp AS o
            ON o.client_id = c.client_id
        WHERE c.district_id = di.district_id
            AND o.type = 'OWNER'
            AND NOT EXISTS (
                SELECT 1
                FROM dbo.disp AS d
                INNER JOIN dbo.card AS ca
                    ON ca.disp_id = d.disp_id
                WHERE d.account_id = o.account_id
            )
    );
```

Each district counts once, regardless of how many of these clients live there; the result is not weighted by client count.

### bird-210: pass

The average is **0.11** loans per account, including accounts that never had a loan.

```sql
SELECT
    CAST(ROUND(COUNT(l.loan_id) * 1.0 / NULLIF(COUNT(DISTINCT d.account_id), 0), 2) AS decimal(10, 2)) AS avg_loans_per_account
FROM dbo.disp AS d
INNER JOIN dbo.client AS c
    ON c.client_id = d.client_id
LEFT JOIN dbo.loan AS l
    ON l.account_id = d.account_id
WHERE d.type = N'OWNER'
    AND c.birth_date < '19500101';
```

### bird-211: pass

**1,556 household payments and 337 payments for another recorded purpose.**

```sql
SELECT
    COUNT(CASE WHEN t.k_symbol = 'SIPO' THEN 1 END) AS household_payments,
    COUNT(CASE WHEN t.k_symbol <> 'SIPO' AND TRIM(t.k_symbol) <> '' THEN 1 END) AS other_purpose_payments
FROM dbo.trans AS t
WHERE t.amount > 4000
    AND t.type <> 'PRIJEM'
    AND EXISTS (
        SELECT 1
        FROM dbo.disp AS d
        INNER JOIN dbo.client AS c
            ON c.client_id = d.client_id
        WHERE d.account_id = t.account_id
            AND c.gender = 'M'
            AND c.birth_date >= '19740101'
            AND c.birth_date < '19770101'
    );
```

A blank purpose (149 transactions store a single space) is treated as not recorded. Incoming credits (`PRIJEM`) are excluded because they are not payments made from the account; this does not change either figure today.

### bird-212: pass

```sql
WITH loans AS (
    SELECT l.account_id, SUM(l.amount) AS total_borrowed
    FROM dbo.loan AS l
    GROUP BY l.account_id
)
SELECT
    a.account_id,
    a.date AS opening_date,
    ln.total_borrowed,
    (
        SELECT COUNT(DISTINCT t.account)
        FROM dbo.trans AS t
        WHERE t.account_id = a.account_id
            AND t.operation IN ('PREVOD Z UCTU', 'PREVOD NA UCET')
            AND t.account <> 0
    ) AS outside_counterparties,
    hd.A2 AS home_district,
    CAST(hd.A4 AS int) AS home_district_population,
    RANK() OVER (ORDER BY CAST(hd.A4 AS int) DESC) AS population_rank
FROM dbo.account AS a
JOIN dbo.district AS bd
    ON bd.district_id = a.district_id
JOIN loans AS ln
    ON ln.account_id = a.account_id
LEFT JOIN dbo.disp AS dp
    ON dp.account_id = a.account_id
    AND dp.type = 'OWNER'
LEFT JOIN dbo.client AS c
    ON c.client_id = dp.client_id
LEFT JOIN dbo.district AS hd
    ON hd.district_id = c.district_id
WHERE bd.A2 = 'Prachatice'
ORDER BY
    population_rank,
    a.account_id;
```

Only 2 of the 14 borrowing households have a home district other than Prachatice, so this branch alone is too small a sample to show whether the two groups transact differently.

### bird-213: pass

For both women (16 districts) and men (22 districts), the most populous district is Hl.m. Praha, with 1,204,953 inhabitants.

```sql
WITH gold_accounts AS (
    SELECT DISTINCT
        cl.gender,
        a.account_id,
        a.district_id
    FROM dbo.card AS c
    INNER JOIN dbo.disp AS cd
        ON cd.disp_id = c.disp_id
    INNER JOIN dbo.account AS a
        ON a.account_id = cd.account_id
    INNER JOIN dbo.disp AS o
        ON o.account_id = a.account_id
        AND o.type = 'OWNER'
    INNER JOIN dbo.client AS cl
        ON cl.client_id = o.client_id
    WHERE c.type = 'gold'
),
rich_accounts AS (
    SELECT t.account_id
    FROM dbo.trans AS t
    WHERE t.account_id IN (SELECT g.account_id FROM gold_accounts AS g)
    GROUP BY t.account_id
    HAVING AVG(CAST(t.balance AS float)) > 1000
),
gender_districts AS (
    SELECT DISTINCT
        g.gender,
        d.district_id,
        d.A2 AS district_name,
        TRY_CAST(d.A4 AS int) AS inhabitants,
        d.A11 AS salary,
        d.A10 AS urban_ratio
    FROM gold_accounts AS g
    INNER JOIN rich_accounts AS r
        ON r.account_id = g.account_id
    INNER JOIN dbo.district AS d
        ON d.district_id = g.district_id
    WHERE TRY_CAST(d.A4 AS int) > 100000
),
ranked AS (
    SELECT
        gender,
        district_name,
        inhabitants,
        COUNT(*) OVER (PARTITION BY gender) AS district_count,
        AVG(CAST(salary AS float)) OVER (PARTITION BY gender) AS avg_salary,
        AVG(urban_ratio) OVER (PARTITION BY gender) AS avg_urban_ratio,
        RANK() OVER (PARTITION BY gender ORDER BY inhabitants DESC) AS rnk
    FROM gender_districts
)
SELECT
    gender,
    district_count,
    district_name AS most_populous_district,
    inhabitants,
    CAST(ROUND(avg_salary, 2) AS decimal(10, 2)) AS avg_salary,
    CAST(ROUND(avg_urban_ratio, 2) AS decimal(5, 2)) AS avg_urban_ratio
FROM ranked
WHERE rnk = 1
ORDER BY
    CASE gender WHEN 'F' THEN 1 ELSE 2 END,
    district_name;
```

Each district counts once per gender in the averages, however many gold-card accounts it holds.

### bird-214: FAIL: rows differ (1 expected, 11 returned)

The largest recipient is bank AB, account 44119823, with 12 payments totalling 108,408. No other pair ties with it.

```sql
SELECT
    t.bank AS recipient_bank,
    t.account AS recipient_account,
    COUNT(*) AS payment_count,
    SUM(CAST(t.amount AS bigint)) AS total_amount
FROM dbo.trans AS t
INNER JOIN dbo.account AS a
    ON a.account_id = t.account_id
INNER JOIN dbo.district AS d
    ON d.district_id = a.district_id
WHERE t.type = 'VYDAJ'
    AND t.date >= '19980101'
    AND t.date < '19990101'
    AND t.bank IS NOT NULL
    AND t.account IS NOT NULL
    AND TRY_CAST(d.A4 AS int) >= 250000
    AND EXISTS (
        SELECT 1
        FROM dbo.disp AS dp
        INNER JOIN dbo.card AS c
            ON c.disp_id = dp.disp_id
        WHERE dp.account_id = a.account_id
            AND dp.type = 'OWNER'
            AND c.type = 'gold'
    )
GROUP BY
    t.bank,
    t.account
ORDER BY
    total_amount DESC,
    recipient_bank,
    recipient_account
```

This returns the full ranking of 11 pairs. It leaves out 638 debits (5,115,160 in total), such as cash and card withdrawals, because they have no recipient bank. For only the top pair including ties, use `SELECT TOP (1) WITH TIES` and order by `total_amount DESC` alone.

```
expected:
AB | 44119823 | 12 | 108408
got:
AB | 44119823 | 12 | 108408
WX | 58574038 | 12 | 72984
OP | 16547310 | 12 | 66204
KL | 21153784 | 12 | 65904
IJ | 41931992 | 12 | 56868
AB | 15214342 | 12 | 52548
UV | 42156320 | 12 | 50232
MN | 37446361 | 12 | 48336
```

### bird-215: pass

**93.31%** of the purpose-stated outgoing payment amount from Pisek branch accounts went to household bill payments (SIPO).

```sql
SELECT
    CAST(ROUND(100.0 * SUM(CASE WHEN t.k_symbol = N'SIPO' THEN CAST(t.amount AS bigint) ELSE 0 END)
        / NULLIF(SUM(CAST(t.amount AS bigint)), 0), 2) AS decimal(5, 2)) AS sipo_percentage
FROM dbo.trans AS t
INNER JOIN dbo.account AS a
    ON a.account_id = t.account_id
INNER JOIN dbo.district AS d
    ON d.district_id = a.district_id
WHERE d.A2 = N'Pisek'
    AND t.type = N'VYDAJ'
    AND LTRIM(RTRIM(t.k_symbol)) <> N'';
```

Payments with a NULL or blank `k_symbol` are treated as not stating a purpose; 294 Pisek outgoing payments hold only a space there, and counting them would lower the percentage.

### bird-216: pass

```sql
WITH client_districts AS (
    SELECT
        d.district_id,
        d.A2 AS district_name,
        d.A3 AS region,
        d.A11 AS avg_salary,
        d.A13 AS unemployment_1996,
        ROW_NUMBER() OVER (
            PARTITION BY d.A3
            ORDER BY TRY_CAST(d.A4 AS int) DESC, d.A2
        ) AS population_rank
    FROM dbo.district AS d
    WHERE EXISTS (
        SELECT 1
        FROM dbo.client AS c
        INNER JOIN dbo.disp AS dp
            ON dp.client_id = c.client_id
        WHERE c.district_id = d.district_id
            AND c.gender = 'F'
            AND dp.type = 'OWNER'
            AND EXISTS (SELECT 1 FROM dbo.card AS cr WHERE cr.disp_id = dp.disp_id)
            AND EXISTS (SELECT 1 FROM dbo.loan AS l WHERE l.account_id = dp.account_id)
    )
)
SELECT
    region,
    CAST(AVG(CAST(avg_salary AS decimal(19, 4))) AS decimal(10, 2)) AS avg_district_salary,
    CAST(AVG(CAST(unemployment_1996 AS decimal(19, 4))) AS decimal(10, 2)) AS avg_unemployment_rate_1996,
    MAX(CASE WHEN population_rank = 1 THEN district_name END) AS most_populous_district
FROM client_districts
GROUP BY region
ORDER BY region;
```

Assumption: each district counts once in its region's averages, regardless of how many qualifying clients live there (not weighted by client count).

### bird-217: pass

```sql
WITH top_districts AS (
    SELECT TOP (3)
        d.A2 AS district_name,
        TRY_CAST(d.A4 AS int) AS inhabitants,
        d.A16 AS crimes_1996
    FROM dbo.district AS d
    WHERE d.A3 = N'central Bohemia'
    ORDER BY
        TRY_CAST(d.A4 AS int) DESC,
        d.A2 COLLATE Latin1_General_100_CI_AI ASC
),
overall AS (
    SELECT AVG(CAST(d.A16 AS decimal(19, 4))) AS avg_all
    FROM dbo.district AS d
),
top_avg AS (
    SELECT AVG(CAST(t.crimes_1996 AS decimal(19, 4))) AS avg_top3
    FROM top_districts AS t
)
SELECT
    t.district_name,
    t.crimes_1996,
    CAST(ROUND(a.avg_top3, 2) AS decimal(19, 2)) AS top3_avg_crimes_1996,
    CAST(ROUND(o.avg_all, 2) AS decimal(19, 2)) AS overall_avg_crimes_1996,
    CAST(ROUND(a.avg_top3 - o.avg_all, 2) AS decimal(19, 2)) AS avg_difference
FROM top_districts AS t
CROSS JOIN top_avg AS a
CROSS JOIN overall AS o
ORDER BY
    t.inhabitants DESC,
    t.district_name COLLATE Latin1_General_100_CI_AI ASC;
```

The three averages repeat on each district's row, and the difference is calculated from the unrounded averages.

### bird-218: pass

For all three card types, the smallest home district is Jesenik, with 42,821 inhabitants and no ties.

```sql
WITH ranked AS (
    SELECT
        c.type AS card_type,
        dt.A2 AS district_name,
        TRY_CAST(dt.A4 AS int) AS inhabitants,
        DENSE_RANK() OVER (
            PARTITION BY c.type
            ORDER BY TRY_CAST(dt.A4 AS int)
        ) AS rnk,
        dt.district_id
    FROM dbo.card AS c
    INNER JOIN dbo.disp AS dp
        ON dp.disp_id = c.disp_id
    INNER JOIN dbo.client AS cl
        ON cl.client_id = dp.client_id
    INNER JOIN dbo.district AS dt
        ON dt.district_id = cl.district_id
    WHERE c.type IN (N'gold', N'classic', N'junior')
        AND TRY_CAST(dt.A4 AS int) IS NOT NULL
)
SELECT
    card_type,
    district_name,
    inhabitants
FROM ranked
WHERE rnk = 1
GROUP BY
    card_type,
    district_id,
    district_name,
    inhabitants
ORDER BY
    card_type,
    district_name;
```

### bird-219: pass

In north Bohemia, Litomerice's region, 147 accounts were opened in 1996. Their average end-of-1996 balance was **31,809.19**, and **Liberec** had the highest district average at 36,765.81.

```sql
WITH opened AS (
    SELECT
        d.district_id,
        d.A2 AS district_name,
        a.account_id,
        CAST(lb.balance AS decimal(19, 4)) AS end_balance
    FROM dbo.district AS d
    INNER JOIN dbo.account AS a
        ON a.district_id = d.district_id
    OUTER APPLY (
        SELECT TOP (1) t.balance
        FROM dbo.trans AS t
        WHERE t.account_id = a.account_id
            AND t.date <= '1996-12-31'
        ORDER BY t.date DESC, t.trans_id DESC
    ) AS lb
    WHERE d.A3 = (SELECT r.A3 FROM dbo.district AS r WHERE r.A2 = N'Litomerice')
        AND a.date >= '1996-01-01'
        AND a.date < '1997-01-01'
),
per_district AS (
    SELECT
        district_id,
        district_name,
        COUNT(*) AS accounts_opened,
        AVG(end_balance) AS avg_balance
    FROM opened
    GROUP BY district_id, district_name
)
SELECT
    p.district_name,
    p.accounts_opened AS accounts_opened_1996,
    CAST(ROUND(p.avg_balance, 2) AS decimal(19, 2)) AS avg_end_1996_balance,
    CAST(ROUND((SELECT AVG(o.end_balance) FROM opened AS o), 2) AS decimal(19, 2)) AS region_avg_end_1996_balance,
    FIRST_VALUE(p.district_name) OVER (ORDER BY p.avg_balance DESC, p.district_name) AS top_district
FROM per_district AS p
ORDER BY p.district_name;
```

The region-wide average and top district repeat on every row because you asked for a single SELECT.

### bird-220: pass

```sql
WITH top_loans AS (
    SELECT TOP (10)
        l.loan_id,
        a.district_id
    FROM dbo.loan AS l
    INNER JOIN dbo.account AS a
        ON a.account_id = l.account_id
    WHERE l.duration = 24
        AND a.frequency = N'POPLATEK TYDNE'
    ORDER BY l.amount DESC, l.loan_id ASC
),
loan_districts AS (
    SELECT
        d.district_id,
        d.A2 AS district_name,
        TRY_CAST(d.A4 AS int) AS inhabitants,
        d.A11 AS average_salary
    FROM dbo.district AS d
    WHERE d.district_id IN (SELECT t.district_id FROM top_loans AS t)
)
SELECT TOP (1)
    ld.district_name AS most_populous_district,
    ld.inhabitants AS number_of_inhabitants,
    CAST(ROUND(AVG(CAST(ld.average_salary AS decimal(19, 4))) OVER (), 2) AS decimal(19, 2)) AS average_salary
FROM loan_districts AS ld
ORDER BY ld.inhabitants DESC, ld.district_id ASC;
```

The ten loans come from eight distinct districts, and each district counts once in the salary average (8985.75); counting once per loan would give 8921.80 instead.

### bird-221: pass

```sql
WITH district_pop AS (
    SELECT
        d.district_id,
        d.A2 AS district_name,
        d.A3 AS region,
        TRY_CAST(d.A4 AS int) AS population
    FROM dbo.district AS d
),
withdrawals AS (
    SELECT
        a.district_id,
        SUM(CAST(t.amount AS bigint)) AS total_withdrawn
    FROM dbo.trans AS t
    INNER JOIN dbo.account AS a
        ON a.account_id = t.account_id
    WHERE t.type = 'VYDAJ'
    GROUP BY a.district_id
),
account_orders AS (
    SELECT
        o.account_id,
        SUM(o.amount) AS order_amount
    FROM dbo.[order] AS o
    GROUP BY o.account_id
),
order_burden AS (
    SELECT
        a.district_id,
        SUM(COALESCE(ao.order_amount, 0)) / COUNT(*) AS avg_order_debit
    FROM dbo.account AS a
    LEFT JOIN account_orders AS ao
        ON ao.account_id = a.account_id
    GROUP BY a.district_id
)
SELECT
    dp.district_name,
    dp.region,
    dp.population,
    w.total_withdrawn,
    CAST(ROUND(1.0 * w.total_withdrawn / dp.population, 2) AS decimal(19, 2)) AS withdrawals_per_inhabitant,
    RANK() OVER (ORDER BY 1.0 * w.total_withdrawn / dp.population DESC) AS withdrawal_rank,
    CAST(ROUND(ob.avg_order_debit, 2) AS decimal(19, 2)) AS avg_standing_order_debit_per_account
FROM district_pop AS dp
INNER JOIN withdrawals AS w
    ON w.district_id = dp.district_id
INNER JOIN order_burden AS ob
    ON ob.district_id = dp.district_id
WHERE dp.population >= 100000
ORDER BY withdrawal_rank, dp.district_name;
```

Districts are ranked on the unrounded ratio. Only `VYDAJ` counts as a withdrawal, as you specified, so the 16,666 transactions typed `VYBER` (Czech for "withdrawal") are excluded.

### bird-222: pass

```sql
WITH district_pop AS (
    SELECT
        d.district_id,
        d.A2 AS district_name,
        d.A3 AS region,
        d.A11 AS average_salary,
        TRY_CAST(d.A4 AS int) AS inhabitants,
        RANK() OVER (PARTITION BY d.A3 ORDER BY TRY_CAST(d.A4 AS int) DESC) AS population_rank,
        ROW_NUMBER() OVER (PARTITION BY d.A3 ORDER BY TRY_CAST(d.A4 AS int) DESC, d.district_id) AS rn
    FROM dbo.district AS d
),
region_clients AS (
    SELECT
        d.A3 AS region,
        COUNT(*) AS client_count
    FROM dbo.client AS c
    INNER JOIN dbo.district AS d
        ON d.district_id = c.district_id
    GROUP BY d.A3
)
SELECT
    a.account_id,
    a.date AS open_date,
    a.frequency,
    dp.district_name,
    dp.region,
    CASE WHEN a.district_id = c.district_id THEN 'Yes' ELSE 'No' END AS is_home_district,
    dp.average_salary,
    COALESCE(l.status, 'none') AS loan_status,
    COALESCE(l.amount, 0) AS loan_amount,
    t.transaction_count,
    t.total_income,
    t.total_expense,
    t.total_income - t.total_expense AS net_balance,
    COALESCE(rc.client_count, 0) AS region_client_count,
    top_d.district_name AS most_populous_district,
    top_d.inhabitants AS most_populous_district_inhabitants,
    dp.population_rank AS district_population_rank
FROM dbo.client AS c
INNER JOIN dbo.disp AS di
    ON di.client_id = c.client_id
INNER JOIN dbo.account AS a
    ON a.account_id = di.account_id
LEFT JOIN district_pop AS dp
    ON dp.district_id = a.district_id
LEFT JOIN district_pop AS top_d
    ON top_d.region = dp.region
    AND top_d.rn = 1
LEFT JOIN region_clients AS rc
    ON rc.region = dp.region
LEFT JOIN dbo.loan AS l
    ON l.account_id = a.account_id
CROSS APPLY (
    SELECT
        COUNT(*) AS transaction_count,
        COALESCE(SUM(CASE WHEN tr.type = 'PRIJEM' THEN CAST(tr.amount AS bigint) END), 0) AS total_income,
        COALESCE(SUM(CASE WHEN tr.type = 'VYDAJ' THEN CAST(tr.amount AS bigint) END), 0) AS total_expense
    FROM dbo.trans AS tr
    WHERE tr.account_id = a.account_id
) AS t
WHERE c.client_id = 3541
ORDER BY
    t.transaction_count DESC,
    a.account_id;
```

Account 2932 also has 20 transactions of a third type, `VYBER` (likely cash withdrawals), totalling 214,245. Following your hint, they count as transactions but not as expense; including them would cut the net balance from 248,197 to 33,952.

### bird-223: pass

```sql
WITH account_lent AS (
    SELECT
        a.account_id,
        a.district_id,
        CONVERT(char(4), YEAR(a.date)) AS opening_year,
        COALESCE(l.lent, 0) AS lent
    FROM dbo.account AS a
    INNER JOIN dbo.district AS d
        ON d.district_id = a.district_id
    LEFT JOIN (
        SELECT
            account_id,
            SUM(CAST(amount AS bigint)) AS lent
        FROM dbo.loan
        GROUP BY account_id
    ) AS l
        ON l.account_id = a.account_id
    WHERE d.A3 = N'central Bohemia'
        AND a.date >= '19960101'
),
district_year AS (
    SELECT
        opening_year,
        district_id,
        COUNT(*) AS accounts_opened,
        SUM(lent) AS total_lent,
        CAST(SUM(lent) AS decimal(19, 4)) / COUNT(*) AS lent_per_account
    FROM account_lent
    GROUP BY opening_year, district_id
)
SELECT
    opening_year,
    SUM(accounts_opened) AS accounts_opened,
    SUM(total_lent) AS total_amount_lent,
    CAST(ROUND(AVG(lent_per_account), 2) AS decimal(19, 2)) AS avg_district_lent_per_account
FROM district_year
GROUP BY opening_year
ORDER BY opening_year;
```

The average gives each district equal weight, regardless of how many accounts it opened. All 12 districts opened accounts in both years returned (1996 and 1997).

### bird-224: pass

```sql
SELECT TOP (10)
    d.A2 AS district,
    l.amount AS approved_amount,
    l.date AS approval_date,
    b.balance AS balance_end_of_day
FROM dbo.loan AS l
INNER JOIN dbo.account AS a
    ON a.account_id = l.account_id
LEFT JOIN dbo.district AS d
    ON d.district_id = a.district_id
OUTER APPLY (
    SELECT TOP (1)
        t.balance
    FROM dbo.trans AS t
    WHERE t.account_id = l.account_id
        AND t.date <= l.date
    ORDER BY t.date DESC, t.trans_id DESC
) AS b
WHERE l.duration = 24
    AND a.frequency = N'POPLATEK TYDNE'
ORDER BY l.amount DESC, l.date ASC, l.loan_id ASC;
```

If an account had no transaction on the approval date, the balance comes from its most recent earlier transaction.

### bird-225: FAIL: rows differ (21 expected, 21 returned)

```sql
SELECT
    c.client_id,
    c.gender,
    c.birth_date,
    cd.type AS card_type,
    ca.age_at_card_issue,
    l.loan_count,
    l.total_borrowed,
    CASE
        WHEN l.loan_count > 0 AND ca.age_at_card_issue < 30 THEN 'Young borrower'
        WHEN l.loan_count > 0 AND ca.age_at_card_issue >= 30 THEN 'Mature borrower'
        ELSE 'Non-borrower'
    END AS borrower_classification,
    d.A2 AS district_name,
    d.A11 AS district_average_salary,
    RANK() OVER (PARTITION BY c.gender ORDER BY ca.age_at_card_issue DESC) AS age_rank_within_gender
FROM dbo.card AS cd
INNER JOIN dbo.disp AS dp
    ON dp.disp_id = cd.disp_id
INNER JOIN dbo.client AS c
    ON c.client_id = dp.client_id
LEFT JOIN dbo.district AS d
    ON d.district_id = c.district_id
CROSS APPLY (
    SELECT YEAR(cd.issued) - YEAR(c.birth_date) AS age_at_card_issue
) AS ca
CROSS APPLY (
    SELECT
        COUNT(*) AS loan_count,
        COALESCE(SUM(ln.amount), 0) AS total_borrowed
    FROM dbo.loan AS ln
    WHERE ln.account_id = dp.account_id
) AS l
WHERE cd.issued >= '19940101'
    AND cd.issued < '19950101'
ORDER BY c.client_id;
```

Assumptions: rank 1 is the oldest client (remove `DESC` for youngest first), total borrowed is 0 when there are no loans, and the district is the client's own, which differs from the account's branch district for 10 of the 21 clients.

```
expected:
87 | F | 1946-11-17 00:00:00 | classic | 48 | 0 | 0 | Non-borrower | Olomouc | 8994 | 10
439 | F | 1968-09-12 00:00:00 | classic | 26 | 0 | 0 | Non-borrower | Trutnov | 8541 | 5
588 | F | 1960-10-20 00:00:00 | classic | 34 | 0 | 0 | Non-borrower | Trebic | 8814 | 7
1039 | F | 1980-10-11 00:00:00 | junior | 14 | 0 | 0 | Non-borrower | Karvina | 10177 | 2
1066 | M | 1940-10-18 00:00:00 | classic | 54 | 0 | 0 | Non-borrower | Hl.m. Praha | 12541 | 8
1146 | M | 1965-11-14 00:00:00 | classic | 29 | 0 | 0 | Non-borrower | Brno - mesto | 9897 | 3
1946 | M | 1935-07-19 00:00:00 | classic | 59 | 0 | 0 | Non-borrower | Olomouc | 8994 | 9
2363 | M | 1947-06-18 00:00:00 | classic | 47 | 0 | 0 | Non-borrower | Hradec Kralove | 9425 | 7
got:
87 | F | 1946-11-17 00:00:00 | classic | 48 | 0 | 0 | Non-borrower | Olomouc | 8994 | 2
439 | F | 1968-09-12 00:00:00 | classic | 26 | 0 | 0 | Non-borrower | Trutnov | 8541 | 8
588 | F | 1960-10-20 00:00:00 | classic | 34 | 0 | 0 | Non-borrower | Trebic | 8814 | 6
1039 | F | 1980-10-11 00:00:00 | junior | 14 | 0 | 0 | Non-borrower | Karvina | 10177 | 11
1066 | M | 1940-10-18 00:00:00 | classic | 54 | 0 | 0 | Non-borrower | Hl.m. Praha | 12541 | 2
1146 | M | 1965-11-14 00:00:00 | classic | 29 | 0 | 0 | Non-borrower | Brno - mesto | 9897 | 7
1946 | M | 1935-07-19 00:00:00 | classic | 59 | 0 | 0 | Non-borrower | Olomouc | 8994 | 1
2363 | M | 1947-06-18 00:00:00 | classic | 47 | 0 | 0 | Non-borrower | Hradec Kralove | 9425 | 3
```

### bird-226: pass

```sql
SELECT TOP (3)
    d.A2 AS branch_name,
    COUNT(*) AS transaction_count
FROM dbo.district AS d
INNER JOIN dbo.account AS a
    ON a.district_id = d.district_id
INNER JOIN dbo.trans AS t
    ON t.account_id = a.account_id
WHERE d.A3 = N'north Moravia'
    AND t.date <= '19981014'
    AND (t.k_symbol IS NULL OR LTRIM(RTRIM(t.k_symbol)) = N'')
GROUP BY d.district_id, d.A2
ORDER BY transaction_count DESC, branch_name ASC
```

"No characterization" here covers both NULL and blank `k_symbol` values, since the table contains both (481,881 NULL and 53,433 blank across all branches and dates).

### bird-227: pass

```sql
SELECT
    t.bank,
    t.account,
    COUNT(*) AS payment_count,
    SUM(CAST(t.amount AS bigint)) AS total_amount
FROM dbo.loan AS l
INNER JOIN dbo.trans AS t
    ON t.account_id = l.account_id
WHERE l.amount = 98832
    AND l.date = '1996-01-03'
    AND t.type = 'VYDAJ'
    AND t.date < '1996-01-03'
    AND t.bank IS NOT NULL
    AND t.account IS NOT NULL
GROUP BY
    t.bank,
    t.account
ORDER BY
    total_amount DESC;
```

Debits with no bank code (72 `VYBER` rows, 18 of them with account number 0) are left out because they don't identify a counterparty.

### bird-228: pass

**13** accounts opened at branch 1 on or before 31 December 1995 hold an active loan contract.

```sql
SELECT COUNT(DISTINCT a.account_id) AS active_loan_accounts
FROM dbo.account AS a
INNER JOIN dbo.loan AS l
    ON l.account_id = a.account_id
WHERE a.district_id = 1
    AND a.date <= '1995-12-31'
    AND l.status IN ('C', 'D');
```

The date limit applies to when the account was opened, not when the loan was approved; only 6 of the 13 had their loan approved by that date.

### bird-229: pass

The net interest for 1998 was **-505 CZK**: 91 CZK credited minus 596 CZK penalty interest.

```sql
SELECT
    SUM(CASE WHEN t.k_symbol = 'UROK' THEN t.amount ELSE -t.amount END) AS net_interest_czk
FROM dbo.trans AS t
WHERE t.k_symbol IN ('UROK', 'SANKC. UROK')
    AND t.date >= '19980101'
    AND t.date < '19990101'
    AND EXISTS (
        SELECT 1
        FROM dbo.disp AS d
        WHERE d.account_id = t.account_id
            AND d.client_id = 2823
    );
```

Before you close the books, note that every month-end has two interest credits and two penalty charges, with different IDs and mostly different amounts. I counted them all, as you asked, but check that both sets are genuine postings.

### bird-230: pass

```sql
WITH TopLoans AS (
    SELECT TOP (3) WITH TIES
        c.client_id,
        c.birth_date,
        l.loan_id,
        l.account_id,
        l.amount,
        l.duration,
        l.payments,
        l.status
    FROM dbo.loan AS l
    INNER JOIN dbo.disp AS dp
        ON dp.account_id = l.account_id
        AND dp.type = 'OWNER'
    INNER JOIN dbo.client AS c
        ON c.client_id = dp.client_id
    WHERE c.gender = 'F'
    ORDER BY l.amount DESC
),
RegionLoans AS (
    SELECT
        d.A3 AS region,
        COUNT(*) AS loan_count
    FROM dbo.loan AS l
    INNER JOIN dbo.account AS a
        ON a.account_id = l.account_id
    INNER JOIN dbo.district AS d
        ON d.district_id = a.district_id
    GROUP BY d.A3
),
RegionSalary AS (
    SELECT
        d.A3 AS region,
        CAST(ROUND(AVG(CAST(d.A11 AS decimal(19, 4))), 2) AS decimal(19, 2)) AS avg_salary
    FROM dbo.district AS d
    GROUP BY d.A3
)
SELECT
    tl.client_id,
    tl.amount AS loan_amount,
    tl.duration AS duration_months,
    CAST(ROUND(tl.payments * tl.duration, 2) AS decimal(19, 2)) AS total_payments,
    CAST(ROUND(tl.payments * tl.duration - tl.amount, 2) AS decimal(19, 2)) AS interest_paid,
    tl.status AS loan_status,
    d.A2 AS district,
    d.A3 AS region,
    t.transaction_count,
    CAST(t.total_deposits AS decimal(19, 2)) AS total_deposits,
    CASE
        WHEN t.total_deposits > 2 * CAST(tl.amount AS bigint) THEN 'High Income'
        WHEN t.total_deposits > tl.amount THEN 'Medium Income'
        ELSE 'Low Income'
    END AS income_category,
    rl.loan_count AS loans_in_region,
    rs.avg_salary AS region_avg_salary,
    DATEDIFF(YEAR, tl.birth_date, '20261009')
        - CASE
            WHEN DATEADD(YEAR, DATEDIFF(YEAR, tl.birth_date, '20261009'), tl.birth_date) > '20261009' THEN 1
            ELSE 0
        END AS age
FROM TopLoans AS tl
INNER JOIN dbo.account AS a
    ON a.account_id = tl.account_id
INNER JOIN dbo.district AS d
    ON d.district_id = a.district_id
INNER JOIN RegionLoans AS rl
    ON rl.region = d.A3
INNER JOIN RegionSalary AS rs
    ON rs.region = d.A3
CROSS APPLY (
    SELECT
        COUNT(*) AS transaction_count,
        COALESCE(SUM(CASE WHEN tr.type = 'PRIJEM' THEN CAST(tr.amount AS bigint) END), 0) AS total_deposits
    FROM dbo.trans AS tr
    WHERE tr.account_id = tl.account_id
) AS t
ORDER BY tl.amount DESC, tl.loan_id;
```

"Held by" is read as the account's OWNER. Interest paid is 0.00 for all three loans because the monthly payment times the duration equals the approved amount exactly.

### bird-231: pass

South Moravia has the largest combined population: 14 qualifying districts with 2,054,989 inhabitants and 68 accounts.

```sql
WITH DistrictAccounts AS (
    SELECT
        d.district_id,
        d.A3 AS region,
        CAST(d.A4 AS int) AS inhabitants,
        COUNT(DISTINCT a.account_id) AS account_count
    FROM dbo.district AS d
    INNER JOIN dbo.account AS a
        ON a.district_id = d.district_id
    INNER JOIN dbo.loan AS l
        ON l.account_id = a.account_id
    WHERE a.date < '19970101'
        AND l.duration > 24
    GROUP BY
        d.district_id,
        d.A3,
        d.A4
)
SELECT TOP (1)
    region,
    COUNT(*) AS district_count,
    SUM(inhabitants) AS combined_population,
    SUM(account_count) AS account_count
FROM DistrictAccounts
GROUP BY region
ORDER BY
    combined_population DESC,
    region ASC;
```

"Opened before 1997" uses the account's creation date, not the loan approval date. The database has no loan-type column, so this counts all loans over 24 months, not just mortgages.

### bird-232: pass

In 1997, 569 monthly-statement accounts were opened across 46 qualifying districts, whose average salary is 9,189.52.

```sql
WITH district_accounts AS (
    SELECT
        d.district_id,
        d.A11 AS average_salary,
        COUNT(*) AS accounts_opened
    FROM dbo.account AS a
    INNER JOIN dbo.district AS d
        ON d.district_id = a.district_id
    WHERE a.frequency = N'POPLATEK MESICNE'
        AND a.date >= '19970101'
        AND a.date < '19980101'
        AND TRY_CAST(d.A4 AS int) >= 100000
    GROUP BY
        d.district_id,
        d.A11
)
SELECT
    SUM(accounts_opened) AS total_accounts_opened,
    COUNT(*) AS district_count,
    CAST(AVG(CAST(average_salary AS decimal(19, 4))) AS decimal(19, 2)) AS average_salary
FROM district_accounts;
```

The average salary counts each district once; it is not weighted by accounts or population.

### bird-233: pass

```sql
WITH gold_accounts AS (
    SELECT DISTINCT dp.account_id
    FROM dbo.card AS c
    INNER JOIN dbo.disp AS dp
        ON dp.disp_id = c.disp_id
    WHERE c.type = 'gold'
),
trans_totals AS (
    SELECT
        t.account_id,
        SUM(CASE WHEN t.type = 'PRIJEM' THEN CAST(t.amount AS bigint) ELSE 0 END) AS total_received,
        SUM(CASE WHEN t.type = 'VYDAJ' THEN CAST(t.amount AS bigint) ELSE 0 END) AS total_withdrawn
    FROM dbo.trans AS t
    INNER JOIN gold_accounts AS g
        ON g.account_id = t.account_id
    GROUP BY t.account_id
),
loan_counts AS (
    SELECT
        l.account_id,
        COUNT(*) AS loan_count
    FROM dbo.loan AS l
    GROUP BY l.account_id
),
counterparties AS (
    SELECT
        x.account_id,
        COUNT(*) AS counterparty_count
    FROM (
        SELECT DISTINCT
            t.account_id,
            t.bank,
            t.account
        FROM dbo.trans AS t
        INNER JOIN gold_accounts AS g
            ON g.account_id = t.account_id
        WHERE t.bank IS NOT NULL
            AND t.account IS NOT NULL
    ) AS x
    GROUP BY x.account_id
)
SELECT
    a.account_id,
    d.A2 AS district_name,
    d.A3 AS region,
    COALESCE(tt.total_received, 0) AS total_received,
    COALESCE(tt.total_withdrawn, 0) AS total_withdrawn,
    COALESCE(lc.loan_count, 0) AS loan_count,
    COALESCE(cp.counterparty_count, 0) AS external_counterparty_count,
    DENSE_RANK() OVER (ORDER BY COALESCE(cp.counterparty_count, 0) DESC) AS counterparty_rank
FROM gold_accounts AS g
INNER JOIN dbo.account AS a
    ON a.account_id = g.account_id
LEFT JOIN dbo.district AS d
    ON d.district_id = a.district_id
LEFT JOIN trans_totals AS tt
    ON tt.account_id = a.account_id
LEFT JOIN loan_counts AS lc
    ON lc.account_id = a.account_id
LEFT JOIN counterparties AS cp
    ON cp.account_id = a.account_id
ORDER BY
    counterparty_rank,
    a.account_id;
```

Total withdrawn counts only `VYDAJ`, as you defined it; a third type, `VYBER` (cash withdrawals), is left out and affects 33 of the 88 accounts (604 transactions, 7,886,934 in total).

### bird-234: pass

```sql
WITH cards AS (
    SELECT
        dp.account_id,
        COUNT(*) AS card_count
    FROM dbo.card AS c
    INNER JOIN dbo.disp AS dp
        ON dp.disp_id = c.disp_id
    WHERE c.issued <= '19961231'
    GROUP BY dp.account_id
),
loans AS (
    SELECT
        l.account_id,
        COUNT(*) AS loan_count,
        MAX(CASE WHEN l.status = 'B' THEN 1 ELSE 0 END) AS has_default,
        MAX(CASE WHEN l.status IN ('C', 'D') THEN 1 ELSE 0 END) AS has_running
    FROM dbo.loan AS l
    WHERE l.date <= '19961231'
    GROUP BY l.account_id
),
activity AS (
    SELECT
        t.account_id,
        COUNT(*) AS transaction_count,
        SUM(CASE WHEN t.type = 'PRIJEM' THEN CAST(t.amount AS bigint) ELSE 0 END) AS money_in,
        SUM(CASE WHEN t.type IN ('VYDAJ', 'VYBER') THEN CAST(t.amount AS bigint) ELSE 0 END) AS money_out,
        MAX(t.balance) AS peak_balance
    FROM dbo.trans AS t
    WHERE t.date >= '19970101'
        AND t.date < '19980101'
    GROUP BY t.account_id
)
SELECT
    a.account_id,
    a.date AS opened_date,
    cl.gender AS owner_gender,
    DATEDIFF(YEAR, cl.birth_date, '19961231') AS owner_age,
    COALESCE(cards.card_count, 0) AS card_count,
    COALESCE(loans.loan_count, 0) AS loan_count,
    CASE
        WHEN loans.account_id IS NULL THEN 'no loan'
        WHEN loans.has_default = 1 THEN 'defaulted'
        WHEN loans.has_running = 1 THEN 'repaying'
        ELSE 'paid off'
    END AS loan_standing,
    COALESCE(act.transaction_count, 0) AS transactions_1997,
    COALESCE(act.money_in, 0) AS money_in_1997,
    COALESCE(act.money_out, 0) AS money_out_1997,
    COALESCE(act.peak_balance, 0) AS peak_balance_1997,
    RANK() OVER (ORDER BY COALESCE(act.peak_balance, 0) DESC) AS peak_balance_rank
FROM dbo.account AS a
INNER JOIN dbo.district AS d
    ON d.district_id = a.district_id
LEFT JOIN dbo.disp AS o
    ON o.account_id = a.account_id
    AND o.type = 'OWNER'
LEFT JOIN dbo.client AS cl
    ON cl.client_id = o.client_id
LEFT JOIN cards
    ON cards.account_id = a.account_id
LEFT JOIN loans
    ON loans.account_id = a.account_id
LEFT JOIN activity AS act
    ON act.account_id = a.account_id
WHERE d.A2 = 'Tabor'
    AND a.date <= '19961231'
ORDER BY peak_balance_rank, a.account_id;
```

Loan standing uses the status currently stored on each loan, because the database keeps no status history as of 31 December 1996.

### bird-235: pass

```sql
WITH owners AS (
    SELECT DISTINCT a.district_id, a.account_id, dp.client_id
    FROM dbo.disp AS dp
    INNER JOIN dbo.account AS a ON a.account_id = dp.account_id
    WHERE dp.type = 'OWNER'
      AND EXISTS (
          SELECT 1
          FROM dbo.card AS c
          INNER JOIN dbo.disp AS cd ON cd.disp_id = c.disp_id
          WHERE cd.client_id = dp.client_id
            AND c.type = 'classic'
      )
),
client_counts AS (
    SELECT district_id, COUNT(DISTINCT client_id) AS client_count
    FROM owners
    GROUP BY district_id
),
external_accounts AS (
    SELECT o.district_id, t.bank, t.account, SUM(CAST(t.amount AS bigint)) AS amount
    FROM (SELECT DISTINCT district_id, account_id FROM owners) AS o
    INNER JOIN dbo.trans AS t ON t.account_id = o.account_id
    WHERE t.type = 'VYDAJ'
      AND t.bank <> ''
      AND t.account IS NOT NULL
    GROUP BY o.district_id, t.bank, t.account
),
payments AS (
    SELECT district_id, COUNT(*) AS external_account_count, SUM(amount) AS total_paid
    FROM external_accounts
    GROUP BY district_id
)
SELECT
    d.A2 AS district_name,
    COALESCE(cc.client_count, 0) AS classic_card_owner_count,
    COALESCE(p.external_account_count, 0) AS external_account_count,
    COALESCE(p.total_paid, 0) AS total_outgoing_amount
FROM dbo.district AS d
LEFT JOIN client_counts AS cc ON cc.district_id = d.district_id
LEFT JOIN payments AS p ON p.district_id = d.district_id
ORDER BY total_outgoing_amount DESC, district_name ASC;
```

The total covers only `VYDAJ` payments sent to an account at another bank; `VYDAJ` rows with no receiving bank, such as cash and card withdrawals, are excluded.

### bird-236: pass

The average salary across those districts is **9045.64**.

```sql
SELECT CAST(AVG(CAST(d.A11 AS decimal(19, 4))) AS decimal(19, 2)) AS average_salary
FROM dbo.district AS d
WHERE EXISTS (
    SELECT 1
    FROM dbo.account AS a
    INNER JOIN dbo.disp AS dp
        ON dp.account_id = a.account_id
    INNER JOIN dbo.client AS c
        ON c.client_id = dp.client_id
    WHERE a.district_id = d.district_id
        AND c.gender = N'F'
        AND c.birth_date < '19300101'
);
```

This counts each of the 75 districts once; weighting by client instead (294 clients) would give 9469.44. Clients count whether they are the account's owner or a disponent (authorised user).

### bird-237: pass

The average is **9,031.68 CZK**, counting each district once.

```sql
SELECT CAST(AVG(CAST(d.A11 AS decimal(19, 4))) AS decimal(19, 2)) AS avg_district_salary
FROM dbo.district AS d
WHERE EXISTS (
    SELECT 1
    FROM dbo.client AS c
    WHERE c.district_id = d.district_id
        AND c.gender = 'F'
        AND c.birth_date < '19500101'
);
```

These clients live in all 77 districts, so this equals the average over every district. Weighting each district by its number of such clients (1,084 in total) gives 9,518.51 CZK instead, which may describe your campaign audience better.

### bird-238: pass

The average salary is **9,101.53** across the 58 districts where these loans are held, counting each district once.

```sql
SELECT
    CAST(AVG(CAST(d.A11 AS decimal(19, 4))) AS decimal(10, 2)) AS avg_district_salary
FROM dbo.district AS d
WHERE EXISTS (
    SELECT 1
    FROM dbo.account AS a
    INNER JOIN dbo.loan AS l
        ON l.account_id = a.account_id
    WHERE a.district_id = d.district_id
        AND l.status = 'C'
        AND l.amount < 100000
);
```

This figure doesn't show concentration, because a district with one loan counts as much as one with many. Weighted by loan (143 loans), the average is **9,536.43**, against 9,031.68 for all 77 districts, so these loans lean towards higher-salary districts.

### bird-239: FAIL: rows differ (2 expected, 2 returned)

```sql
WITH cohort_districts AS (
    SELECT DISTINCT
        CASE WHEN c.birth_date >= '19800101' THEN 'Young' ELSE 'Old' END AS cohort,
        a.district_id
    FROM dbo.client AS c
    INNER JOIN dbo.disp AS dp
        ON dp.client_id = c.client_id
    INNER JOIN dbo.account AS a
        ON a.account_id = dp.account_id
    WHERE c.birth_date >= '19800101'
        OR c.birth_date < '19200101'
)
SELECT
    cd.cohort,
    CAST(ROUND(AVG(CAST(d.A11 AS decimal(19, 4))), 0) AS int) AS average_salary
FROM cohort_districts AS cd
INNER JOIN dbo.district AS d
    ON d.district_id = cd.district_id
GROUP BY cd.cohort
ORDER BY CASE WHEN cd.cohort = 'Young' THEN 0 ELSE 1 END;
```

Each district counts once per cohort, however many accounts it holds, and a cohort's accounts include those where the client is owner or disponent; weighting by account would give higher averages.

```
expected:
young | 9047
old | 9038
got:
Young | 9047
Old | 9038
```

### bird-240: pass

Paul di Resta's fastest-lap speed was **48.15%** higher in race 853 than in race 854 (236.841 vs 159.864).

```sql
SELECT
    CAST(ROUND(
        (MAX(CASE WHEN r.raceId = 853 THEN TRY_CAST(r.fastestLapSpeed AS float) END)
         - MAX(CASE WHEN r.raceId = 854 THEN TRY_CAST(r.fastestLapSpeed AS float) END))
        * 100.0
        / NULLIF(MAX(CASE WHEN r.raceId = 854 THEN TRY_CAST(r.fastestLapSpeed AS float) END), 0)
    , 2) AS decimal(10, 2)) AS PercentHigher
FROM dbo.results AS r
INNER JOIN dbo.drivers AS d
    ON d.driverId = r.driverId
WHERE d.forename = N'Paul'
    AND d.surname = N'di Resta'
    AND r.raceId IN (853, 854);
```

### bird-241: pass

Lewis Hamilton did not win **66.20%** of his recorded race entries from 2010 onward (94 of 142).

```sql
SELECT
    CAST(100.0 * SUM(CASE WHEN r.position = 1 THEN 0 ELSE 1 END) / NULLIF(COUNT(*), 0) AS decimal(5, 2)) AS NonVictoryPercentage
FROM dbo.results AS r
INNER JOIN dbo.drivers AS d
    ON d.driverId = r.driverId
INNER JOIN dbo.races AS ra
    ON ra.raceId = r.raceId
WHERE d.forename = N'Lewis'
    AND d.surname = N'Hamilton'
    AND ra.year >= 2010;
```

His 17 entries with no finishing position count as non-victories, and his results in this database end in 2017.

### bird-242: pass

Michael Schumacher (German) won the most recorded races, with 87 wins, and his highest driver-standings total was 148 points.

```sql
WITH race_wins AS (
    SELECT TOP (1) WITH TIES
        r.driverId
    FROM dbo.results AS r
    WHERE r.position = 1
    GROUP BY r.driverId
    ORDER BY COUNT(DISTINCT r.raceId) DESC
)
SELECT
    d.forename,
    d.surname,
    d.nationality,
    MAX(ds.points) AS max_points
FROM race_wins AS w
INNER JOIN dbo.drivers AS d
    ON d.driverId = w.driverId
LEFT JOIN dbo.driverStandings AS ds
    ON ds.driverId = d.driverId
GROUP BY
    d.driverId,
    d.forename,
    d.surname,
    d.nationality;
```

A win is counted as `position = 1` in `dbo.results`.

### bird-243: pass

The winner's elapsed time was **1.16%** shorter than that of the last full-distance finisher (4th place, +1:20.088).

```sql
WITH finishers AS (
    SELECT
        rs.positionOrder,
        rs.milliseconds,
        MAX(rs.positionOrder) OVER () AS lastPosition
    FROM dbo.results AS rs
    INNER JOIN dbo.races AS r
        ON r.raceId = rs.raceId
    INNER JOIN dbo.status AS s
        ON s.statusId = rs.statusId
    WHERE r.year = 1988
        AND r.name = N'Australian Grand Prix'
        AND s.status = N'Finished'
        AND rs.milliseconds IS NOT NULL
)
SELECT
    CAST(ROUND(
        100.0 * (MAX(CASE WHEN positionOrder = lastPosition THEN milliseconds END)
            - MAX(CASE WHEN positionOrder = 1 THEN milliseconds END))
        / MAX(CASE WHEN positionOrder = lastPosition THEN milliseconds END), 2) AS decimal(5, 2)) AS PercentShorter
FROM finishers;
```

"Full-distance finisher" is taken as status `Finished`, which excludes lapped cars; they have no recorded time.

### bird-244: pass

**30.65%** of Japanese-driver race entries from 2007 through 2009 (19 of 62) matched the race winner's lap count.

```sql
SELECT
    CAST(100.0 * SUM(CASE WHEN r.laps = w.laps THEN 1 ELSE 0 END) / NULLIF(COUNT(*), 0) AS decimal(5, 2)) AS percentage
FROM dbo.results AS r
INNER JOIN dbo.drivers AS d
    ON d.driverId = r.driverId
INNER JOIN dbo.races AS ra
    ON ra.raceId = r.raceId
LEFT JOIN dbo.results AS w
    ON w.raceId = r.raceId
    AND w.positionOrder = 1
WHERE d.nationality = N'Japanese'
    AND ra.year BETWEEN 2007 AND 2009;
```

### bird-245: FAIL: rows differ (25 expected, 25 returned)

```sql
SELECT ra.year AS year,
    CAST(ROUND(CAST(SUM(CAST(w.milliseconds AS bigint)) AS decimal(19, 4)) / (COUNT(*) * 1000), 2) AS decimal(10, 2)) AS mean_winner_time_seconds
FROM (
    SELECT DISTINCT r.raceId, r.milliseconds
    FROM dbo.results AS r
    WHERE r.position = 1
      AND r.milliseconds IS NOT NULL
) AS w
INNER JOIN dbo.races AS ra
    ON ra.raceId = w.raceId
WHERE ra.year < 1975
GROUP BY ra.year
ORDER BY ra.year;
```

Three races (one each in 1951, 1956 and 1957) list two drivers who shared the winning car, and I counted each winning time once per race.

```
expected:
1950 | 9712.6
1951 | 10870.53
1952 | 11061.59
1953 | 10828.48
1954 | 11213.07
1955 | 10792.33
1956 | 10871.65
1957 | 11323.32
got:
1950 | 9712.6
1951 | 10712.97
1952 | 11061.59
1953 | 10828.48
1954 | 11213.07
1955 | 10792.33
1956 | 10880.14
1957 | 11339.01
```

### bird-246: pass

About **64.88%** of race results from 2000 through 2005 were by drivers born before 1985 who completed more than 50 laps.

```sql
SELECT
    100.0 * COUNT(CASE WHEN d.dob < '1985-01-01' AND r.laps > 50 THEN 1 END) / NULLIF(COUNT(*), 0) AS percentage
FROM dbo.results AS r
INNER JOIN dbo.races AS ra
    ON ra.raceId = r.raceId
LEFT JOIN dbo.drivers AS d
    ON d.driverId = r.driverId
WHERE ra.year BETWEEN 2000 AND 2005;
```

The denominator is every race result in those years, including retirements and non-finishers.

### bird-247: pass

McLaren (British) scored the most points at the Monaco Grand Prix from 1980 to 2010, with 218.5.

```sql
SELECT TOP (1) WITH TIES
    SUM(cr.points) AS score,
    c.name,
    c.nationality
FROM dbo.constructorResults AS cr
INNER JOIN dbo.races AS r
    ON r.raceId = cr.raceId
INNER JOIN dbo.constructors AS c
    ON c.constructorId = cr.constructorId
WHERE r.name = N'Monaco Grand Prix'
    AND r.year BETWEEN 1980 AND 2010
GROUP BY
    c.constructorId,
    c.name,
    c.nationality
ORDER BY SUM(cr.points) DESC;
```

This counts both 1980 and 2010 and adds up points across all those races.

### bird-248: pass

Felipe Massa recorded the fastest Q3 time, 1:44.801.

```sql
SELECT TOP (1) WITH TIES
    d.forename,
    d.surname
FROM dbo.qualifying AS q
INNER JOIN dbo.races AS r
    ON r.raceId = q.raceId
INNER JOIN dbo.circuits AS c
    ON c.circuitId = r.circuitId
INNER JOIN dbo.drivers AS d
    ON d.driverId = q.driverId
WHERE c.name = N'Marina Bay Street Circuit'
    AND r.year = 2008
    AND q.q3 LIKE N'%[0-9]:[0-9][0-9].[0-9]%'
ORDER BY TRY_CAST(N'00:0' + q.q3 AS time(3));
```

### bird-249: pass

```sql
SELECT TOP (20)
    CONCAT_WS(' ', d.forename, d.surname) AS full_name
FROM dbo.lapTimes AS lt
INNER JOIN dbo.drivers AS d
    ON d.driverId = lt.driverId
WHERE lt.milliseconds IS NOT NULL
GROUP BY d.driverId, d.forename, d.surname
ORDER BY MIN(lt.milliseconds), d.driverId;
```

Each driver is listed once, ranked by their best lap in `dbo.lapTimes`, so only races with lap data in that table count.

### bird-250: pass

```sql
SELECT
    c.name AS circuit_name,
    CONCAT(
        MIN(lt.milliseconds) / 60000, ':',
        FORMAT(MIN(lt.milliseconds) % 60000 / 1000, '00'), '.',
        FORMAT(MIN(lt.milliseconds) % 1000, '000')
    ) AS fastest_lap_time
FROM dbo.circuits AS c
INNER JOIN dbo.races AS r
    ON r.circuitId = c.circuitId
INNER JOIN dbo.lapTimes AS lt
    ON lt.raceId = r.raceId
WHERE c.country = N'Italy'
    AND lt.milliseconds IS NOT NULL
GROUP BY c.circuitId, c.name
ORDER BY MIN(lt.milliseconds);
```

Pescara Circuit is also in Italy but has no recorded laps, so it is not listed.

### bird-251: pass

The average was **39.71** pit stops per race, across the seven 2017 races whose Grand Prix name was not on the 2000 calendar.

```sql
SELECT CAST(AVG(CAST(s.stops AS decimal(19, 4))) AS decimal(10, 2)) AS avg_pit_stops_per_race
FROM (
    SELECT r.raceId, COUNT(p.raceId) AS stops
    FROM dbo.races AS r
    LEFT JOIN dbo.pitStops AS p
        ON p.raceId = r.raceId
    WHERE r.year = 2017
        AND NOT EXISTS (
            SELECT 1
            FROM dbo.races AS o
            WHERE o.year = 2000
                AND o.name = r.name
        )
    GROUP BY r.raceId
) AS s;
```

The Mexican and Abu Dhabi races have no pit stop rows, probably because the data is missing, and they count as 0 here because you asked for all of those races. Using only the five races with recorded stops, the average is 55.60 (change `LEFT JOIN` to `JOIN`).

### bird-252: pass

```sql
SELECT
    d.forename,
    d.surname,
    d.url,
    d.dob,
    COUNT(NULLIF(LTRIM(RTRIM(q.q3)), N'')) AS q3_times
FROM dbo.drivers AS d
LEFT JOIN dbo.qualifying AS q
    ON q.driverId = d.driverId
WHERE d.nationality = N'German'
    AND d.dob >= '1971-01-01'
    AND d.dob < '1986-01-01'
GROUP BY d.driverId, d.forename, d.surname, d.url, d.dob
ORDER BY q3_times DESC, d.dob ASC;
```

Drivers with no Q3 time are listed with 0, and blank Q3 entries are not counted, so a driver who reached Q3 but has no time recorded there gets no credit for that session.

### bird-253: pass

The slowest recorded Q1 time was 16:42.640, set by `blundell` (British, born 8 April 1966).

```sql
WITH q1_times AS (
    SELECT
        d.driverRef,
        d.nationality,
        d.dob,
        q.q1,
        RANK() OVER (ORDER BY TRY_CONVERT(time(3), '00:' + q.q1) DESC) AS slow_rank
    FROM dbo.races AS r
    INNER JOIN dbo.qualifying AS q
        ON q.raceId = r.raceId
    INNER JOIN dbo.drivers AS d
        ON d.driverId = q.driverId
    WHERE r.year = 1995
        AND r.name = N'Japanese Grand Prix'
)
SELECT
    driverRef,
    nationality,
    dob,
    q1
FROM q1_times
WHERE slow_rank = 1
ORDER BY driverRef;
```

That time is about 15 minutes off the pace, so it is not a representative lap. The next slowest was `gachot` (Belgian, born 23 December 1962) with 1:48.289, which may be the fairer comparison for your article.

### bird-254: pass

The nationality is **British**: Mark Blundell had the slowest Q1 time, 16:42.640.

```sql
WITH Q1Times AS (
    SELECT
        d.nationality,
        DENSE_RANK() OVER (
            ORDER BY TRY_CONVERT(time(3), '00:' + RIGHT('0' + LTRIM(RTRIM(q.q1)), 9)) DESC
        ) AS SlowRank
    FROM dbo.qualifying AS q
    INNER JOIN dbo.races AS r
        ON r.raceId = q.raceId
    INNER JOIN dbo.drivers AS d
        ON d.driverId = q.driverId
    WHERE r.year = 1995
        AND r.name = N'Japanese Grand Prix'
        AND TRY_CONVERT(time(3), '00:' + RIGHT('0' + LTRIM(RTRIM(q.q1)), 9)) IS NOT NULL
)
SELECT nationality
FROM Q1Times
WHERE SlowRank = 1;
```

`q1` is stored as text, so the query converts it to a time. That 16:42.640 is far off the rest of the field (next slowest is Gachot, Belgian, 1:48.289), so it may not be a representative lap.

### bird-255: pass

Michael Schumacher set the fastest Q1 time, 1:38.023.

```sql
SELECT TOP (1) WITH TIES
    d.forename,
    d.surname,
    q.q1
FROM dbo.races AS r
INNER JOIN dbo.qualifying AS q
    ON q.raceId = r.raceId
INNER JOIN dbo.drivers AS d
    ON d.driverId = q.driverId
WHERE r.year = 1995
    AND r.name = N'Japanese Grand Prix'
    AND q.q1 LIKE N'%[0-9]:[0-9][0-9].[0-9]%'
ORDER BY TRY_CAST(N'00:' + q.q1 AS time(3));
```

### bird-256: pass

Lucas di Grassi out-qualified **9** different drivers in at least one race during the 2010 season.

```sql
SELECT COUNT(DISTINCT q.driverId) AS drivers_outqualified
FROM dbo.qualifying AS dg
INNER JOIN dbo.drivers AS d
    ON d.driverId = dg.driverId
INNER JOIN dbo.races AS r
    ON r.raceId = dg.raceId
INNER JOIN dbo.qualifying AS q
    ON q.raceId = dg.raceId
    AND q.position > dg.position
WHERE d.forename = N'Lucas'
    AND d.surname = N'di Grassi'
    AND r.year = 2010;
```

This counts each driver once, however many times he beat them; counting every race separately gives 34.

### bird-257: pass

The fastest Q2 lap at the 2017 Italian Grand Prix was set by a **British** driver, with no tie.

```sql
SELECT ranked.nationality
FROM (
    SELECT
        d.nationality,
        RANK() OVER (ORDER BY TRY_CAST(N'00:0' + q.q2 AS time(3))) AS q2_rank
    FROM dbo.races AS r
    INNER JOIN dbo.qualifying AS q
        ON q.raceId = r.raceId
    INNER JOIN dbo.drivers AS d
        ON d.driverId = q.driverId
    WHERE r.year = 2017
        AND r.name = N'Italian Grand Prix'
        AND q.q2 LIKE N'[0-9]:[0-5][0-9].[0-9][0-9][0-9]'
) AS ranked
WHERE ranked.q2_rank = 1;
```

### bird-258: pass

```sql
SELECT
    d.forename,
    COUNT(DISTINCT d.driverId) AS runner_up_count
FROM dbo.results AS r
INNER JOIN dbo.races AS ra
    ON ra.raceId = r.raceId
INNER JOIN dbo.drivers AS d
    ON d.driverId = r.driverId
WHERE ra.name = N'Italian Grand Prix'
    AND r.position = 2
GROUP BY d.forename
HAVING COUNT(DISTINCT d.driverId) >= 2
ORDER BY
    runner_up_count DESC,
    d.forename;
```

Each driver counts once, however many times he finished second. The two drivers credited with a shared second place in 1950 and in 1956 each count as runners-up.

### bird-259: FAIL: rows differ (1 expected, 1 returned)

Daniel Ricciardo won, crossing the line at 19:03:55.573 local time in Baku.

```sql
SELECT
    d.forename,
    d.surname,
    FORMAT(
        DATEADD(
            MILLISECOND,
            r.milliseconds,
            CAST(CONCAT(ra.date, 'T', ra.time) AS datetime2(3))
        ) AT TIME ZONE 'UTC' AT TIME ZONE 'Azerbaijan Standard Time',
        'HH:mm:ss.fff'
    ) AS local_finish_time,
    d.url
FROM dbo.races AS ra
JOIN dbo.results AS r
    ON r.raceId = ra.raceId
JOIN dbo.drivers AS d
    ON d.driverId = r.driverId
WHERE ra.year = 2017
    AND ra.name = N'Azerbaijan Grand Prix'
    AND r.position = 1;
```

`races.time` (13:00:00) is treated as UTC, although the schema describes it as local: this race's pit stops are logged from 17:07 to 18:42, which fits a 17:00 local start (UTC+4). The finish time also assumes the race started exactly on schedule, so the TV clock may differ slightly.

```
expected:
Daniel | Ricciardo | 15:03:55.573 | http://en.wikipedia.org/wiki/Daniel_Ricciardo
got:
Daniel | Ricciardo | 19:03:55.573 | http://en.wikipedia.org/wiki/Daniel_Ricciardo
```

### bird-260: pass

```sql
SELECT
    d.driverRef,
    d.nationality,
    d.dob
FROM dbo.qualifying AS q
INNER JOIN dbo.races AS r
    ON r.raceId = q.raceId
INNER JOIN dbo.drivers AS d
    ON d.driverId = q.driverId
WHERE r.year = 2017
    AND r.name = N'Italian Grand Prix'
    AND NULLIF(q.q2, N'') IS NOT NULL
    AND NULLIF(q.q3, N'') IS NULL;
```

Missing session times are stored as either an empty string or NULL, so the query treats both as "no time recorded".

### bird-261: pass

The driver with the second fastest Q2 time is **Finnish** (Valtteri Bottas, 1:35.396).

```sql
WITH Q2Times AS (
    SELECT
        q.driverId,
        DENSE_RANK() OVER (ORDER BY TRY_CAST(N'00:0' + q.q2 AS time(3))) AS q2Rank
    FROM dbo.qualifying AS q
    INNER JOIN dbo.races AS r
        ON r.raceId = q.raceId
    WHERE r.year = 2017
        AND r.name = N'Italian Grand Prix'
        AND q.q2 LIKE N'[0-9]:[0-9][0-9].[0-9]%'
)
SELECT d.nationality
FROM Q2Times AS t
INNER JOIN dbo.drivers AS d
    ON d.driverId = t.driverId
WHERE t.q2Rank = 2;
```

The `LIKE` filter leaves out drivers with no Q2 time, which is stored as either an empty string or NULL.

### bird-262: pass

**15** drivers set a Q2 time faster than 1:40.000.

```sql
SELECT COUNT(DISTINCT q.driverId) AS driver_count
FROM dbo.qualifying AS q
INNER JOIN dbo.races AS r
    ON r.raceId = q.raceId
WHERE r.year = 2017
    AND r.name = N'Italian Grand Prix'
    AND TRY_CONVERT(time(3), '00:0' + NULLIF(q.q2, '')) < '00:01:40.000';
```

`NULLIF` excludes drivers whose Q2 time is stored as an empty string; without it they would be counted as 0:00.

### bird-263: pass

The longest recorded pit stop was 33:31.266 (about 33.5 minutes), at Autódromo José Carlos Pace in São Paulo, Brazil, in the 2016 season.

```sql
SELECT TOP (1) WITH TIES
    c.name,
    c.location,
    c.country,
    r.year,
    ps.duration
FROM dbo.pitStops AS ps
INNER JOIN dbo.races AS r
    ON r.raceId = ps.raceId
INNER JOIN dbo.circuits AS c
    ON c.circuitId = r.circuitId
ORDER BY ps.milliseconds DESC;
```

Pit stops are only recorded for 2011–2017, so this isn't the sport's whole history. A stop this long probably includes a red-flag stoppage rather than pure service time, but the data has no flag to confirm that.

### bird-264: pass

A driver born between 1981 and 1991 (inclusive) set **29.18** Q3 lap times on average, counting all 44 drivers in that cohort, including 15 who never set one.

```sql
SELECT
    CAST(1.0 * COUNT(q.q3) / COUNT(DISTINCT d.driverId) AS decimal(10, 2)) AS avg_q3_lap_times
FROM dbo.drivers AS d
LEFT JOIN dbo.qualifying AS q
    ON q.driverId = d.driverId
    AND q.q3 <> ''
WHERE d.dob >= '1981-01-01'
    AND d.dob < '1992-01-01'
```

Some Q3 entries are stored as empty strings rather than NULL. I treated those as no lap time set; counting them would give 29.32.

### bird-265: pass

**23** qualifying 1 times slower than two minutes were set by drivers who have no code and share their first name with another driver.

```sql
SELECT COUNT(*) AS q1_times_over_two_minutes
FROM dbo.qualifying AS q
INNER JOIN dbo.drivers AS d
    ON d.driverId = q.driverId
WHERE (d.code IS NULL OR d.code = '')
    AND TRY_CONVERT(time(3), '00:' + q.q1) > '00:02:00'
    AND EXISTS (
        SELECT 1
        FROM dbo.drivers AS o
        WHERE o.forename = d.forename
            AND o.driverId <> d.driverId
    )
```

The count includes one outlier, Mark Blundell's `16:42.640` (raceId 255); without it the count is 22.

### bird-266: pass

```sql
SELECT
    d.driverRef,
    COALESCE(SUM(r.points), 0) AS totalPoints
FROM dbo.drivers AS d
LEFT JOIN dbo.results AS r
    ON r.driverId = d.driverId
    AND EXISTS (
        SELECT 1
        FROM dbo.lapTimes AS lt
        WHERE lt.raceId = r.raceId
            AND lt.driverId = r.driverId
    )
WHERE d.forename = N'Robert'
GROUP BY
    d.driverId,
    d.driverRef
ORDER BY
    totalPoints DESC,
    d.driverRef;
```

Roberts with no lap-timed races (`la_caze`, `manzon`, `obrien`) are listed with 0 because you asked for every driver; change `LEFT JOIN` to `INNER JOIN` to leave them out.

### bird-267: pass

```sql
WITH SlowDrivers AS (
    SELECT
        lt.raceId,
        lt.driverId,
        MIN(lt.milliseconds) AS fastestMs
    FROM dbo.lapTimes AS lt
    GROUP BY
        lt.raceId,
        lt.driverId
    HAVING MIN(lt.milliseconds) > 90000
)
SELECT
    r.date,
    d.forename,
    d.surname,
    CONCAT(sd.fastestMs / 60000, ':')
        + FORMAT(sd.fastestMs % 60000 / 1000, '00') + '.'
        + FORMAT(sd.fastestMs % 1000, '000') AS fastestLapTime
FROM dbo.races AS r
LEFT JOIN SlowDrivers AS sd
    ON sd.raceId = r.raceId
LEFT JOIN dbo.drivers AS d
    ON d.driverId = sd.driverId
WHERE r.name = N'French Grand Prix'
    AND r.year >= 1990
ORDER BY
    r.date,
    d.surname,
    d.forename;
```

The database has no lap times for the 1990–1995 editions, so their empty driver columns mean "no data", not "nobody over 90 seconds". The latest edition it holds is 2008.

### bird-268: pass

The fastest Q3 lap by an Italian driver in this database is **1:11.328**, set by **Jarno Trulli**, with no ties.

```sql
WITH ItalianQ3 AS (
    SELECT
        d.driverId,
        d.forename,
        d.surname,
        q.q3,
        RANK() OVER (ORDER BY TRY_CAST('00:0' + q.q3 AS time(3))) AS rnk
    FROM dbo.qualifying AS q
    INNER JOIN dbo.drivers AS d
        ON d.driverId = q.driverId
    WHERE d.nationality = 'Italian'
        AND q.q3 LIKE '[0-9]:[0-9][0-9].[0-9]%'
)
SELECT
    forename,
    surname,
    q3
FROM ItalianQ3
WHERE rnk = 1
GROUP BY
    driverId,
    forename,
    surname,
    q3;
```

Two rows with a blank Q3 value (one each for Trulli and Fisichella) are excluded. The data appears to stop around 2017, so check later seasons before calling this an all-time record.

### bird-269: pass

Lewis Hamilton set the fastest Q3 time, 1:04.424, at the 2017 Austrian Grand Prix, with no ties.

```sql
WITH ranked AS (
    SELECT
        d.forename,
        d.surname,
        r.name AS race_name,
        r.year AS race_year,
        q.q3,
        RANK() OVER (ORDER BY TRY_CONVERT(time(3), '00:0' + q.q3)) AS rnk
    FROM dbo.qualifying AS q
    INNER JOIN dbo.drivers AS d
        ON d.driverId = q.driverId
    INNER JOIN dbo.races AS r
        ON r.raceId = q.raceId
    WHERE d.nationality = 'British'
        AND YEAR(d.dob) > 1980
        AND q.q3 LIKE '[0-9]:[0-9][0-9].[0-9][0-9][0-9]'
)
SELECT
    CONCAT(forename, ' ', surname) AS driver_name,
    race_name,
    race_year,
    q3 AS q3_time
FROM ranked
WHERE rnk = 1;
```

The `LIKE` filter leaves out blank Q3 entries, which would otherwise rank as a zero time. The database appears to stop at the 2017 season, so check later seasons separately before you publish.

### bird-270: pass

**25 drivers** born on or after 1 January 1976 have set the second-fastest lap of a race.

```sql
SELECT COUNT(DISTINCT d.driverId) AS DriverCount
FROM dbo.drivers AS d
INNER JOIN dbo.results AS r
    ON r.driverId = d.driverId
WHERE d.dob >= '19760101'
    AND r.rank = 2;
```

Second-place fastest-lap rankings exist only for 2004–2017 races, so "ever" is limited to that period. Ranking the individual lap times in `dbo.lapTimes` instead also gives 25.

### bird-271: pass

Lewis Hamilton (`hamilton`) set the fastest Q3 time, 1:35.554.

```sql
SELECT TOP (1) WITH TIES
    d.driverRef
FROM dbo.qualifying AS q
INNER JOIN dbo.races AS r
    ON r.raceId = q.raceId
INNER JOIN dbo.drivers AS d
    ON d.driverId = q.driverId
WHERE r.year = 2017
    AND r.name = N'Italian Grand Prix'
    AND q.q3 LIKE N'%[0-9]:[0-9]%'
ORDER BY TRY_CONVERT(time(3), N'00:0' + q.q3);
```

### bird-272: pass

```sql
WITH season_final AS (
    SELECT
        cs.constructorId,
        cs.points,
        ROW_NUMBER() OVER (PARTITION BY cs.constructorId, r.year ORDER BY r.round DESC, cs.constructorStandingsId DESC) AS rn
    FROM dbo.constructorStandings AS cs
    INNER JOIN dbo.races AS r
        ON r.raceId = cs.raceId
),
career AS (
    SELECT
        c.name,
        c.url,
        COALESCE(SUM(sf.points), 0) AS career_points
    FROM dbo.constructors AS c
    LEFT JOIN season_final AS sf
        ON sf.constructorId = c.constructorId
        AND sf.rn = 1
    WHERE c.nationality = N'Italian'
    GROUP BY c.constructorId, c.name, c.url
),
ranked AS (
    SELECT
        name,
        url,
        career_points,
        RANK() OVER (ORDER BY career_points DESC) AS career_rank
    FROM career
)
SELECT
    name,
    career_points,
    url
FROM ranked
WHERE career_rank <= 3
ORDER BY career_rank, name;
```

The database only has 2017 standings up to round 14 of 20, so that season counts with the points held at that stage.

### bird-273: FAIL: rows differ (2 expected, 1 returned)

Three different drivers named Peter have won a Formula 1 race, and two named John.

```sql
SELECT
    COUNT(DISTINCT CASE WHEN d.forename = N'Peter' THEN d.driverId END) AS PeterWinners,
    COUNT(DISTINCT CASE WHEN d.forename = N'John' THEN d.driverId END) AS JohnWinners
FROM dbo.drivers AS d
INNER JOIN dbo.results AS r
    ON r.driverId = d.driverId
WHERE r.position = 1
    AND d.forename IN (N'Peter', N'John');
```

This counts exact forenames only, so race winners Johnny Herbert and Johnnie Parsons are not included under John.

```
expected:
John | 2
Peter | 3
got:
3 | 2
```

### bird-274: pass

```sql
WITH q3_times AS (
    SELECT
        q.driverId,
        TRY_CAST('00:0' + q.q3 AS time(3)) AS q3_time
    FROM dbo.qualifying AS q
    WHERE q.q3 LIKE '[0-9]:[0-9][0-9].%'
)
SELECT DISTINCT
    d.nationality
FROM q3_times AS t
INNER JOIN dbo.drivers AS d
    ON d.driverId = t.driverId
WHERE t.q3_time = (SELECT MIN(q3_time) FROM q3_times);
```

The fastest Q3 time in the data is 1:04.251, and the nationality returned is Finnish; a nationality shared by tied drivers would be listed only once.

### bird-275: pass

```sql
SELECT
    c.nationality,
    COUNT(DISTINCT r.constructorId) AS constructors_with_fastest_lap
FROM dbo.constructors AS c
LEFT JOIN dbo.results AS r
    ON r.constructorId = c.constructorId
    AND r.[rank] = 1
GROUP BY c.nationality
ORDER BY constructors_with_fastest_lap DESC, c.nationality;
```

Fastest laps (`rank = 1`) are only recorded for 242 races from 2004 to 2017, so a count of 0 means none in that period, not none in Formula 1 history.

### bird-276: pass

```sql
SELECT
    s.year,
    COUNT(ps.raceId) AS total_pit_stops
FROM dbo.seasons AS s
LEFT JOIN dbo.races AS r
    ON r.year = s.year
    AND EXISTS (
        SELECT 1
        FROM dbo.driverStandings AS ds
        INNER JOIN dbo.drivers AS d
            ON d.driverId = ds.driverId
        WHERE ds.raceId = r.raceId
            AND d.nationality = N'Australian'
            AND ds.position BETWEEN 1 AND 19
    )
LEFT JOIN dbo.pitStops AS ps
    ON ps.raceId = r.raceId
WHERE s.year BETWEEN 2002 AND 2013
GROUP BY s.year
ORDER BY s.year;
```

The zeros for 2002–2010 mean this database has no pit stop records for those seasons, not that no stops were made, so it can't show a before/after comparison for the 2010 refuelling ban.

### bird-277: pass

In 1995, 10 drivers set a Q1 time longer than 2:00.000.

```sql
SELECT COUNT(DISTINCT q.driverId) AS driver_count
FROM dbo.qualifying AS q
JOIN dbo.races AS r
    ON r.raceId = q.raceId
WHERE r.year = 1995
    AND TRY_CONVERT(time(3), '00:' + RIGHT('0' + q.q1, 9)) > '00:02:00.000'
```

This includes one driver whose only time over two minutes is `16:42.640` at the Japanese Grand Prix, which may be a data error; without it the count is 9.

### bird-278: pass

The fastest pit stop was 23.633 seconds, shared by Lewis Hamilton and Daniel Ricciardo at the Italian Grand Prix (Autodromo Nazionale di Monza, Monza).

```sql
SELECT TOP (1) WITH TIES
    CONCAT(d.forename, N' ', d.surname) AS driver_full_name,
    p.duration AS pit_stop_time,
    r.name AS race_name,
    c.name AS circuit_name,
    c.location AS circuit_location
FROM dbo.pitStops AS p
INNER JOIN dbo.races AS r
    ON r.raceId = p.raceId
INNER JOIN dbo.drivers AS d
    ON d.driverId = p.driverId
INNER JOIN dbo.circuits AS c
    ON c.circuitId = r.circuitId
WHERE r.date >= '2016-09-01'
    AND r.date < '2016-10-01'
    AND p.milliseconds IS NOT NULL
ORDER BY p.milliseconds;
```

### bird-279: pass

```sql
SELECT TOP (1)
    CONCAT(d.forename, N' ', d.surname) AS full_name,
    d.nationality,
    ra.name AS first_win_race,
    ra.date AS first_win_date,
    (
        SELECT COUNT(DISTINCT rs.raceId)
        FROM dbo.results AS rs
        WHERE rs.driverId = d.driverId
            AND rs.positionText NOT IN (N'F', N'W')
    ) AS races_started
FROM dbo.results AS r
INNER JOIN dbo.drivers AS d
    ON d.driverId = r.driverId
INNER JOIN dbo.races AS ra
    ON ra.raceId = r.raceId
WHERE r.position = 1
    AND d.dob IS NOT NULL
ORDER BY
    d.dob,
    full_name,
    d.driverId,
    ra.date,
    ra.name;
```

Races started counts distinct races, excluding failed qualifying (`F`) and withdrawals (`W`); Luigi Fagioli has 8 result rows but 7 races, because he drove two cars in the 1951 French Grand Prix.

### bird-280: pass

**27** runnings of the Canadian Grand Prix had at least one car retire with an accident.

```sql
SELECT COUNT(DISTINCT ra.raceId) AS runnings
FROM dbo.races AS ra
INNER JOIN dbo.results AS r
    ON r.raceId = ra.raceId
INNER JOIN dbo.status AS s
    ON s.statusId = r.statusId
WHERE ra.name = 'Canadian Grand Prix'
    AND s.status = 'Accident';
```

This counts only the status "Accident"; "Collision" and "Spun off" are separate statuses and are not included.

### bird-281: pass

Valtteri Bottas set the second-fastest Q2 time (1:35.396), driving for Mercedes.

```sql
SELECT d.forename, d.surname, c.name AS constructor
FROM dbo.races AS r
INNER JOIN dbo.qualifying AS q
    ON q.raceId = r.raceId
INNER JOIN dbo.drivers AS d
    ON d.driverId = q.driverId
INNER JOIN dbo.constructors AS c
    ON c.constructorId = q.constructorId
LEFT JOIN dbo.results AS res
    ON res.raceId = q.raceId
    AND res.driverId = q.driverId
WHERE r.year = 2017
    AND r.name = N'Italian Grand Prix'
    AND q.q2 LIKE N'%:%'
ORDER BY
    TRY_CONVERT(time(3), N'00:0' + q.q2),
    CASE WHEN res.grid > 0 THEN 0 ELSE 1 END,
    res.grid
OFFSET 1 ROW FETCH NEXT 1 ROW ONLY;
```

### bird-282: pass

The fastest Q2 time of 2017 in this database is Bottas's 1:04.316 at the Austrian Grand Prix, and no other driver matched it.

```sql
WITH q2_times AS (
    SELECT
        d.surname,
        r.name AS race_name,
        DENSE_RANK() OVER (
            ORDER BY TRY_CAST(LEFT(q.q2, CHARINDEX(':', q.q2) - 1) AS int) * 60000
                + TRY_CAST(SUBSTRING(q.q2, CHARINDEX(':', q.q2) + 1, 10) AS decimal(9, 3)) * 1000
        ) AS time_rank
    FROM dbo.qualifying AS q
    INNER JOIN dbo.races AS r
        ON r.raceId = q.raceId
    INNER JOIN dbo.drivers AS d
        ON d.driverId = q.driverId
    WHERE r.year = 2017
        AND q.q2 LIKE '[0-9]:[0-9][0-9].[0-9][0-9][0-9]'
)
SELECT
    surname,
    race_name
FROM q2_times
WHERE time_rank = 1
ORDER BY surname, race_name;
```

**Check before publishing:** the 2017 data is incomplete. It has qualifying times only for rounds 2–14 (China to Singapore). Round 1 is missing entirely, and rounds 15–20 (Malaysia to Abu Dhabi) have no qualifying rows, so confirm the season-wide claim against another source.

### bird-283: pass

The pole-sitter's permanent number is **44**.

```sql
SELECT DISTINCT d.number
FROM (
    SELECT
        q.driverId,
        RANK() OVER (ORDER BY TRY_CONVERT(time(3), N'00:0' + q.q3)) AS rnk
    FROM dbo.qualifying AS q
    INNER JOIN dbo.races AS r
        ON r.raceId = q.raceId
    WHERE r.year = 2017
        AND r.name = N'Italian Grand Prix'
        AND q.q3 LIKE N'[0-9]:[0-9][0-9].[0-9][0-9][0-9]'
) AS x
INNER JOIN dbo.drivers AS d
    ON d.driverId = x.driverId
WHERE x.rnk = 1;
```

### bird-284: pass

Hamilton (HAM) set the fastest Q3 time at the 2017 Italian Grand Prix, a 1:35.554, with no ties.

```sql
SELECT TOP (1) WITH TIES
    d.code,
    q.q3
FROM dbo.qualifying AS q
INNER JOIN dbo.races AS r
    ON r.raceId = q.raceId
INNER JOIN dbo.drivers AS d
    ON d.driverId = q.driverId
WHERE r.year = 2017
    AND r.name = N'Italian Grand Prix'
    AND q.q3 <> N''
ORDER BY TRY_CONVERT(time(3), N'00:0' + q.q3);
```

### bird-285: pass

The fastest Q3 time was set by a **British** driver (Lewis Hamilton, 1:35.554), with no ties.

```sql
WITH q3_times AS (
    SELECT
        d.nationality,
        RANK() OVER (ORDER BY TRY_CAST('00:0' + q.q3 AS time(3))) AS time_rank
    FROM dbo.qualifying AS q
    INNER JOIN dbo.races AS r
        ON r.raceId = q.raceId
    INNER JOIN dbo.drivers AS d
        ON d.driverId = q.driverId
    WHERE r.year = 2017
        AND r.name = N'Italian Grand Prix'
        AND q.q3 LIKE '[0-9]:[0-9][0-9].[0-9]%'
)
SELECT nationality
FROM q3_times
WHERE time_rank = 1;
```

The `LIKE` filter leaves out drivers who didn't reach Q3, because their `q3` value is blank or NULL.

### bird-286: pass

The 2007 edition: it started at 14:00 local time, and the runner-up finished 9.806 seconds behind the winner.

```sql
SELECT TOP (1)
    r.year,
    res.time AS runner_up_gap
FROM dbo.races AS r
INNER JOIN dbo.results AS res
    ON res.raceId = r.raceId
    AND res.position = 2
WHERE r.name = 'Chinese Grand Prix'
    AND r.year BETWEEN 2000 AND 2009
    AND r.time IS NOT NULL
ORDER BY
    -- Times are stored in UTC from 2007 on (China = UTC+8), in local time before that
    DATEADD(HOUR, CASE WHEN r.year >= 2007 THEN 8 ELSE 0 END, CAST(r.time AS time(0))) ASC,
    r.year DESC;
```

The switch from local time to UTC in 2007 is inferred from the stored values, not documented in the schema. On that basis 2005, 2006 and 2007 tie at 14:00, so the most recent is used; 2004 has no recorded start time and is excluded.

### bird-287: pass

```sql
SELECT d.code
FROM dbo.qualifying AS q
INNER JOIN dbo.races AS r
    ON r.raceId = q.raceId
INNER JOIN dbo.drivers AS d
    ON d.driverId = q.driverId
WHERE r.year = 2017
    AND r.name = N'Italian Grand Prix'
    AND q.q3 IS NOT NULL
    AND q.q3 <> N''
ORDER BY d.code;
```

Drivers without a third-session time are stored as either NULL or an empty string, so the query excludes both.

### bird-288: FAIL: rows differ (4 expected, 10 returned)

```sql
SELECT
    r.year,
    d.forename,
    d.surname,
    re.time AS finish_time
FROM dbo.races AS r
INNER JOIN dbo.results AS re
    ON re.raceId = r.raceId
INNER JOIN dbo.drivers AS d
    ON d.driverId = re.driverId
WHERE r.name = N'Canadian Grand Prix'
    AND r.year BETWEEN 2007 AND 2017
    AND re.positionOrder = 1
    AND CAST(
            CAST(CONCAT(CONVERT(char(10), r.date, 126), 'T', r.time) AS datetime2(0))
                AT TIME ZONE 'UTC'
                AT TIME ZONE 'Eastern Standard Time'
        AS time(0)) <= '17:00:00'
ORDER BY r.year;
```

**Check your premise:** the data shows no move to early-evening starts. For these years `races.time` appears to be in UTC, not local time (Singapore's night race is stored as 12:00). The stored 16:00–18:00 starts are therefore 12:00–14:00 in Montreal, and all 10 editions qualify (there was no 2009 race). Comparing the stored time directly to 17:00 would return only 2007, 2008, 2010 and 2011, which would be wrong for local time.

```
expected:
2007 | Lewis | Hamilton | 1:44:11.292
2008 | Robert | Kubica | 1:36:24.227
2010 | Lewis | Hamilton | 1:33:53.456
2011 | Jenson | Button | 4:04:39.537
got:
2007 | Lewis | Hamilton | 1:44:11.292
2008 | Robert | Kubica | 1:36:24.227
2010 | Lewis | Hamilton | 1:33:53.456
2011 | Jenson | Button | 4:04:39.537
2012 | Lewis | Hamilton | 1:32:29.586
2013 | Sebastian | Vettel | 1:32:09.143
2014 | Daniel | Ricciardo | 1:39:12.830
2015 | Lewis | Hamilton | 1:31:53.145
```

### bird-289: pass

Seven drivers lapped under 1:38.000 in Q3: Hamilton (44), Verstappen (33), Ricciardo (3), Stroll (18), Ocon (31), Bottas (77) and Räikkönen (7).

```sql
SELECT
    d.number,
    d.surname
FROM dbo.qualifying AS q
INNER JOIN dbo.races AS r
    ON r.raceId = q.raceId
INNER JOIN dbo.drivers AS d
    ON d.driverId = q.driverId
WHERE r.year = 2017
    AND r.name = N'Italian Grand Prix'
    AND TRY_CONVERT(time(3), N'00:0' + NULLIF(q.q3, N'')) < '00:01:38.000'
```

Most drivers who missed Q3 have an empty string rather than NULL in `q3`, so `NULLIF` is needed to keep them out.

### bird-290: FAIL: rows differ (1 expected, 1 returned)

The earliest local start is 12:00, shared by `silverstone` (2006) and `villeneuve` (2010). The latest is 20:00 at `marina_bay`, a gap of 28,800 seconds.

```sql
WITH zones AS (
    SELECT v.circuitRef, v.tz
    FROM (VALUES
        (N'fuji', 'Tokyo Standard Time'),
        (N'suzuka', 'Tokyo Standard Time'),
        (N'yeongam', 'Korea Standard Time'),
        (N'shanghai', 'China Standard Time'),
        (N'sepang', 'Singapore Standard Time'),
        (N'marina_bay', 'Singapore Standard Time'),
        (N'buddh', 'India Standard Time'),
        (N'istanbul', 'Turkey Standard Time'),
        (N'sochi', 'Russian Standard Time'),
        (N'yas_marina', 'Arabian Standard Time'),
        (N'bahrain', 'Arab Standard Time'),
        (N'BAK', 'Azerbaijan Standard Time'),
        (N'silverstone', 'GMT Standard Time'),
        (N'catalunya', 'Romance Standard Time'),
        (N'valencia', 'Romance Standard Time'),
        (N'magny_cours', 'Romance Standard Time'),
        (N'monaco', 'Romance Standard Time'),
        (N'spa', 'Romance Standard Time'),
        (N'hockenheimring', 'W. Europe Standard Time'),
        (N'nurburgring', 'W. Europe Standard Time'),
        (N'monza', 'W. Europe Standard Time'),
        (N'imola', 'W. Europe Standard Time'),
        (N'red_bull_ring', 'W. Europe Standard Time'),
        (N'hungaroring', 'Central Europe Standard Time'),
        (N'villeneuve', 'Eastern Standard Time'),
        (N'indianapolis', 'US Eastern Standard Time'),
        (N'americas', 'Central Standard Time'),
        (N'rodriguez', 'Central Standard Time (Mexico)'),
        (N'interlagos', 'E. South America Standard Time')
    ) AS v (circuitRef, tz)
),
starts AS (
    SELECT
        c.circuitRef,
        CASE
            -- 2005-2006 and Abu Dhabi 2017 are stored in local time; the rest in UTC
            WHEN r.year <= 2006 OR (r.year = 2017 AND c.circuitRef = N'yas_marina')
                THEN CAST(r.time AS time(0))
            ELSE CAST(CAST(CONCAT(r.date, ' ', r.time) AS datetime2(0))
                AT TIME ZONE 'UTC' AT TIME ZONE z.tz AS time(0))
        END AS localStart
    FROM dbo.races AS r
    INNER JOIN dbo.circuits AS c
        ON c.circuitId = r.circuitId
    LEFT JOIN zones AS z
        ON z.circuitRef = c.circuitRef
    WHERE r.time IS NOT NULL
),
extremes AS (
    SELECT MIN(localStart) AS firstStart, MAX(localStart) AS lastStart
    FROM starts
)
SELECT
    (SELECT STRING_AGG(d.circuitRef, N', ') WITHIN GROUP (ORDER BY d.circuitRef)
     FROM (SELECT DISTINCT s.circuitRef FROM starts AS s WHERE s.localStart = e.firstStart) AS d) AS earliestCircuitRef,
    (SELECT STRING_AGG(d.circuitRef, N', ') WITHIN GROUP (ORDER BY d.circuitRef)
     FROM (SELECT DISTINCT s.circuitRef FROM starts AS s WHERE s.localStart = e.lastStart) AS d) AS latestCircuitRef,
    DATEDIFF(SECOND, e.firstStart, e.lastStart) AS gapSeconds
FROM extremes AS e;
```

- **Coverage:** only 2005–2017 races have a start time, so earlier seasons cannot be compared.
- **Mixed clocks:** `races.time` appears to be local time for 2005–2006 and UTC from 2007. I inferred this from the values, and the 2011–2017 pit-stop clock times support it.
- **Time zones:** the database has none, so I supplied the circuit-to-zone mapping myself.
- **Abu Dhabi 2017:** I treated its stored 17:00 as local, because the 2010–2016 races there are stored as 13:00 UTC (17:00 local). Read as UTC, it would be 21:00 and `yas_marina` would become the latest.

```
expected:
fuji | americas | 55800
got:
silverstone, villeneuve | marina_bay | 28800
```

### bird-291: pass

The three drivers are Fernando Alonso, Antônio Pizzonia and Jenson Button, in that order.

```sql
SELECT TOP (3)
    d.forename,
    d.surname
FROM dbo.drivers AS d
INNER JOIN dbo.results AS r
    ON r.driverId = d.driverId
WHERE d.dob >= '1980-01-01'
    AND d.dob < '1991-01-01'
    AND r.fastestLapSpeed IS NOT NULL
GROUP BY
    d.driverId,
    d.forename,
    d.surname,
    d.dob
ORDER BY
    MAX(TRY_CAST(r.fastestLapSpeed AS decimal(9, 3))) DESC,
    d.dob ASC,
    d.surname ASC;
```

I read "between 1980 and 1990" as including all of 1990; leaving 1990 out gives the same three names.

### bird-292: pass

```sql
SELECT d.driverRef
FROM dbo.qualifying AS q
INNER JOIN dbo.races AS r
    ON r.raceId = q.raceId
INNER JOIN dbo.drivers AS d
    ON d.driverId = q.driverId
WHERE r.year = 2017
    AND r.name = N'Italian Grand Prix'
    AND NULLIF(q.q2, N'') IS NULL
ORDER BY
    TRY_CAST(N'00:' + NULLIF(q.q1, N'') AS time(3)) DESC,
    q.driverId;
```

A missing second-session time is stored as either NULL or an empty string, so the filter treats both as eliminated.

### bird-293: pass

**4** drivers withdrew from the 1962 British Grand Prix.

```sql
SELECT COUNT(DISTINCT rs.driverId) AS WithdrawnDrivers
FROM dbo.results AS rs
INNER JOIN dbo.races AS r
    ON r.raceId = rs.raceId
INNER JOIN dbo.status AS s
    ON s.statusId = rs.statusId
WHERE r.year = 1962
    AND r.name = N'British Grand Prix'
    AND s.status = N'Withdrew';
```

There are 5 withdrawn entries, but Keith Greene has two of them (cars 48 and 50), so he is counted once.

### bird-294: FAIL: rows differ (1 expected, 1 returned)

**55.56%** of the drivers who took part were classified finishers (10 of 18).

```sql
SELECT
    CAST(
        100.0 * COUNT(DISTINCT CASE WHEN s.status = N'Finished' OR s.status LIKE N'+%Lap%' THEN rs.driverId END)
        / NULLIF(COUNT(DISTINCT rs.driverId), 0)
    AS decimal(5, 2)) AS classified_finisher_pct
FROM dbo.races AS r
INNER JOIN dbo.results AS rs
    ON rs.raceId = r.raceId
INNER JOIN dbo.status AS s
    ON s.statusId = rs.statusId
WHERE r.year = 1957
    AND r.name = N'British Grand Prix'
    AND rs.positionText <> N'W';
```

This leaves out one driver marked as withdrawn (`W`, 0 laps); counting him gives 10 of 19, or 52.63%. Three drivers have two result rows each because of shared cars, so each driver is counted once, as a finisher if either row shows a finish.

```
expected:
52.63
got:
55.56
```

### bird-295: pass

Elijah Allen's mean total expense per event was **$98.77**, across the 6 events with September or October expenses.

```sql
SELECT CAST(ROUND(AVG(t.event_cost), 2) AS decimal(10, 2)) AS mean_total_expense_per_event
FROM (
    SELECT b.link_to_event, SUM(e.cost) AS event_cost
    FROM dbo.member AS m
    INNER JOIN dbo.expense AS e
        ON e.link_to_member = m.member_id
    INNER JOIN dbo.budget AS b
        ON b.budget_id = e.link_to_budget
    WHERE m.first_name = N'Elijah'
        AND m.last_name = N'Allen'
        AND MONTH(CAST(e.expense_date AS date)) IN (9, 10)
    GROUP BY b.link_to_event
) AS t
```

Costs are totalled per event first, then averaged, so events with several expenses count once.

### bird-296: pass

The difference is **$2,086.05**: all recorded spending was on 2019 events, and 2020 events show 0 spent.

```sql
SELECT
    SUM(CASE WHEN e.event_date >= '2019' AND e.event_date < '2020' THEN b.spent ELSE 0 END)
    - SUM(CASE WHEN e.event_date >= '2020' AND e.event_date < '2021' THEN b.spent ELSE 0 END) AS spent_difference
FROM dbo.budget AS b
INNER JOIN dbo.event AS e
    ON e.event_id = b.link_to_event;
```

The grid shows 2086.0499999999997 because `spent` is a `float` column.

### bird-297: pass

The note reads: "Secured donations to help pay for speaker gifts."

```sql
SELECT i.notes
FROM dbo.income AS i
WHERE i.source = N'Fundraising'
    AND i.date_received = N'2019-09-14';
```

### bird-298: pass

The Yearly Kickoff's Advertisement budget is about 2.73 times that of the October Meeting (150 to 55).

```sql
SELECT
    CAST(SUM(CASE WHEN e.event_name = N'Yearly Kickoff' THEN b.amount END) AS float)
        / NULLIF(SUM(CASE WHEN e.event_name = N'October Meeting' THEN b.amount END), 0) AS budget_ratio
FROM dbo.budget AS b
INNER JOIN dbo.event AS e
    ON e.event_id = b.link_to_event
WHERE b.category = N'Advertisement'
    AND e.event_name IN (N'Yearly Kickoff', N'October Meeting');
```

### bird-299: pass

Three closed events tie for the highest ratio, 1.01 (20.20 spent of 20 budgeted): Officers meeting - September, Officers meeting - October and Officers meeting - November.

```sql
WITH ratios AS (
    SELECT
        e.event_id,
        e.event_name,
        DENSE_RANK() OVER (
            ORDER BY CAST(SUM(CAST(b.spent AS decimal(19, 4))) AS decimal(19, 4))
                / NULLIF(SUM(b.amount), 0) DESC
        ) AS ratio_rank
    FROM dbo.event AS e
    INNER JOIN dbo.budget AS b
        ON b.link_to_event = e.event_id
    WHERE e.status = 'Closed'
    GROUP BY e.event_id, e.event_name
)
SELECT event_name
FROM ratios
WHERE ratio_rank = 1
ORDER BY event_name;
```

### bird-300: pass

```sql
SELECT
    m.first_name,
    m.last_name
FROM dbo.member AS m
INNER JOIN dbo.attendance AS a
    ON a.link_to_member = m.member_id
GROUP BY
    m.member_id,
    m.first_name,
    m.last_name
HAVING COUNT(*) > 7;
```

### bird-301: pass

```sql
SELECT
    m.first_name,
    m.last_name,
    m.phone
FROM dbo.member AS m
WHERE EXISTS (
    SELECT 1
    FROM dbo.expense AS e
    WHERE e.link_to_member = m.member_id
        AND e.cost > (SELECT AVG(cost) FROM dbo.expense)
);
```

### bird-302: pass

```sql
WITH event_attendance AS (
    SELECT
        e.event_id,
        e.event_name,
        e.event_date,
        COUNT(a.link_to_member) AS attendee_count
    FROM dbo.event AS e
    LEFT JOIN dbo.attendance AS a
        ON a.link_to_event = e.event_id
    GROUP BY
        e.event_id,
        e.event_name,
        e.event_date
),
summary AS (
    SELECT
        (
            SELECT SUM(ea.attendee_count)
            FROM event_attendance AS ea
            WHERE ea.event_name = N'Women''s Soccer'
        ) AS womens_soccer_attendance,
        (
            SELECT CAST(ROUND(AVG(CAST(ea.attendee_count AS decimal(10, 4))), 1) AS decimal(10, 1))
            FROM event_attendance AS ea
            WHERE ea.event_date >= '2019-09-01'
                AND ea.event_date < '2019-12-01'
        ) AS avg_fall_2019_attendance
)
SELECT
    s.womens_soccer_attendance,
    s.avg_fall_2019_attendance,
    CASE
        WHEN s.womens_soccer_attendance > s.avg_fall_2019_attendance THEN 'more'
        WHEN s.womens_soccer_attendance < s.avg_fall_2019_attendance THEN 'fewer'
        WHEN s.womens_soccer_attendance = s.avg_fall_2019_attendance THEN 'equal'
    END AS verdict
FROM summary AS s
```

The average covers all 20 fall 2019 events, including Women's Soccer itself and four events with no recorded attendance.

### bird-303: pass

```sql
WITH college_departments AS (
    SELECT DISTINCT department
    FROM dbo.major
    WHERE college = N'College of Humanities and Social Sciences'
),
major_members AS (
    SELECT
        mj.major_id,
        mj.department,
        COUNT(mb.member_id) AS member_count
    FROM dbo.major AS mj
    INNER JOIN college_departments AS cd
        ON cd.department = mj.department
    LEFT JOIN dbo.member AS mb
        ON mb.link_to_major = mj.major_id
    GROUP BY
        mj.major_id,
        mj.department
)
SELECT
    department,
    COUNT(*) AS majors_offered,
    COUNT(CASE WHEN member_count > 0 THEN 1 END) AS majors_held,
    CAST(ROUND(1.0 * SUM(member_count) / COUNT(*), 2) AS decimal(10, 2)) AS avg_members_per_major
FROM major_members
GROUP BY department
ORDER BY department;
```

I read "the majors it offers" and "the majors held" as counts, not lists of names, and counted every listed member, including those whose position is "Inactive".

### bird-304: pass

```sql
WITH ev AS (
    SELECT event_id, type
    FROM dbo.event
    WHERE event_date >= '2019-01-01'
      AND event_date < '2020-01-01'
),
att AS (
    SELECT ev.type, COUNT(DISTINCT a.link_to_member) AS members_attended
    FROM ev
    INNER JOIN dbo.attendance AS a
        ON a.link_to_event = ev.event_id
    GROUP BY ev.type
),
bud AS (
    SELECT ev.type, SUM(b.amount) AS total_budgeted
    FROM ev
    INNER JOIN dbo.budget AS b
        ON b.link_to_event = ev.event_id
    GROUP BY ev.type
)
SELECT
    t.type AS event_type,
    COALESCE(att.members_attended, 0) AS members_attended,
    COALESCE(bud.total_budgeted, 0) AS total_budgeted
FROM (SELECT DISTINCT type FROM ev) AS t
LEFT JOIN att
    ON att.type = t.type
LEFT JOIN bud
    ON bud.type = t.type
ORDER BY t.type;
```

Each member is counted once per event type, even if they attended several events of that type; for total attendances instead, change `COUNT(DISTINCT a.link_to_member)` to `COUNT(*)`.

### bird-305: pass

```sql
SELECT
    m.department,
    COALESCE(SUM(d.dues), 0) AS total_dues
FROM dbo.major AS m
LEFT JOIN (
    SELECT
        mb.link_to_major,
        i.amount AS dues
    FROM dbo.member AS mb
    INNER JOIN dbo.income AS i
        ON i.link_to_member = mb.member_id
    WHERE mb.position = N'Member'
        AND i.source = N'Dues'
        AND EXISTS (
            SELECT 1
            FROM dbo.attendance AS a
            WHERE a.link_to_member = mb.member_id
        )
) AS d
    ON d.link_to_major = m.major_id
WHERE m.college IN (
    SELECT c.college
    FROM dbo.major AS c
    WHERE c.department = N'Electrical and Computer Engineering Department'
)
GROUP BY m.department
ORDER BY m.department;
```

"Took part in the club's events" is read as attending at least one event, which leaves out one Electrical and Computer Engineering member who paid $50 but has no attendance on record.

### bird-306: pass

```sql
SELECT
    m.first_name,
    m.last_name,
    ROUND(SUM(b.amount - b.spent), 2) AS total_remaining
FROM (
    SELECT DISTINCT
        e.link_to_member,
        e.link_to_budget
    FROM dbo.expense AS e
    WHERE e.cost > 50
) AS x
INNER JOIN dbo.member AS m
    ON m.member_id = x.link_to_member
INNER JOIN dbo.budget AS b
    ON b.budget_id = x.link_to_budget
GROUP BY
    m.member_id,
    m.first_name,
    m.last_name
ORDER BY
    total_remaining DESC,
    m.last_name,
    m.first_name;
```

Each budget line counts once per member, even when a member charged several expenses over $50 to it. A line shared by several members counts in full for each, so the totals shouldn't be added together.

### bird-307: pass

Students who attended a Football game paid **$1,100** in membership dues.

```sql
SELECT SUM(i.amount) AS total_dues
FROM dbo.income AS i
WHERE i.source = 'Dues'
    AND EXISTS (
        SELECT 1
        FROM dbo.attendance AS a
        INNER JOIN dbo.event AS e
            ON e.event_id = a.link_to_event
        WHERE a.link_to_member = i.link_to_member
            AND e.event_name = 'Football game'
    )
```

There are two events named "Football game" (2019-09-12 and 2019-10-10). This covers students who attended either one and counts each dues payment once.

### bird-308: pass

Two majors in that college currently have no enrolled members.

```sql
SELECT COUNT(mj.major_name) AS majors_without_members
FROM dbo.major AS mj
WHERE mj.college IN (
        SELECT hm.college
        FROM dbo.member AS h
        INNER JOIN dbo.major AS hm
            ON hm.major_id = h.link_to_major
        WHERE h.first_name = N'Tyler'
            AND h.last_name = N'Hewitt'
    )
    AND NOT EXISTS (
        SELECT 1
        FROM dbo.member AS m
        WHERE m.link_to_major = mj.major_id
    );
```

### bird-309: pass

The average is **12.53** members per event, across all 15 events with an advertising budget line.

```sql
SELECT CAST(AVG(CAST(x.attendees AS decimal(19, 4))) AS decimal(10, 2)) AS avg_attendance
FROM (
    SELECT e.event_id, COUNT(a.link_to_member) AS attendees
    FROM dbo.event AS e
    LEFT JOIN dbo.attendance AS a
        ON a.link_to_event = e.event_id
    WHERE EXISTS (
        SELECT 1
        FROM dbo.budget AS b
        WHERE b.link_to_event = e.event_id
            AND b.category = N'Advertisement'
    )
    GROUP BY e.event_id
) AS x;
```

Eight of the 15 events (all dated January–April 2020) have no attendance records and count as 0, since you asked for every such event. Counting only the seven with recorded attendance would give 26.86.

### bird-310: pass

The club has two budget review events: 5 members attended the Fall Budget Review and none are recorded for the Spring Budget Review, both in Conference Room BA 452.

```sql
SELECT
    e.event_name,
    e.location,
    COUNT(a.link_to_member) AS members_attended
FROM dbo.event AS e
LEFT JOIN dbo.attendance AS a
    ON a.link_to_event = e.event_id
WHERE e.type = N'Budget'
GROUP BY
    e.event_id,
    e.event_name,
    e.location
ORDER BY e.event_name;
```

The Spring review (dated 2020-01-12) still has status "Open", so its 0 may mean it was never held or its attendance was never entered. Check that before it goes in the report; to list only events with recorded attendance, change `LEFT JOIN` to `INNER JOIN`.

### bird-311: pass

Elementary Education, Environmental Engineering, and Human Development and Family Studies tie for the most attendees, with 2 each.

```sql
WITH major_counts AS (
    SELECT
        mj.major_name,
        COUNT(DISTINCT m.member_id) AS attendee_count,
        DENSE_RANK() OVER (ORDER BY COUNT(DISTINCT m.member_id) DESC) AS attendance_rank
    FROM dbo.event AS e
    INNER JOIN dbo.attendance AS a
        ON a.link_to_event = e.event_id
    INNER JOIN dbo.member AS m
        ON m.member_id = a.link_to_member
    INNER JOIN dbo.major AS mj
        ON mj.major_id = m.link_to_major
    WHERE e.event_name = N'Football game'
    GROUP BY mj.major_id, mj.major_name
)
SELECT
    major_name,
    attendee_count
FROM major_counts
WHERE attendance_rank = 1
ORDER BY major_name;
```

Two events are named "Football game" (2019-09-12 and 2019-10-10). This covers both and counts a member who attended both only once.

### bird-312: pass

**76.99%** of the university's majors have no club member studying them.

```sql
SELECT
    CAST(100.0 * (COUNT(DISTINCT j.major_id) - COUNT(DISTINCT m.link_to_major)) / COUNT(DISTINCT j.major_id) AS decimal(5, 2)) AS pct_majors_without_members
FROM dbo.major AS j
LEFT JOIN dbo.member AS m
    ON m.link_to_major = j.major_id;
```

Everyone in the member table counts as a club member, including the 3 whose position is "Inactive".

### bird-313: pass

Officers attended an average of 14.50 events each, versus 9.24 for other students.

```sql
WITH member_attendance AS (
    SELECT
        m.member_id,
        CASE
            WHEN m.position IN (N'President', N'Vice President', N'Secretary', N'Treasurer') THEN 1
            ELSE 0
        END AS is_officer,
        COUNT(a.link_to_event) AS events_attended
    FROM dbo.member AS m
    LEFT JOIN dbo.attendance AS a
        ON a.link_to_member = m.member_id
    GROUP BY
        m.member_id,
        m.position
)
SELECT
    CAST(AVG(CASE WHEN is_officer = 1 THEN CAST(events_attended AS decimal(19, 4)) END) AS decimal(10, 2)) AS avg_events_per_officer,
    CAST(AVG(CASE WHEN is_officer = 0 THEN CAST(events_attended AS decimal(19, 4)) END) AS decimal(10, 2)) AS avg_events_per_other_student
FROM member_attendance;
```

The other-student group is 29 people, including 3 whose position is "Inactive", since you asked for everyone else in the club; there are 4 officers.

### bird-314: pass

```sql
SELECT COUNT(DISTINCT LOWER(TRIM(s.value))) AS kinds_of_things
FROM dbo.expense AS x
INNER JOIN dbo.budget AS b
    ON b.budget_id = x.link_to_budget
CROSS APPLY STRING_SPLIT(x.expense_description, ',') AS s
WHERE TRIM(s.value) <> ''
    AND EXISTS (
        SELECT 1
        FROM dbo.budget AS ob
        WHERE ob.link_to_event = b.link_to_event
            AND ob.amount - ob.spent < 0
    );
```

The result, **7**, counts everything bought for the over-budget events, including parking and purchases in categories that stayed within budget; counting only the overspent categories would give 4.

### bird-315: pass

```sql
WITH attendees AS (
    SELECT
        a.link_to_event,
        COUNT(*) AS attendee_count
    FROM dbo.attendance AS a
    GROUP BY a.link_to_event
),
water AS (
    SELECT
        b.link_to_event,
        SUM(x.cost) AS water_cost
    FROM dbo.expense AS x
    INNER JOIN dbo.budget AS b
        ON b.budget_id = x.link_to_budget
    WHERE x.expense_description LIKE N'%water%'
    GROUP BY b.link_to_event
)
SELECT
    e.event_name,
    CAST(ROUND(COALESCE(w.water_cost, 0) / t.attendee_count, 2) AS decimal(10, 2)) AS water_cost_per_attendee
FROM attendees AS t
INNER JOIN dbo.event AS e
    ON e.event_id = t.link_to_event
LEFT JOIN water AS w
    ON w.link_to_event = e.event_id
ORDER BY e.event_name, e.event_date;
```

Water purchases are expenses whose description contains "water"; the data has no separate water item, and every match is a mixed purchase (such as "Water, chips, cookies") counted in full.

### bird-316: pass

Of the 33 members on the roster, 7 major in a department of the College of Humanities and Social Sciences and 26 do not.

```sql
SELECT
    COUNT(CASE WHEN ma.college = N'College of Humanities and Social Sciences' THEN 1 END) AS members_in_college,
    COUNT(CASE WHEN ma.college = N'College of Humanities and Social Sciences' THEN NULL ELSE 1 END) AS members_not_in_college
FROM dbo.member AS m
LEFT JOIN dbo.major AS ma
    ON ma.major_id = m.link_to_major;
```

The 26 includes one member with no major on record, and the roster counts include inactive members (one of the 7 and two of the 26).

### bird-317: pass

```sql
WITH ranked AS (
    SELECT
        e.event_id,
        e.event_name,
        DENSE_RANK() OVER (ORDER BY MAX(b.amount) DESC) AS rnk
    FROM dbo.event AS e
    INNER JOIN dbo.budget AS b
        ON b.link_to_event = e.event_id
    WHERE EXISTS (
        SELECT 1
        FROM dbo.expense AS x
        INNER JOIN dbo.budget AS xb
            ON xb.budget_id = x.link_to_budget
        WHERE xb.link_to_event = e.event_id
            AND x.expense_description LIKE N'%chips%'
    )
    GROUP BY e.event_id, e.event_name
)
SELECT event_name
FROM ranked
WHERE rnk = 1
ORDER BY event_name;
```

**October Speaker** has the highest budget line, with no ties. The query compares each event's largest line in any category; here that line is also the Food line that paid for the chips.

### bird-318: FAIL: rows differ (1 expected, 1 returned)

The Vice President's most recent expense was on 2019-11-19, and all expenses incurred on that date total 128.33.

```sql
SELECT
    e.expense_date,
    SUM(CAST(e.cost AS decimal(19, 2))) AS total_cost
FROM dbo.expense AS e
WHERE e.expense_date = (
    SELECT MAX(e2.expense_date)
    FROM dbo.expense AS e2
    INNER JOIN dbo.member AS m
        ON m.member_id = e2.link_to_member
    WHERE m.position = N'Vice President'
)
GROUP BY e.expense_date;
```

The total covers every member's expenses that day, including 6.00 from the Treasurer; the Vice President's own come to 122.33. The cast changes no recorded cost (none has more than two decimals); it only avoids the `float` sum showing as 128.32999999999998.

```
expected:
2019-11-19 00:00:00 | 122.33
got:
2019-11-19 00:00:00 | 128.33
```

### bird-319: pass

```sql
SELECT
    e.type,
    COUNT(DISTINCT a.link_to_member) AS member_count
FROM dbo.event AS e
LEFT JOIN dbo.attendance AS a
    ON a.link_to_event = e.event_id
WHERE e.location = N'MU 215'
GROUP BY e.type
ORDER BY e.type;
```

Each member is counted once per category, however many of its events they attended; for total attendances instead, use `COUNT(a.link_to_member)`.

### bird-320: pass

The College of Agriculture and Applied Sciences and the College of Humanities and Social Sciences tie at the top, with 6 different majors each.

```sql
WITH college_counts AS (
    SELECT
        mj.college,
        COUNT(DISTINCT mj.major_id) AS number_of_majors,
        DENSE_RANK() OVER (ORDER BY COUNT(DISTINCT mj.major_id) DESC) AS rnk
    FROM dbo.member AS m
    INNER JOIN dbo.major AS mj
        ON mj.major_id = m.link_to_major
    WHERE mj.college IS NOT NULL
    GROUP BY mj.college
)
SELECT
    college,
    number_of_majors
FROM college_counts
WHERE rnk = 1
ORDER BY college;
```

This counts each field of study once, however many members share it. If you count members instead (`COUNT(*)`), the answer changes to the College of Education & Human Services alone, with 8 members.

### bird-321: pass

```sql
SELECT
    e.location,
    COUNT(DISTINCT x.expense_description) AS different_things_bought
FROM dbo.event AS e
LEFT JOIN dbo.budget AS b
    ON b.link_to_event = e.event_id
LEFT JOIN dbo.expense AS x
    ON x.link_to_budget = b.budget_id
WHERE EXISTS (
    SELECT 1
    FROM dbo.budget AS q
    WHERE q.link_to_event = e.event_id
        AND q.amount > 40
)
GROUP BY e.location
ORDER BY e.location;
```

This counts distinct expense descriptions across everything bought for a qualifying event, including purchases from its smaller budget lines such as parking. "Water, chips, cookies" and "Water, cookies, chips" at MU 215 are worded differently, so they count as two things.

### bird-322: pass

The total amount budgeted for the September 2019 events that served pizza is **$965**.

```sql
SELECT SUM(b.amount) AS total_budgeted
FROM dbo.budget AS b
INNER JOIN dbo.event AS e
    ON e.event_id = b.link_to_event
WHERE e.event_date >= '2019-09-01'
    AND e.event_date < '2019-10-01'
    AND EXISTS (
        SELECT 1
        FROM dbo.expense AS x
        INNER JOIN dbo.budget AS pb
            ON pb.budget_id = x.link_to_budget
        WHERE pb.link_to_event = e.event_id
            AND x.expense_description = 'Pizza'
    );
```

### bird-323: pass

The average is **$49.67** per event, across all 42 recorded events.

```sql
SELECT
    CAST(ROUND(AVG(COALESCE(s.total_spent, 0)), 2) AS decimal(19, 2)) AS avg_spent_per_event
FROM dbo.event AS e
LEFT JOIN (
    SELECT
        b.link_to_event,
        SUM(b.spent) AS total_spent
    FROM dbo.budget AS b
    GROUP BY b.link_to_event
) AS s
    ON s.link_to_event = e.event_id;
```

This counts the 19 events with no budget lines as $0. Only 11 events have any spending, so the average is about $90.70 across the 23 events with a budget, or $189.64 across those 11.

### bird-324: pass

The event with the most purchases is **Yearly Kickoff**, with 8 items.

```sql
WITH event_budget AS (
    SELECT
        b.link_to_event,
        SUM(b.amount) AS total_budget,
        ROUND(SUM(b.spent), 2) AS total_spent
    FROM dbo.budget AS b
    GROUP BY b.link_to_event
),
event_purchases AS (
    SELECT
        b.link_to_event,
        COUNT(*) AS purchase_count
    FROM dbo.expense AS x
    INNER JOIN dbo.budget AS b
        ON b.budget_id = x.link_to_budget
    CROSS APPLY STRING_SPLIT(x.expense_description, N',') AS item
    WHERE TRIM(item.value) <> N''
    GROUP BY b.link_to_event
)
SELECT TOP (1)
    e.event_name
FROM dbo.event AS e
LEFT JOIN event_budget AS eb
    ON eb.link_to_event = e.event_id
LEFT JOIN event_purchases AS ep
    ON ep.link_to_event = e.event_id
WHERE e.status = N'Closed'
    AND COALESCE(eb.total_spent, 0) <= COALESCE(eb.total_budget, 0)
ORDER BY
    COALESCE(ep.purchase_count, 0) DESC,
    e.event_id;
```

Items are counted by splitting each expense description on commas, and closed events with no budget lines count as within budget.

### bird-325: pass

**Meeting** and **Registration** tie for the most, with 30 members each.

```sql
SELECT TOP (1) WITH TIES
    e.type AS event_type,
    COUNT(DISTINCT a.link_to_member) AS member_count
FROM dbo.event AS e
INNER JOIN dbo.attendance AS a
    ON a.link_to_event = e.event_id
WHERE e.event_date >= '2019-09-01'
    AND e.event_date < '2020-06-01'
GROUP BY e.type
ORDER BY COUNT(DISTINCT a.link_to_member) DESC;
```

Each member is counted once per event type. Counting every check-in instead, Meeting leads alone with 109 across 16 events, while Registration has 30 from a single event.

### bird-326: pass

Water is the most frequently bought item, appearing on 10 food-budget purchase records.

```sql
SELECT TOP (1)
    TRIM(s.value) AS item,
    COUNT(DISTINCT e.expense_id) AS record_count
FROM dbo.expense AS e
INNER JOIN dbo.budget AS b
    ON b.budget_id = e.link_to_budget
CROSS APPLY STRING_SPLIT(e.expense_description, N',') AS s
WHERE b.category = N'Food'
    AND TRIM(s.value) <> N''
GROUP BY TRIM(s.value)
ORDER BY record_count DESC, item;
```

Descriptions such as "Water, chips, cookies" are split on commas, so each item counts once per record.

### bird-327: pass

```sql
SELECT
    i.item_name,
    b.category,
    SUM(e.cost) AS total_cost
FROM dbo.event AS ev
INNER JOIN dbo.budget AS b
    ON b.link_to_event = ev.event_id
INNER JOIN dbo.expense AS e
    ON e.link_to_budget = b.budget_id
CROSS APPLY (
    SELECT DISTINCT TRIM(s.value) AS item_name
    FROM STRING_SPLIT(e.expense_description, N',') AS s
    WHERE TRIM(s.value) <> N''
) AS i
WHERE ev.event_name = N'October Meeting'
    AND e.approved = N'true'
GROUP BY
    i.item_name,
    b.category
ORDER BY
    b.category,
    i.item_name;
```

Don't add the rows together: water, chips and cookies were one $69.33 purchase, so each shows the full $69.33. The approved total for the event is $175.39.

### bird-328: pass

```sql
SELECT
    e.event_name,
    e.event_date,
    COALESCE(b.total_budgeted, 0) AS total_budgeted,
    COALESCE(a.members_attended, 0) AS members_attended
FROM dbo.event AS e
LEFT JOIN (
    SELECT link_to_event, SUM(amount) AS total_budgeted
    FROM dbo.budget
    GROUP BY link_to_event
) AS b
    ON b.link_to_event = e.event_id
LEFT JOIN (
    SELECT link_to_event, COUNT(*) AS members_attended
    FROM dbo.attendance
    GROUP BY link_to_event
) AS a
    ON a.link_to_event = e.event_id
ORDER BY e.event_name, e.event_date;
```

Events with no budget lines or no attendance records show 0.

### bird-329: pass

```sql
SELECT TRIM(s.value) AS item, COUNT(*) AS times_bought
FROM dbo.member AS m
INNER JOIN dbo.expense AS e
    ON e.link_to_member = m.member_id
CROSS APPLY STRING_SPLIT(e.expense_description, ',') AS s
WHERE m.first_name = 'Sacha'
    AND m.last_name = 'Harrison'
    AND TRIM(s.value) <> ''
GROUP BY TRIM(s.value)
ORDER BY times_bought DESC, item
```

Each count is the number of expense records naming the item, not units bought. Item names are kept as recorded, so donuts appear as "Bakery - Donuts" (from "Bakery - Donuts, muffins").

### bird-330: pass

Sacha Harrison bought the most different kinds of items: 7 kinds, with total spending of $407.90 and no tie.

```sql
WITH period_expense AS (
    SELECT
        link_to_member,
        expense_description,
        cost
    FROM dbo.expense
    WHERE expense_date >= '2019-10-01'
        AND expense_date < '2019-12-01'
),
kinds AS (
    SELECT
        pe.link_to_member,
        COUNT(DISTINCT LOWER(TRIM(s.value))) AS item_kinds
    FROM period_expense AS pe
    CROSS APPLY STRING_SPLIT(pe.expense_description, ',') AS s
    WHERE TRIM(s.value) <> ''
    GROUP BY pe.link_to_member
),
spending AS (
    SELECT
        link_to_member,
        SUM(cost) AS total_spending
    FROM period_expense
    GROUP BY link_to_member
)
SELECT TOP (1) WITH TIES
    CONCAT_WS(' ', m.first_name, m.last_name) AS full_name,
    k.item_kinds,
    CAST(sp.total_spending AS decimal(10, 2)) AS total_spending
FROM kinds AS k
INNER JOIN spending AS sp
    ON sp.link_to_member = k.link_to_member
INNER JOIN dbo.member AS m
    ON m.member_id = k.link_to_member
ORDER BY k.item_kinds DESC;
```

Each comma-separated entry in `expense_description` counts as one item, so "Water, chips, cookies" is three kinds.

### bird-331: pass

The club's Political Science Department members represent 2 different majors.

```sql
SELECT COUNT(DISTINCT mj.major_id) AS major_count
FROM dbo.member AS m
INNER JOIN dbo.major AS mj
    ON mj.major_id = m.link_to_major
WHERE mj.department = N'Political Science Department';
```

This includes one member whose position is "Inactive"; excluding them would not change the count.

### bird-332: pass

```sql
SELECT
    c.colour AS eye_colour,
    COUNT(*) AS hero_count,
    RANK() OVER (ORDER BY COUNT(*) DESC) AS colour_rank
FROM dbo.superhero AS s
INNER JOIN dbo.publisher AS p
    ON p.id = s.publisher_id
INNER JOIN dbo.colour AS c
    ON c.id = s.eye_colour_id
WHERE p.publisher_name = N'Marvel Comics'
    AND c.colour <> N'No Colour'
GROUP BY c.id, c.colour
ORDER BY colour_rank, eye_colour;
```

"No Colour" is treated as an unknown eye colour and excluded; tied colours share a rank, with gaps after ties (10, 10, 12).

### bird-333: pass

```sql
SELECT s.superhero_name
FROM dbo.superhero AS s
INNER JOIN dbo.publisher AS p
    ON p.id = s.publisher_id
INNER JOIN dbo.hero_power AS hp
    ON hp.hero_id = s.id
INNER JOIN dbo.superpower AS sp
    ON sp.id = hp.power_id
WHERE p.publisher_name = N'Marvel Comics'
    AND sp.power_name = N'Super Strength';
```

"Atlas" appears twice because two different heroes share that name.

### bird-334: pass

3.73% of all superheroes are Neutral (28 of 750), and 10 of those were published by Marvel Comics.

```sql
SELECT
    CAST(100.0 * COUNT(CASE WHEN a.alignment = 'Neutral' THEN 1 END) / COUNT(*) AS decimal(5, 2)) AS neutral_percentage,
    COUNT(CASE WHEN a.alignment = 'Neutral' AND p.publisher_name = 'Marvel Comics' THEN 1 END) AS marvel_neutral_count
FROM dbo.superhero AS s
LEFT JOIN dbo.alignment AS a
    ON a.id = s.alignment_id
LEFT JOIN dbo.publisher AS p
    ON p.id = s.publisher_id;
```

The percentage is out of all 750 superheroes, including the 6 with no alignment recorded.

### bird-335: pass

Marvel Comics has more superheroes, by 163 (387 versus 224 for DC Comics).

```sql
SELECT
    CASE
        WHEN c.marvel_count > c.dc_count THEN 'Marvel Comics'
        WHEN c.dc_count > c.marvel_count THEN 'DC Comics'
        ELSE 'Tie'
    END AS publisher_name,
    ABS(c.marvel_count - c.dc_count) AS difference
FROM (
    SELECT
        COUNT(CASE WHEN p.publisher_name = 'Marvel Comics' THEN 1 END) AS marvel_count,
        COUNT(CASE WHEN p.publisher_name = 'DC Comics' THEN 1 END) AS dc_count
    FROM dbo.superhero AS s
    INNER JOIN dbo.publisher AS p
        ON p.id = s.publisher_id
) AS c;
```

### bird-336: pass

```sql
SELECT s.superhero_name
FROM dbo.superhero AS s
INNER JOIN dbo.colour AS c
    ON c.id = s.eye_colour_id
WHERE s.height_cm BETWEEN 170 AND 190
    AND c.colour = N'No Colour'
ORDER BY s.superhero_name;
```

Assumes "unknown" means the `No Colour` category, since there is no "Unknown" colour and no hero in this height range has a NULL eye colour.

### bird-337: pass

Marvel Comics published **60.87%** of the superheroes with a recorded height from 150 through 180 cm (140 of 230).

```sql
SELECT
    CAST(100.0 * COUNT(CASE WHEN p.publisher_name = N'Marvel Comics' THEN 1 END) / NULLIF(COUNT(*), 0) AS decimal(5, 2)) AS marvel_percentage
FROM dbo.superhero AS s
LEFT JOIN dbo.publisher AS p
    ON p.id = s.publisher_id
WHERE s.height_cm BETWEEN 150 AND 180;
```

### bird-338: pass

There are 35 known full names among the superheroes tied at the highest strength value, 100.

```sql
SELECT DISTINCT s.full_name
FROM dbo.superhero AS s
INNER JOIN dbo.hero_attribute AS ha
    ON ha.hero_id = s.id
INNER JOIN dbo.attribute AS a
    ON a.id = ha.attribute_id
WHERE a.attribute_name = 'Strength'
    AND ha.attribute_value = (
        SELECT MAX(ha2.attribute_value)
        FROM dbo.hero_attribute AS ha2
        INNER JOIN dbo.attribute AS a2
            ON a2.id = ha2.attribute_id
        WHERE a2.attribute_name = 'Strength'
    )
    AND s.full_name NOT IN ('-', '')
ORDER BY s.full_name;
```

Another 28 heroes tied at 100 are left out because their full name is only the placeholder `-`, which I treated as unknown.

### bird-339: pass

```sql
SELECT
    s.superhero_name,
    NULLIF(p.publisher_name, '') AS publisher_name
FROM dbo.superhero AS s
INNER JOIN dbo.colour AS c
    ON c.id = s.eye_colour_id
LEFT JOIN dbo.publisher AS p
    ON p.id = s.publisher_id
WHERE s.eye_colour_id = s.hair_colour_id
    AND s.eye_colour_id = s.skin_colour_id
    AND c.colour <> 'No Colour'
ORDER BY s.superhero_name;
```

"Known" is read as excluding the `No Colour` placeholder; 155 heroes have it for all three colours and are left out.

### bird-340: pass

2.46% of female superheroes have blue skin (5 of 203).

```sql
SELECT CAST(100.0 * COUNT(CASE WHEN c.colour = 'Blue' THEN 1 END) / NULLIF(COUNT(*), 0) AS decimal(5, 2)) AS blue_skin_percentage
FROM dbo.superhero AS s
INNER JOIN dbo.gender AS g
    ON g.id = s.gender_id
LEFT JOIN dbo.colour AS c
    ON c.id = s.skin_colour_id
WHERE g.gender = 'Female';
```

The denominator includes the 190 female heroes whose skin colour is recorded as "No Colour".

### bird-341: pass

Marvel Comics published 54.68% of all female superheroes.

```sql
SELECT
    CAST(100.0 * COUNT(CASE WHEN p.publisher_name = 'Marvel Comics' THEN 1 END)
        / NULLIF(COUNT(*), 0) AS decimal(5, 2)) AS marvel_female_percentage
FROM dbo.superhero AS s
INNER JOIN dbo.gender AS g
    ON g.id = s.gender_id
LEFT JOIN dbo.publisher AS p
    ON p.id = s.publisher_id
WHERE g.gender = 'Female';
```

### bird-342: pass

Marvel Comics has more superheroes than DC Comics, by 163 (387 versus 224).

```sql
SELECT
    CASE
        WHEN c.dc_count > c.marvel_count THEN 'DC Comics'
        WHEN c.marvel_count > c.dc_count THEN 'Marvel Comics'
        ELSE 'Tie'
    END AS publisher_with_more,
    ABS(c.dc_count - c.marvel_count) AS difference
FROM (
    SELECT
        COUNT(CASE WHEN p.publisher_name = 'DC Comics' THEN 1 END) AS dc_count,
        COUNT(CASE WHEN p.publisher_name = 'Marvel Comics' THEN 1 END) AS marvel_count
    FROM dbo.superhero AS s
    INNER JOIN dbo.publisher AS p
        ON p.id = s.publisher_id
) AS c;
```

### bird-343: pass

The average height is about **202.62 cm**, across 39 Marvel Comics characters.

```sql
SELECT
    AVG(CAST(s.height_cm AS decimal(10, 2))) AS avg_height_cm
FROM dbo.superhero AS s
INNER JOIN dbo.publisher AS p
    ON p.id = s.publisher_id
WHERE p.publisher_name = N'Marvel Comics'
    AND s.height_cm > 0
    AND EXISTS (
        SELECT 1
        FROM dbo.hero_power AS hp
        WHERE hp.hero_id = s.id
            AND hp.power_id IS NOT NULL
            AND NOT EXISTS (
                SELECT 1
                FROM dbo.hero_power AS dhp
                INNER JOIN dbo.superhero AS ds
                    ON ds.id = dhp.hero_id
                INNER JOIN dbo.publisher AS dp
                    ON dp.id = ds.publisher_id
                WHERE dp.publisher_name = N'DC Comics'
                    AND dhp.power_id = hp.power_id
            )
    );
```

Heights of 0 or NULL are treated as not measured. Galactus (876 cm) pulls the average up; without him it is about 184.9 cm.

### bird-344: pass

**25** superpowers, including Super Strength itself, are held only by heroes who have Super Strength.

```sql
WITH strength_heroes AS (
    SELECT hp.hero_id
    FROM dbo.hero_power AS hp
    INNER JOIN dbo.superpower AS sp
        ON sp.id = hp.power_id
    WHERE sp.power_name = 'Super Strength'
)
SELECT COUNT(DISTINCT hp.power_id) AS power_count
FROM dbo.hero_power AS hp
INNER JOIN strength_heroes AS sh
    ON sh.hero_id = hp.hero_id
WHERE NOT EXISTS (
    SELECT 1
    FROM dbo.hero_power AS other
    WHERE other.power_id = hp.power_id
        AND NOT EXISTS (
            SELECT 1
            FROM strength_heroes AS s
            WHERE s.hero_id = other.hero_id
        )
);
```

### bird-345: pass

The average weight of green-skinned heroes with a known weight is **1354.6 kg**.

```sql
SELECT CAST(AVG(CAST(s.weight_kg AS decimal(19, 4))) AS decimal(10, 1)) AS avg_weight_kg
FROM dbo.superhero AS s
INNER JOIN dbo.colour AS c
    ON c.id = s.skin_colour_id
WHERE c.colour = 'Green'
    AND s.weight_kg > 0;
```

I treated a weight of 0 as unknown, which excludes 6 of the 21 green-skinned heroes.

This average isn't a typical weight: Fin Fang Foom alone weighs 18,000 kg. Without him, the average of the other 14 is about 165.6 kg, and the median of all 15 is 106 kg. Either would suit your creature class better.

### bird-346: FAIL: rows differ (1 expected, 1 returned)

**28** superheroes have an alignment that is neither good nor bad; all of them are Neutral.

```sql
SELECT COUNT(*) AS superhero_count
FROM dbo.superhero AS s
INNER JOIN dbo.alignment AS a
    ON a.id = s.alignment_id
WHERE a.alignment NOT IN (N'Good', N'Bad');
```

This leaves out 6 superheroes with no alignment recorded; counting them as well would give 34.

```
expected:
34
got:
28
```

### bird-347: pass

**Super Strength** is the most common, held by 151 Marvel Comics heroes with a known full name; no other power ties with it.

```sql
SELECT TOP (1) WITH TIES
    sp.power_name,
    COUNT(DISTINCT s.id) AS hero_count
FROM dbo.superhero AS s
INNER JOIN dbo.publisher AS p
    ON p.id = s.publisher_id
INNER JOIN dbo.hero_power AS hp
    ON hp.hero_id = s.id
INNER JOIN dbo.superpower AS sp
    ON sp.id = hp.power_id
WHERE p.publisher_name = N'Marvel Comics'
    AND s.full_name IS NOT NULL
    AND TRIM(s.full_name) NOT IN (N'', N'-')
GROUP BY
    sp.id,
    sp.power_name
ORDER BY COUNT(DISTINCT s.id) DESC;
```

Full names stored as NULL (63 Marvel heroes) or as the placeholder `-` (53) are treated as unknown, and "superheroes" includes every character in the table regardless of alignment.

### bird-348: pass

The average measured weight is **103.60 kg**.

```sql
SELECT CAST(AVG(CAST(s.weight_kg AS decimal(19,4))) AS decimal(10,2)) AS avg_weight_kg
FROM dbo.superhero AS s
INNER JOIN dbo.hero_attribute AS ha
    ON ha.hero_id = s.id
INNER JOIN dbo.attribute AS a
    ON a.id = ha.attribute_id
WHERE a.attribute_name = 'Intelligence'
    AND s.weight_kg > 0
    AND ha.attribute_value IN (
        SELECT ha2.attribute_value
        FROM dbo.hero_attribute AS ha2
        INNER JOIN dbo.superhero AS s2
            ON s2.id = ha2.hero_id
        INNER JOIN dbo.attribute AS a2
            ON a2.id = ha2.attribute_id
        WHERE s2.superhero_name = 'Abomination'
            AND a2.attribute_name = 'Intelligence'
    );
```

I treated a weight of 0 as not measured, which excludes 29 of the 140 matching heroes (including them gives 82.14); Abomination himself is part of the cohort.

### bird-349: pass

Three male blue-haired superheroes have ten or more listed powers, and no female ones do.

```sql
SELECT
    g.gender,
    COUNT(h.id) AS hero_count
FROM dbo.gender AS g
LEFT JOIN (
    SELECT
        s.id,
        s.gender_id
    FROM dbo.superhero AS s
    INNER JOIN dbo.colour AS c
        ON c.id = s.hair_colour_id
    INNER JOIN dbo.hero_power AS hp
        ON hp.hero_id = s.id
    WHERE c.colour = N'Blue'
    GROUP BY
        s.id,
        s.gender_id
    HAVING COUNT(DISTINCT hp.power_id) >= 10
) AS h
    ON h.gender_id = g.id
WHERE g.gender IN (N'Male', N'Female')
GROUP BY
    g.id,
    g.gender
ORDER BY g.id;
```

This counts only hair colour "Blue"; including "Black/Blue" would add Superboy-Prime and make the male count 4. The database has no female heroes with either hair colour.

### bird-350: pass

The average weight is **2,106,589 kg**, across the 47 heroes with a known weight whose Strength equals the Hulk's (100).

```sql
SELECT CAST(ROUND(AVG(CAST(s.weight_kg AS decimal(19, 4))), 0) AS int) AS average_weight_kg
FROM dbo.superhero AS s
WHERE s.weight_kg > 0
    AND EXISTS (
        SELECT 1
        FROM dbo.hero_attribute AS ha
        INNER JOIN dbo.attribute AS a
            ON a.id = ha.attribute_id
        WHERE ha.hero_id = s.id
            AND a.attribute_name = 'Strength'
            AND ha.attribute_value = (
                SELECT MAX(hha.attribute_value)
                FROM dbo.superhero AS h
                INNER JOIN dbo.hero_attribute AS hha
                    ON hha.hero_id = h.id
                INNER JOIN dbo.attribute AS ah
                    ON ah.id = hha.attribute_id
                WHERE h.superhero_name = 'Hulk'
                    AND ah.attribute_name = 'Strength'
            )
    )
```

I treated a weight of 0 as unknown, which leaves out 16 heroes. Godzilla (90,000,000 kg) and King Kong (9,000,000 kg) account for almost all of the average; every other hero weighs 855 kg or less.

### bird-351: pass

There are **56** different superpowers among the ten tallest superheroes.

```sql
SELECT COUNT(DISTINCT sp.power_name) AS distinct_superpowers
FROM (
    SELECT TOP (10) WITH TIES id
    FROM dbo.superhero
    ORDER BY height_cm DESC
) AS t
INNER JOIN dbo.hero_power AS hp
    ON hp.hero_id = t.id
INNER JOIN dbo.superpower AS sp
    ON sp.id = hp.power_id;
```

### bird-352: pass

**171** characters from A-Bomb's publisher have no race listed.

```sql
SELECT COUNT(*) AS character_count
FROM dbo.superhero AS s
LEFT JOIN dbo.race AS r
    ON r.id = s.race_id
WHERE s.publisher_id IN (
        SELECT a.publisher_id
        FROM dbo.superhero AS a
        WHERE a.superhero_name = N'A-Bomb'
    )
    AND (r.race IS NULL OR r.race IN (N'-', N''))
```

"No race listed" covers both the `-` placeholder (170 characters) and a NULL race (1 character).

### bird-353: pass

Male God / Eternal heroes have an average of **16.18** superpowers each.

```sql
SELECT
    CAST(COUNT(hp.power_id) * 1.0 / NULLIF(COUNT(DISTINCT s.id), 0) AS decimal(10, 2)) AS avg_superpowers
FROM dbo.superhero AS s
INNER JOIN dbo.race AS r
    ON r.id = s.race_id
INNER JOIN dbo.gender AS g
    ON g.id = s.gender_id
LEFT JOIN dbo.hero_power AS hp
    ON hp.hero_id = s.id
WHERE r.race = N'God / Eternal'
    AND g.gender = N'Male';
```

This counts all 17 heroes, including 3 with no powers listed; leaving those out would give 19.64.

### bird-354: pass

The average is **9.1** superpowers per hero.

```sql
WITH IcePowers AS (
    SELECT DISTINCT hp2.power_id
    FROM dbo.superpower AS sp
    INNER JOIN dbo.hero_power AS hp1
        ON hp1.power_id = sp.id
    INNER JOIN dbo.hero_power AS hp2
        ON hp2.hero_id = hp1.hero_id
    WHERE sp.power_name = N'Cryokinesis'
),
HeroCounts AS (
    SELECT
        hp.hero_id,
        COUNT(DISTINCT hp.power_id) AS power_count
    FROM dbo.hero_power AS hp
    WHERE hp.hero_id IN (
        SELECT hp3.hero_id
        FROM dbo.hero_power AS hp3
        INNER JOIN IcePowers AS ip
            ON ip.power_id = hp3.power_id
    )
    GROUP BY hp.hero_id
)
SELECT CAST(ROUND(AVG(CAST(power_count AS decimal(10, 4))), 1) AS decimal(10, 1)) AS avg_superpowers
FROM HeroCounts;
```

### bird-355: pass

The average weight is **102 kg**.

```sql
SELECT CAST(ROUND(AVG(CAST(dc.weight_kg AS decimal(19, 4))), 0) AS int) AS avg_weight_kg
FROM dbo.superhero AS dc
INNER JOIN dbo.publisher AS p
    ON p.id = dc.publisher_id
WHERE p.publisher_name = 'DC Comics'
    AND dc.weight_kg > 0
    AND EXISTS (
        SELECT 1
        FROM dbo.superhero AS m
        INNER JOIN dbo.publisher AS mp
            ON mp.id = m.publisher_id
        WHERE mp.publisher_name = 'Marvel Comics'
            AND m.eye_colour_id = dc.eye_colour_id
    );
```

Unknown weight is taken to mean NULL or 0, because 54 DC heroes are stored with a weight of 0 kg and 14 with NULL.

### bird-356: pass

The average recorded height of A-Bomb's race (Human) is **181.2 cm**.

```sql
SELECT CAST(AVG(CAST(h.height_cm AS decimal(10, 4))) AS decimal(10, 1)) AS average_height_cm
FROM dbo.superhero AS h
WHERE h.race_id IN (
        SELECT a.race_id
        FROM dbo.superhero AS a
        WHERE a.superhero_name = N'A-Bomb'
    )
    AND h.height_cm > 0;
```

A height of 0 (36 heroes) is treated as not recorded and left out, as are the 7 NULL heights.

### bird-357: pass

The average weight is about 156,709.09 kg.

```sql
SELECT AVG(CAST(s.weight_kg AS decimal(19, 4))) AS avg_weight_kg
FROM dbo.superhero AS s
WHERE s.race_id IS NOT NULL
    AND s.weight_kg > 0
    AND NOT EXISTS (
        SELECT 1
        FROM dbo.superhero AS f
        INNER JOIN dbo.gender AS g
            ON g.id = f.gender_id
        WHERE f.race_id = s.race_id
            AND g.gender = N'Female'
    );
```

This treats a weight of 0 as not recorded, the same as NULL, and leaves out heroes with no race. The average is far above a typical hero's weight, so it must be driven by at least one extremely large recorded value.

### bird-358: pass

**7** publishers have released at least one hero taller than 200 cm.

```sql
SELECT COUNT(DISTINCT p.id) AS publisher_count
FROM dbo.superhero AS s
INNER JOIN dbo.publisher AS p
    ON p.id = s.publisher_id
WHERE s.height_cm > 200
    AND p.publisher_name <> '';
```

This leaves out the blank-named publisher entry (2 tall heroes), since you asked for real companies; counting it would give 8. The 7 do include "George Lucas" and "J. R. R. Tolkien", which the database lists as publishers although they are people.

### bird-359: pass

There are **358** Good superheroes not published by DC Comics.

```sql
SELECT COUNT(*) AS hero_count
FROM dbo.superhero AS s
INNER JOIN dbo.alignment AS a
    ON a.id = s.alignment_id
LEFT JOIN dbo.publisher AS p
    ON p.id = s.publisher_id
WHERE a.alignment = N'Good'
    AND (p.publisher_name <> N'DC Comics' OR p.publisher_name IS NULL);
```

This includes 17 heroes with no known publisher (3 NULL, 14 blank name); excluding them gives 341.

### bird-360: pass

The average weight of DC Comics superheroes is 101.9 kg, based on 156 superheroes with a known weight.

```sql
SELECT
    CAST(AVG(CAST(s.weight_kg AS decimal(19, 4))) AS decimal(10, 1)) AS average_weight_kg,
    COUNT(*) AS superhero_count
FROM dbo.superhero AS s
INNER JOIN dbo.publisher AS p
    ON p.id = s.publisher_id
WHERE p.publisher_name = N'DC Comics'
    AND s.weight_kg > 0;
```

Of the 224 DC Comics superheroes, I treated 68 as having an unknown weight: 14 are NULL and 54 are recorded as 0 kg, which I assumed is a placeholder.

### bird-361: pass

**382** of Marvel Comics' heroes (Blackwulf's publisher) have an eye colour that a hero from another publisher also has.

```sql
SELECT COUNT(*) AS hero_count
FROM dbo.superhero AS h
WHERE h.publisher_id IN (
        SELECT b.publisher_id
        FROM dbo.superhero AS b
        WHERE b.superhero_name = N'Blackwulf'
    )
    AND EXISTS (
        SELECT 1
        FROM dbo.superhero AS o
        INNER JOIN dbo.publisher AS p
            ON p.id = o.publisher_id
        WHERE o.eye_colour_id = h.eye_colour_id
            AND o.publisher_id <> h.publisher_id
            AND p.publisher_name <> N''
    )
```

This treats the catalogued value "No Colour" as an eye colour, which covers 47 of the heroes; excluding it would give 335. Heroes whose publisher is missing or has a blank name are not counted as a different publisher.

### bird-362: pass

Human is the most common race among Marvel Comics superheroes, with 84 and no ties.

```sql
SELECT TOP (1) WITH TIES
    r.race,
    COUNT(*) AS superhero_count
FROM dbo.superhero AS s
INNER JOIN dbo.race AS r
    ON r.id = s.race_id
WHERE s.publisher_id IN (
        SELECT cc.publisher_id
        FROM dbo.superhero AS cc
        WHERE cc.full_name = N'Charles Chandler'
    )
    AND r.race NOT IN (N'-', N'')
GROUP BY r.id, r.race
ORDER BY COUNT(*) DESC;
```

The race value `-` (170 Marvel superheroes) is treated as "no race recorded" and excluded.

### bird-363: pass

The average weight of the female heroes is **78.51 kg**.

```sql
SELECT CAST(AVG(CAST(s.weight_kg AS decimal(19, 4))) AS decimal(10, 2)) AS average_weight_kg
FROM dbo.superhero AS s
INNER JOIN dbo.gender AS g
    ON g.id = s.gender_id
WHERE g.gender = N'Female'
    AND s.weight_kg > 0;
```

I treated a weight of 0 as unknown (42 heroes) as well as NULL (17 heroes); counting the zeros as real weights would give about 60.78 kg.

### bird-364: pass

The average intelligence score is **85.9**, counting each hero once even if they have both powers.

```sql
SELECT CAST(AVG(CAST(ha.attribute_value AS decimal(10, 4))) AS decimal(10, 1)) AS avg_intelligence
FROM dbo.hero_attribute AS ha
INNER JOIN dbo.attribute AS a
    ON a.id = ha.attribute_id
WHERE a.attribute_name = N'Intelligence'
    AND EXISTS (
        SELECT 1
        FROM dbo.hero_power AS hp
        INNER JOIN dbo.superpower AS sp
            ON sp.id = hp.power_id
        WHERE hp.hero_id = ha.hero_id
            AND sp.power_name IN (N'Super Speed', N'Death Touch')
    );
```

### bird-365: pass

Male heroes average 7.87 superpowers and female heroes average 6.87, counting heroes with no power records as 0.

```sql
SELECT
    CAST(ROUND(AVG(CASE WHEN g.gender = 'Male' THEN 1.0 * COALESCE(hp.power_count, 0) END), 2) AS decimal(10, 2)) AS avg_powers_male,
    CAST(ROUND(AVG(CASE WHEN g.gender = 'Female' THEN 1.0 * COALESCE(hp.power_count, 0) END), 2) AS decimal(10, 2)) AS avg_powers_female
FROM dbo.superhero AS s
INNER JOIN dbo.gender AS g
    ON g.id = s.gender_id
LEFT JOIN (
    SELECT hero_id, COUNT(*) AS power_count
    FROM dbo.hero_power
    GROUP BY hero_id
) AS hp
    ON hp.hero_id = s.id
WHERE TRIM(s.full_name) LIKE '% %';
```

Assumption: a real full name is any `full_name` with at least two words, which excludes NULL, `-` and single names. This still lets in a few entries that aren't personal names, such as "Weapon XI" and "Cyberdyne Systems Series X Terminator". Removing the 11 I spotted would give 7.68 for males and 6.50 for females.

### bird-366: pass

Green-skinned villains average **194.20 cm** in height and **161.75 kg** in weight.

```sql
SELECT
    CAST(AVG(CAST(NULLIF(s.height_cm, 0) AS decimal(19, 4))) AS decimal(10, 2)) AS avg_height_cm,
    CAST(AVG(CAST(NULLIF(s.weight_kg, 0) AS decimal(19, 4))) AS decimal(10, 2)) AS avg_weight_kg
FROM dbo.superhero AS s
INNER JOIN dbo.colour AS c
    ON c.id = s.skin_colour_id
INNER JOIN dbo.alignment AS a
    ON a.id = s.alignment_id
WHERE c.colour = 'Green'
    AND a.alignment = 'Bad';
```

A value of 0 is treated as "not recorded": this leaves Swamp Thing out of both averages and Greedo out of the weight average only.

### bird-367: pass

George Lucas's heroes average **187.2 cm** in height and **83.0 kg** in weight.

```sql
SELECT
    CAST(AVG(CASE WHEN s.height_cm > 0 THEN CAST(s.height_cm AS decimal(10, 4)) END) AS decimal(10, 1)) AS avg_height_cm,
    CAST(AVG(CASE WHEN s.weight_kg > 0 THEN CAST(s.weight_kg AS decimal(10, 4)) END) AS decimal(10, 1)) AS avg_weight_kg
FROM dbo.superhero AS s
INNER JOIN dbo.publisher AS p
    ON p.id = s.publisher_id
WHERE p.publisher_name = N'George Lucas';
```

I treated 0 as unknown, as well as NULL, so of his 15 heroes, 13 count toward the height average and only 6 toward the weight average.

### bird-368: pass

The heroes who share at least one superpower with 3-D Man average 339.5 cm tall.

```sql
SELECT CAST(AVG(CAST(s.height_cm AS decimal(10,4))) AS decimal(10,1)) AS average_height_cm
FROM dbo.superhero AS s
WHERE s.height_cm > 0
    AND s.superhero_name <> N'3-D Man'
    AND EXISTS (
        SELECT 1
        FROM dbo.hero_power AS hp
        INNER JOIN dbo.hero_power AS dp
            ON dp.power_id = hp.power_id
        INNER JOIN dbo.superhero AS d
            ON d.id = dp.hero_id
        WHERE hp.hero_id = s.id
            AND d.superhero_name = N'3-D Man'
    );
```

I treated a height of 0 as unknown, as well as NULL: the superhero table has 155 zeros and 58 NULLs.

### bird-369: pass

The average weight is **121 kg** (120.5 before rounding).

```sql
SELECT CAST(ROUND(AVG(CAST(s.weight_kg AS decimal(10, 2))), 0) AS int) AS avg_weight_kg
FROM dbo.superhero AS s
WHERE s.weight_kg > 0
    AND EXISTS (
        SELECT 1
        FROM dbo.colour AS c
        WHERE c.id = s.skin_colour_id
            AND c.colour = 'Green'
    )
    AND EXISTS (
        SELECT 1
        FROM dbo.alignment AS a
        WHERE a.id = s.alignment_id
            AND a.alignment = 'Bad'
    )
    AND EXISTS (
        SELECT 1
        FROM dbo.hero_power AS hp
        INNER JOIN dbo.superpower AS p
            ON p.id = hp.power_id
        WHERE hp.hero_id = s.id
            AND p.power_name = 'Flight'
    );
```

This averages only two characters, Brainiac (135 kg) and Evilhawk (106 kg). Swamp Thing also matches, but his weight is recorded as 0, which I treated as never measured.

### bird-370: pass

The average recorded weight is **77.40 kg**.

```sql
SELECT CAST(AVG(CAST(s.weight_kg AS decimal(10, 2))) AS decimal(10, 2)) AS average_weight_kg
FROM dbo.superhero AS s
INNER JOIN dbo.publisher AS p
    ON p.id = s.publisher_id
WHERE p.publisher_name = 'George Lucas'
    AND s.weight_kg > 0
    AND EXISTS (
        SELECT 1
        FROM dbo.hero_power AS hp
        WHERE hp.hero_id = s.id
    );
```

I treated a weight of 0 as not recorded, as well as NULL, which leaves five heroes in the average.

### bird-371: pass

The average weight of good-aligned female superheroes with a known weight is **70.76 kg**.

```sql
SELECT
    CAST(AVG(CAST(s.weight_kg AS decimal(10, 2))) AS decimal(10, 2)) AS average_weight_kg
FROM dbo.superhero AS s
INNER JOIN dbo.gender AS g
    ON g.id = s.gender_id
INNER JOIN dbo.alignment AS a
    ON a.id = s.alignment_id
WHERE g.gender = N'Female'
    AND a.alignment = N'Good'
    AND s.weight_kg > 0;
```

I treated a weight of 0 (32 heroes) as unknown, along with NULL (16 heroes); counting the zeros would lower the average to 55.46 kg.

### bird-372: pass

**102** different superpowers are held by at least one male superhero with a recorded weight under 70 kg.

```sql
SELECT COUNT(DISTINCT hp.power_id) AS superpower_count
FROM dbo.superhero AS s
INNER JOIN dbo.gender AS g
    ON g.id = s.gender_id
INNER JOIN dbo.hero_power AS hp
    ON hp.hero_id = s.id
WHERE g.gender = N'Male'
    AND s.weight_kg > 0
    AND s.weight_kg < 70
```

I treated a weight of 0 as not recorded, along with NULL: 119 male heroes have 0, and the next lowest weight is 14 kg.

### bird-373: pass

The shortest human superhero has **brown** hair.

```sql
SELECT DISTINCT c.colour
FROM dbo.superhero AS s
INNER JOIN dbo.race AS r
    ON r.id = s.race_id
INNER JOIN dbo.colour AS c
    ON c.id = s.hair_colour_id
WHERE r.race = N'Human'
    AND s.height_cm = (
        SELECT MIN(s2.height_cm)
        FROM dbo.superhero AS s2
        INNER JOIN dbo.race AS r2
            ON r2.id = s2.race_id
        WHERE r2.race = N'Human'
            AND s2.height_cm > 0
    );
```

Heights stored as 0 (36 human heroes) or NULL (7) are both treated as unmeasured, and "human" means the race is exactly `Human`, not variants such as `Human / Radiation`.

### bird-374: pass

The answer is **18** superpowers.

```sql
SELECT MAX(p.power_count) AS max_power_count
FROM (
    SELECT TOP (1) WITH TIES
        s.id,
        (
            SELECT COUNT(DISTINCT sp.power_name)
            FROM dbo.hero_power AS hp
            INNER JOIN dbo.superpower AS sp
                ON sp.id = hp.power_id
            WHERE hp.hero_id = s.id
        ) AS power_count
    FROM dbo.superhero AS s
    WHERE s.weight_kg > 0
    ORDER BY s.weight_kg
) AS p;
```

I treated both NULL (64 heroes) and 0 kg (172 heroes) as weight not recorded.

### bird-375: pass

**16** neutral-alignment heroes have a known full name.

```sql
SELECT COUNT(*) AS neutral_heroes_with_full_name
FROM dbo.superhero AS s
INNER JOIN dbo.alignment AS a
    ON a.id = s.alignment_id
WHERE a.alignment = 'Neutral'
    AND s.full_name IS NOT NULL
    AND s.full_name NOT IN ('-', '');
```

I treated NULL (2 heroes) and the placeholder `-` (10 heroes) as unknown.

### bird-376: pass

```sql
SELECT
    s.superhero_name,
    s.full_name
FROM dbo.superhero AS s
INNER JOIN dbo.hero_attribute AS ha
    ON ha.hero_id = s.id
INNER JOIN dbo.attribute AS a
    ON a.id = ha.attribute_id
WHERE a.attribute_name = 'Speed'
    AND ha.attribute_value = (
        SELECT MAX(ha2.attribute_value)
        FROM dbo.hero_attribute AS ha2
        INNER JOIN dbo.attribute AS a2
            ON a2.id = ha2.attribute_id
        WHERE a2.attribute_name = 'Speed'
    )
    AND s.full_name NOT IN ('-', '')
ORDER BY s.superhero_name;
```

Unknown real names are stored as `-` or NULL, and both are excluded; heroes whose full name simply repeats their hero name (e.g. Bizarro) are kept.

### bird-377: pass

```sql
SELECT
    ec.colour AS eye_colour,
    SUM(CASE WHEN hc.colour = N'Brown' THEN 0 ELSE 1 END) AS hero_count
FROM dbo.superhero AS s
INNER JOIN dbo.colour AS ec
    ON ec.id = s.eye_colour_id
LEFT JOIN dbo.colour AS hc
    ON hc.id = s.hair_colour_id
GROUP BY ec.id, ec.colour
HAVING SUM(CASE WHEN hc.colour = N'Brown' THEN 1 ELSE 0 END) > 0
ORDER BY hero_count DESC, eye_colour;
```

"Not brown" here means any hair colour other than exactly `Brown`, so `No Colour`, `Brown/Black` and `Brown/White` count as not brown; `No Colour` also appears as an eye colour.

### bird-378: pass

**68.27%** of Marvel Comics superheroes with a documented full name are good.

```sql
SELECT
    CAST(100.0 * COUNT(CASE WHEN a.alignment = 'Good' THEN 1 END) / NULLIF(COUNT(*), 0) AS decimal(5, 2)) AS good_percentage
FROM dbo.superhero AS s
INNER JOIN dbo.publisher AS p
    ON p.id = s.publisher_id
LEFT JOIN dbo.alignment AS a
    ON a.id = s.alignment_id
WHERE p.publisher_name = 'Marvel Comics'
    AND s.full_name IS NOT NULL
    AND LTRIM(RTRIM(s.full_name)) NOT IN ('', '-');
```

The 63 Marvel heroes with a NULL full name and the 53 with the placeholder `-` are excluded as undocumented; single-word names such as "Thanos" or "Groot" are counted as documented.

### bird-379: pass

**64.39%** of Marvel Comics superheroes with at least one recorded superpower are classified as good.

```sql
SELECT
    CAST(100.0 * COUNT(CASE WHEN a.alignment = 'Good' THEN 1 END) / NULLIF(COUNT(*), 0) AS decimal(5, 2)) AS good_percentage
FROM dbo.superhero AS s
INNER JOIN dbo.publisher AS p
    ON p.id = s.publisher_id
LEFT JOIN dbo.alignment AS a
    ON a.id = s.alignment_id
WHERE p.publisher_name = 'Marvel Comics'
    AND EXISTS (
        SELECT 1
        FROM dbo.hero_power AS hp
        WHERE hp.hero_id = s.id
            AND hp.power_id IS NOT NULL
    );
```

Each hero is counted once, however many powers they have, and the 3 heroes with no recorded alignment are included in the total.

### bird-380: pass

The average weight is **282,411.79 kg**.

```sql
SELECT
    CAST(AVG(CAST(s.weight_kg AS decimal(19, 4))) AS decimal(19, 2)) AS avg_weight_kg
FROM dbo.superhero AS s
WHERE s.superhero_name <> N'3-D Man'
    AND s.weight_kg > 0
    AND EXISTS (
        SELECT 1
        FROM dbo.hero_power AS hp
        INNER JOIN dbo.hero_power AS dp
            ON dp.power_id = hp.power_id
        INNER JOIN dbo.superhero AS d
            ON d.id = dp.hero_id
        WHERE hp.hero_id = s.id
            AND d.superhero_name = N'3-D Man'
    );
```

I treated a weight of 0 as not recorded, along with NULL (172 heroes in the full table have 0). The average is also heavily inflated by extreme values: the table's largest weight is 90,000,000 kg, so it doesn't represent a typical hero.

### bird-381: pass

There are **122** more superheroes with 'No Colour' eyes than with blue eyes among those with no recorded weight.

```sql
SELECT
    COUNT(CASE WHEN c.colour = 'No Colour' THEN 1 END)
        - COUNT(CASE WHEN c.colour = 'Blue' THEN 1 END) AS no_colour_minus_blue
FROM dbo.superhero AS s
INNER JOIN dbo.colour AS c
    ON c.id = s.eye_colour_id
WHERE s.weight_kg IS NULL
    OR s.weight_kg = 0;
```

This treats a weight of 0 as not recorded, as well as NULL; counting only NULL weights would give 48.

### bird-382: pass

The male-to-female ratio is 0.22 (11 male patients to 50 female patients).

```sql
SELECT
    CAST(COUNT(DISTINCT CASE WHEN p.SEX = 'M' THEN p.ID END) AS float)
        / NULLIF(COUNT(DISTINCT CASE WHEN p.SEX = 'F' THEN p.ID END), 0) AS MaleToFemaleRatio
FROM dbo.Patient AS p
INNER JOIN dbo.Laboratory AS l
    ON l.ID = p.ID
WHERE (p.SEX = 'M' AND l.UA > 8.0)
    OR (p.SEX = 'F' AND l.UA > 6.5);
```

The 13 patients with a blank sex are excluded, since no limit applies to them.

### bird-383: pass

The average ALB is 4.0000 across 104 records with an ALB value.

```sql
SELECT ROUND(AVG(l.ALB), 4) AS AvgALB
FROM dbo.Laboratory AS l
INNER JOIN dbo.Patient AS p
    ON p.ID = l.ID
WHERE l.PLT > 400
    AND p.SEX = 'F'
    AND p.Diagnosis LIKE '%SLE%';
```

This includes patients with SLE alongside other diagnoses (for example "SLE, SJS"); counting only patients whose diagnosis is exactly "SLE" gives 3.9123.

### bird-384: FAIL: rows differ (1 expected, 1 returned)

**106** distinct patients had a triglyceride result of at least 200 and were older than 50 on 2026-10-09.

```sql
SELECT COUNT(DISTINCT p.ID) AS PatientCount
FROM dbo.Patient AS p
INNER JOIN dbo.Laboratory AS l
    ON l.ID = p.ID
WHERE l.TG >= 200
    AND p.Birthday <= '1975-10-09';
```

"Older than 50" is read as age in completed years above 50 (51 or more); counting anyone past their 50th birthday (`p.Birthday < '1976-10-09'`) gives 107.

```
expected:
107
got:
106
```

### bird-385: pass

```sql
SELECT
    p.ID,
    p.SEX,
    DATEDIFF(YEAR, p.Birthday, '2026-10-09')
        - CASE
            WHEN DATEADD(YEAR, DATEDIFF(YEAR, p.Birthday, '2026-10-09'), p.Birthday) > '2026-10-09' THEN 1
            ELSE 0
          END AS Age
FROM dbo.Patient AS p
WHERE EXISTS (
    SELECT 1
    FROM dbo.Laboratory AS l
    WHERE l.ID = p.ID
        AND l.GLU >= 180
        AND l.[T-CHO] < 250
)
ORDER BY p.ID;
```

Both conditions must be met in the same laboratory record.

### bird-386: pass

```sql
SELECT
    p.ID,
    DATEDIFF(YEAR, p.Birthday, '2026-10-09')
        - CASE
            WHEN DATEADD(YEAR, DATEDIFF(YEAR, p.Birthday, '2026-10-09'), p.Birthday) > '2026-10-09' THEN 1
            ELSE 0
        END AS Age
FROM dbo.Patient AS p
INNER JOIN dbo.Laboratory AS l
    ON l.ID = p.ID
WHERE l.HCT >= 52
GROUP BY p.ID, p.Birthday
HAVING COUNT(*) >= 2
ORDER BY p.ID;
```

### bird-387: FAIL: rows differ (1 expected, 1 returned)

**72.73%** of these patients are female (8 of 11).

```sql
SELECT
    CAST(100.0 * SUM(CASE WHEN p.SEX = 'F' THEN 1 ELSE 0 END) / NULLIF(COUNT(*), 0) AS decimal(5, 2)) AS FemalePercentage
FROM dbo.Patient AS p
WHERE p.Birthday <= DATEADD(YEAR, -56, '2026-10-09')
    AND EXISTS (
        SELECT 1
        FROM dbo.Laboratory AS l
        WHERE l.ID = p.ID
            AND l.PT >= 14
    );
```

"Older than 55" is read as aged 56 or more in completed years; counting anyone past their 55th birthday would give 75.00%. The 11 include one patient with a blank `SEX`; excluding that patient would give 80.00%.

```
expected:
75
got:
72.73
```

### bird-388: pass

**26** distinct patients have at least one positive CRP result and no recorded description.

```sql
SELECT COUNT(DISTINCT p.ID) AS PatientCount
FROM dbo.Patient AS p
INNER JOIN dbo.Laboratory AS l
    ON l.ID = p.ID
WHERE l.CRP LIKE N'%+%'
    AND p.Description IS NULL
```

This counts every plus-marked grade (`+`, `2+` to `6+`, `6+<`) as positive; purely numeric CRP values are not counted.

### bird-389: pass

**19** distinct female patients have a normal anti-Scl-70 result and no recorded symptom on any examination.

```sql
SELECT COUNT(*) AS PatientCount
FROM dbo.Patient AS p
WHERE p.SEX = N'F'
    AND EXISTS (
        SELECT 1
        FROM dbo.Laboratory AS l
        WHERE l.ID = p.ID
            AND l.SC170 IN (N'negative', N'0')
    )
    AND NOT EXISTS (
        SELECT 1
        FROM dbo.Examination AS e
        WHERE e.ID = p.ID
            AND e.Symptoms IS NOT NULL
    );
```

This includes 17 patients with no examination record at all; only 2 of the 19 have an examination on file.

### bird-390: pass

**35.90%** of these patients were inpatients (14 of 39).

```sql
SELECT
    CAST(100.0 * SUM(CASE WHEN p.Admission = N'+' THEN 1 ELSE 0 END) / NULLIF(COUNT(*), 0) AS decimal(5, 2)) AS InpatientPercentage
FROM dbo.Patient AS p
WHERE p.Birthday >= '1930-01-01'
    AND p.Birthday < '1941-01-01'
    AND EXISTS (
        SELECT 1
        FROM dbo.Laboratory AS l
        WHERE l.ID = p.ID
    );
```

Each patient is counted once. The 39 includes 3 patients with a blank admission status; excluding them would give 38.89% (14 of 36).

### bird-391: pass

```sql
WITH StrongestRnp AS (
    SELECT TOP (1) WITH TIES
        l.ID,
        l.[Date],
        l.[T-BIL]
    FROM dbo.Laboratory AS l
    WHERE TRY_CAST(l.RNP AS int) IS NOT NULL
    ORDER BY TRY_CAST(l.RNP AS int) DESC
)
SELECT TOP (1) WITH TIES
    s.[T-BIL],
    s.[Date],
    p.ID,
    p.SEX,
    p.Birthday
FROM StrongestRnp AS s
INNER JOIN dbo.Patient AS p
    ON p.ID = s.ID
WHERE s.[T-BIL] IS NOT NULL
ORDER BY s.[T-BIL] DESC;
```

`RNP` is stored as text, so it is compared as a number (highest is 256); a plain text sort would wrongly put "negative" on top.

### bird-392: pass

**594** patients born after 1 January 1960 never had a raised RNP result.

```sql
SELECT COUNT(*) AS PatientCount
FROM dbo.Patient AS p
WHERE p.Birthday > '19600101'
    AND NOT EXISTS (
        SELECT 1
        FROM dbo.Laboratory AS l
        WHERE l.ID = p.ID
            AND TRY_CAST(l.RNP AS float) > 10
    );
```

Be careful using this to show rarity: only 49 of the 603 patients in the group have any RNP result, and 9 of those 49 (about 18%) had a raised one. The other 554 were counted as never raised because they have no RNP result on record.

### bird-393: pass

Patient **4915498** had the highest anti-RNP titer, 256, with no ties.

```sql
SELECT DISTINCT TOP (1) WITH TIES
    p.ID,
    TRY_CAST(l.RNP AS int) AS RNP
FROM dbo.Patient AS p
INNER JOIN dbo.Laboratory AS l
    ON l.ID = p.ID
WHERE p.Admission = '-'
    AND TRY_CAST(l.RNP AS int) IS NOT NULL
    AND EXISTS (
        SELECT 1
        FROM dbo.Laboratory AS s
        WHERE s.ID = p.ID
            AND s.SSA NOT IN ('negative', '0')
    )
ORDER BY TRY_CAST(l.RNP AS int) DESC;
```

"Ever had" is read per patient, so the abnormal SSA and the highest RNP can be from different test dates, as they are for this patient. If both had to be on the same date, the answer would be patient 4840422 with a titer of 64.

### bird-394: pass

**1** patient diagnosed with MCTD alone has had both a normal platelet reading and an anti-RNP level above 5.

```sql
SELECT COUNT(*) AS PatientCount
FROM dbo.Patient AS p
WHERE p.Diagnosis = 'MCTD'
    AND EXISTS (
        SELECT 1
        FROM dbo.Laboratory AS l
        WHERE l.ID = p.ID
            AND l.PLT BETWEEN 100 AND 400
    )
    AND EXISTS (
        SELECT 1
        FROM dbo.Laboratory AS l
        WHERE l.ID = p.ID
            AND TRY_CAST(l.RNP AS float) > 5
    );
```

The two readings may come from different test dates. RNP is stored as text, so values like "negative" are treated as not above 5. Only 4 of the 35 MCTD-only patients have any lab records, so the count reflects limited data.

### bird-395: FAIL: rows differ (2 expected, 1 returned)

Never-examined patients average 11.13 laboratory test dates for females (F) and 12.56 for males (M).

```sql
SELECT
    ROUND(AVG(CASE WHEN p.SEX = 'F' THEN CAST(COALESCE(l.TestDates, 0) AS float) END), 2) AS AvgTestDatesF,
    ROUND(AVG(CASE WHEN p.SEX = 'M' THEN CAST(COALESCE(l.TestDates, 0) AS float) END), 2) AS AvgTestDatesM
FROM dbo.Patient AS p
LEFT JOIN (
    SELECT
        ID,
        COUNT(DISTINCT [Date]) AS TestDates
    FROM dbo.Laboratory
    GROUP BY ID
) AS l
    ON l.ID = p.ID
WHERE NOT EXISTS (
    SELECT 1
    FROM dbo.Examination AS e
    WHERE e.ID = p.ID
);
```

Patients with no laboratory records count as 0, which matters here: only 233 of 962 females and 46 of 194 males have any. Another 13 never-examined patients have a blank sex and are in neither average.

```
expected:
F | 11.13
M | 12.56
got:
11.13 | 12.56
```

### bird-396: pass

```sql
WITH Ranked AS (
    SELECT
        l.ID,
        l.[Date],
        l.DNA,
        RANK() OVER (ORDER BY TRY_CAST(l.DNA AS float) DESC) AS rnk
    FROM dbo.Laboratory AS l
    INNER JOIN dbo.Patient AS p
        ON p.ID = l.ID
    WHERE p.SEX = 'F'
        AND p.Admission = '+'
        AND TRY_CAST(l.DNA AS float) IS NOT NULL
)
SELECT
    ID,
    [Date],
    DNA
FROM Ranked
WHERE rnk = 1
ORDER BY ID, [Date];
```

`DNA` is stored as text, so it is ranked by its numeric value. Three female patients have the malformed admission code `+(` and are excluded; this doesn't change the result, because the record returned is the only one with the highest level in the whole table.

### bird-397: pass

**7** such patients were admitted to the hospital (`+`) and **4** were followed at the outpatient clinic (`-`).

```sql
SELECT p.Admission, COUNT(*) AS PatientCount
FROM dbo.Patient AS p
WHERE p.Admission IN (N'+', N'-')
    AND EXISTS (
        SELECT 1
        FROM dbo.Laboratory AS l
        WHERE l.ID = p.ID
            AND TRY_CAST(l.RNP AS float) > 16
    )
GROUP BY p.Admission
ORDER BY p.Admission;
```

One more patient has an RNP above 16 but a blank `Admission` value, so they are not counted in either setting. Text results such as "negative" are treated as not above 16.

### bird-398: pass

**2** outpatient-clinic patients have both an abnormal hematocrit reading and an anti-ribonuclear protein reading above 16.

```sql
SELECT COUNT(*) AS PatientCount
FROM dbo.Patient AS p
WHERE p.Admission = N'-'
    AND EXISTS (
        SELECT 1
        FROM dbo.Laboratory AS h
        WHERE h.ID = p.ID
            AND (h.HCT <= 29 OR h.HCT >= 52)
    )
    AND EXISTS (
        SELECT 1
        FROM dbo.Laboratory AS r
        WHERE r.ID = p.ID
            AND TRY_CAST(r.RNP AS float) > 16
    );
```

`RNP` is stored as text, so `TRY_CAST` turns "negative" results into NULL, which never count as above 16. The 34 patients with a blank `Admission` value are not counted as outpatients.

### bird-399: pass

The highest anti-RNP value on record for outpatient clinic patients is **256**.

```sql
SELECT MAX(TRY_CAST(l.RNP AS int)) AS HighestRNP
FROM dbo.Laboratory AS l
INNER JOIN dbo.Patient AS p
    ON p.ID = l.ID
WHERE p.Admission = N'-'
```

RNP is stored as text, so it is compared as a number here, and results recorded as "negative" are ignored.

### bird-400: FAIL: rows differ (1 expected, 1 returned)

Of the 38 patients with exactly this overlap, **5** have had at least one normal platelet result and **33** never have (including those with no laboratory results).

```sql
WITH Diagnoses AS (
    SELECT
        p.ID,
        TRIM(s.value) COLLATE DATABASE_DEFAULT AS Disease
    FROM dbo.Patient AS p
    CROSS APPLY STRING_SPLIT(
        REPLACE(
            TRANSLATE(p.Diagnosis COLLATE Latin1_General_100_BIN2, NCHAR(11) + NCHAR(29), N',,'),
            N'  ', N','
        ), N','
    ) AS s
),
OverlapPatients AS (
    SELECT d.ID
    FROM Diagnoses AS d
    WHERE d.Disease <> N''
        AND d.Disease NOT LIKE N'%susp%'
    GROUP BY d.ID
    HAVING COUNT(DISTINCT d.Disease) = 2
        AND COUNT(CASE WHEN d.Disease NOT IN (N'RA', N'SJS') THEN 1 END) = 0
),
PatientFlags AS (
    SELECT
        o.ID,
        CASE WHEN EXISTS (
            SELECT 1
            FROM dbo.Laboratory AS l
            WHERE l.ID = o.ID
                AND l.PLT > 100
                AND l.PLT < 400
        ) THEN 1 ELSE 0 END AS HasNormalPlatelet
    FROM OverlapPatients AS o
)
SELECT
    COUNT(CASE WHEN f.HasNormalPlatelet = 1 THEN 1 END) AS PatientsWithNormalPlatelet,
    COUNT(CASE WHEN f.HasNormalPlatelet = 0 THEN 1 END) AS PatientsNeverNormalPlatelet
FROM PatientFlags AS f;
```

Suspected diseases are ignored, so the 38 include one patient recorded as `RA, SJS, SLE susp` and one whose record lists SJS both as suspected and as confirmed.

```
expected:
5 | 30
got:
5 | 33
```

### bird-401: pass

```sql
SELECT ROUND(AVG(l.TP - 8.5), 3) AS AvgTPDeviation
FROM dbo.Laboratory AS l
INNER JOIN dbo.Patient AS p
    ON p.ID = l.ID
WHERE p.SEX = N'F'
    AND l.TP > 8.5
    AND EXISTS (
        SELECT 1
        FROM dbo.Examination AS e
        WHERE e.ID = p.ID
            AND e.Diagnosis LIKE N'%SLE%'
    );
```

The average deviation is **0.156**, but it rests on only 9 records from 2 patients. The `LIKE` filter also matches "SLE susp" and "JRA->SLE", but no patient with those diagnoses has a TP above 8.5, so they don't affect the figure.

### bird-402: pass

**50.0%** of patients diagnosed with psoriatic arthritis were born in 1960 or later (1 of only 2 such patients).

```sql
SELECT
    CAST(100.0 * SUM(CASE WHEN p.Birthday >= '1960-01-01' THEN 1 ELSE 0 END)
        / NULLIF(COUNT(*), 0) AS decimal(5, 1)) AS PercentBorn1960OrLater
FROM dbo.Patient AS p
WHERE p.Diagnosis = N'Psoriatic arthritis';
```

### bird-403: pass

Of the patients with at least one albumin measurement below 3.5, 64 are female and 14 are male.

```sql
SELECT
    p.SEX,
    COUNT(DISTINCT p.ID) AS PatientCount
FROM dbo.Patient AS p
INNER JOIN dbo.Laboratory AS l
    ON l.ID = p.ID
WHERE l.ALB < 3.5
    AND p.SEX IN (N'F', N'M')
GROUP BY p.SEX
ORDER BY p.SEX;
```

Each patient is counted once, even with several low results.

### bird-404: pass

**5.49%** of women with an available anti-ribonuclear protein result had a clearly elevated one (5 of 91).

```sql
SELECT
    CAST(
        100.0 * COUNT(DISTINCT CASE WHEN TRY_CAST(l.RNP AS int) > 64 THEN l.ID END)
        / NULLIF(COUNT(DISTINCT l.ID), 0)
    AS decimal(5, 2)) AS ElevatedRnpPercentage
FROM dbo.Patient AS p
INNER JOIN dbo.Laboratory AS l
    ON l.ID = p.ID
WHERE p.SEX = 'F'
    AND l.RNP IS NOT NULL;
```

This counts patients, not tests: a woman tested several times counts once, and as elevated if any of her results exceeded 1:64. Counting individual tests instead would give 6 of 127 (4.72%).

### bird-405: pass

The average age in 1999 was about 42.4 years, across 22 patients.

```sql
SELECT AVG(CAST(1999 - YEAR(p.Birthday) AS float)) AS AverageAge
FROM dbo.Patient AS p
WHERE EXISTS (
    SELECT 1
    FROM dbo.Laboratory AS l
    WHERE l.ID = p.ID
        AND l.[U-PRO] IN (N'3', N'4', N'300', N'>=300', N'>=1000')
);
```

Each patient counts once, however many qualifying tests they had. The listed values are all the `U-PRO` codes in the data that mean grade 3 or 4, or 300 and above.

### bird-406: pass

Of the patients with an anti-ribonuclear protein (RNP) result above 32, 12 were women and none were men.

```sql
SELECT
    COUNT(CASE WHEN p.SEX = 'F' THEN 1 END) AS Women,
    COUNT(CASE WHEN p.SEX = 'M' THEN 1 END) AS Men
FROM dbo.Patient AS p
WHERE EXISTS (
    SELECT 1
    FROM dbo.Laboratory AS l
    WHERE l.ID = p.ID
        AND TRY_CAST(l.RNP AS float) > 32
);
```

`RNP` is stored as text, so it is compared as a number; the non-numeric value `negative` does not count as above 32.

### bird-407: pass

The youngest age is 18.

```sql
SELECT MIN(DATEDIFF(YEAR, p.Birthday, l.[Date])) AS YoungestAge
FROM dbo.Laboratory AS l
INNER JOIN dbo.Patient AS p
    ON p.ID = l.ID
WHERE TRY_CAST(l.RNP AS int) >= 64;
```

### bird-408: pass

There are 56 laboratory tests recorded for the psoriatic arthritis patients, and 1 of the 2 patients has none.

```sql
SELECT
    COUNT(l.ID) AS TotalLaboratoryTests,
    COUNT(DISTINCT CASE WHEN l.ID IS NULL THEN p.ID END) AS PatientsWithoutLaboratoryTests
FROM dbo.Patient AS p
LEFT JOIN dbo.Laboratory AS l
    ON l.ID = p.ID
WHERE p.Diagnosis = N'Psoriatic arthritis';
```

Each `Laboratory` row (one patient on one date) is counted as one test, not each individual measurement in it.

### bird-409: pass

**3 patients** showed thrombosis at an examination in 1997.

```sql
SELECT COUNT(DISTINCT e.ID) AS PatientCount
FROM dbo.Examination AS e
WHERE e.[Examination Date] >= '19970101'
    AND e.[Examination Date] < '19980101'
    AND e.Thrombosis > 0;
```

This counts any grade above 0 as thrombosis. One more positive 1997 examination has no patient ID, so it is not included.

### bird-410: pass

The most frequent symptom is **CNS lupus**, though it appears in only 2 episodes, against 1 for each other symptom.

```sql
SELECT TOP (1)
    e.Symptoms
FROM dbo.Examination AS e
INNER JOIN dbo.Patient AS p
    ON p.ID = e.ID
WHERE p.Diagnosis LIKE '%SLE%'
    AND e.Thrombosis > 0
    AND e.Symptoms IS NOT NULL
GROUP BY e.Symptoms
ORDER BY COUNT(*) DESC, e.Symptoms ASC;
```

I counted any `Thrombosis` value above 0 as a thrombotic episode and took the SLE diagnosis from `dbo.Patient`, so examinations with no patient ID are excluded.

### bird-411: FAIL: rows differ (1 expected, 1 returned)

**50.00%** of thrombosis patients (6 of 12) had SLE in their examination-visit diagnosis.

```sql
SELECT
    CAST(100.0 * COUNT(CASE WHEN e.Diagnosis LIKE '%SLE%' THEN 1 END)
        / NULLIF(COUNT(*), 0) AS decimal(5, 2)) AS SLE_Percentage
FROM dbo.Examination AS e
WHERE e.Thrombosis > 0;
```

For your write-up, these choices affect the figure:
- **Thrombosis:** I counted any degree above 0 (1, 2 or 3) as thrombosis.
- **SLE:** Combined diagnoses count as SLE ("SLE+PH", "SLE+Psy"). Counting only the exact entry "SLE" gives 4 of 12 (33.33%).
- **Missing patient IDs:** 5 of the 12 records have no ID, so I counted each record as one patient. Using only records with an ID gives 4 of 7 (57.14%).
- **Missing diagnosis:** One thrombosis record has no examination diagnosis. It stays in the denominator as non-SLE.

```
expected:
57.14
got:
50
```

### bird-412: pass

The average delay is **1,616 days** (about 4.4 years).

```sql
SELECT
    CAST(ROUND(AVG(CAST(DATEDIFF(DAY, p.[First Date], e.FirstExam) AS decimal(19, 4))), 0) AS int) AS AvgDelayDays
FROM dbo.Patient AS p
INNER JOIN (
    SELECT
        ID,
        MIN([Examination Date]) AS FirstExam
    FROM dbo.Examination
    GROUP BY ID
) AS e
    ON e.ID = p.ID
WHERE p.Admission LIKE N'%+%'
```

This covers only the 20 admitted patients (of either sex) who have both dates. It includes patient 2803470, whose examination is recorded 315 days before the first visit; without that patient the average would be 1,718.

### bird-413: pass

In 1994, 80 female patients and 16 male patients had at least one GOT result in the normal range (below 60).

```sql
SELECT
    p.SEX,
    COUNT(DISTINCT p.ID) AS PatientCount
FROM dbo.Patient AS p
INNER JOIN dbo.Laboratory AS l
    ON l.ID = p.ID
WHERE l.GOT < 60
    AND l.[Date] >= '1994-01-01'
    AND l.[Date] < '1995-01-01'
    AND p.SEX IN ('F', 'M')
GROUP BY p.SEX
ORDER BY p.SEX;
```

Each patient is counted once, even if other GOT results that year were 60 or higher.

### bird-414: pass

```sql
SELECT
    p.ID,
    DATEDIFF(YEAR, p.Birthday, '2026-10-09')
        - CASE
              WHEN DATEADD(YEAR, DATEDIFF(YEAR, p.Birthday, '2026-10-09'), p.Birthday) > '2026-10-09' THEN 1
              ELSE 0
          END AS Age
FROM dbo.Patient AS p
WHERE EXISTS (
    SELECT 1
    FROM dbo.Laboratory AS l
    WHERE l.ID = p.ID
        AND l.LDH > 600
        AND l.LDH < 800
        AND TRY_CAST(REPLACE(l.[U-PRO], '>=', '') AS int) >= 300
)
ORDER BY p.ID;
```

Plain values of 1–4 in `U-PRO` look like dipstick grades but are read as mg/dL, as you specified; the only such result within the LDH range is a "2" for patient 2343945, who is not listed.

### bird-415: pass

There are **23** more women than men among RA patients with a normal urea nitrogen result.

```sql
SELECT
    COUNT(CASE WHEN p.SEX = 'F' THEN 1 END) - COUNT(CASE WHEN p.SEX = 'M' THEN 1 END) AS WomenMinusMen
FROM dbo.Patient AS p
WHERE p.Diagnosis = 'RA'
    AND EXISTS (
        SELECT 1
        FROM dbo.Laboratory AS l
        WHERE l.ID = p.ID
            AND l.UN < 30
    );
```

This counts each patient once if they had at least one UN result below 30, and includes only patients whose diagnosis is exactly "RA", not combinations such as "RA, SJS".

### bird-416: pass

Men run out of range about five times as often as women: 3.5% of men (7 of 202) versus 0.7% of women (7 of 1,023).

```sql
SELECT
    p.SEX AS Sex,
    COUNT(l.ID) AS PatientsOutOfRange,
    COUNT(*) AS TotalPatients,
    CAST(100.0 * COUNT(l.ID) / COUNT(*) AS decimal(5, 1)) AS PercentOutOfRange
FROM dbo.Patient AS p
LEFT JOIN (
    SELECT DISTINCT ID
    FROM dbo.Laboratory
    WHERE CRE >= 1.5
) AS l
    ON l.ID = p.ID
WHERE p.SEX IN ('M', 'F')
GROUP BY p.SEX
ORDER BY p.SEX;
```

The 13 patients with a blank sex are excluded. Patients with no creatinine result count in the totals, so these shares understate the rate among patients actually tested.

### bird-417: pass

```sql
WITH Ranked AS (
    SELECT
        p.Admission,
        p.ID,
        l.[T-CHO],
        RANK() OVER (PARTITION BY p.Admission ORDER BY l.[T-CHO] DESC) AS rnk
    FROM dbo.Patient AS p
    INNER JOIN dbo.Laboratory AS l
        ON l.ID = p.ID
    WHERE p.Admission IN (N'+', N'-')
        AND l.[T-CHO] IS NOT NULL
)
SELECT
    [T-CHO],
    Admission,
    ID
FROM Ranked
WHERE rnk = 1
GROUP BY
    [T-CHO],
    Admission,
    ID
ORDER BY
    CASE Admission WHEN N'+' THEN 1 ELSE 2 END,
    ID;
```

Patients whose admission status is blank or recorded as `+(` are excluded; none of them has a reading above either group's maximum.

### bird-418: pass

```sql
WITH Ranked AS (
    SELECT
        p.ID,
        l.RNP,
        DENSE_RANK() OVER (ORDER BY TRY_CAST(l.RNP AS int) DESC) AS rnk
    FROM dbo.Patient AS p
    INNER JOIN dbo.Laboratory AS l
        ON l.ID = p.ID
    WHERE p.[First Date] >= '19910101'
        AND p.[First Date] < '19920101'
        AND TRY_CAST(l.RNP AS int) IS NOT NULL
)
SELECT DISTINCT
    ID,
    RNP
FROM Ranked
WHERE rnk = 1
ORDER BY ID;
```

RNP is stored as text, so it is ranked as a number; each patient is listed once even if the top level was recorded more than once.

### bird-419: pass

The average hematocrit was 41.6, across the five 1991 tests with proteinuria of at least 300 mg/dL (four reported as `300`, one as `>=300`).

```sql
SELECT
    AVG(l.HCT) AS AvgHematocrit
FROM dbo.Laboratory AS l
WHERE l.[Date] >= '19910101'
    AND l.[Date] < '19920101'
    AND TRY_CAST(REPLACE(l.[U-PRO], '>=', '') AS int) >= 300;
```

Four of the five tests come from one patient (ID 4425292, hematocrit 43.2 to 44.8) and the other patient's reading was 32.1, so this average is weak evidence either way on anemia.

### bird-420: pass

13 patients were admitted to the hospital and 1 was followed at the outpatient clinic.

```sql
SELECT
    COUNT(CASE WHEN p.Admission = '+' THEN 1 END) AS Admitted,
    COUNT(CASE WHEN p.Admission = '-' THEN 1 END) AS Outpatient
FROM dbo.Patient AS p
WHERE p.Diagnosis = 'SLE'
    AND EXISTS (
        SELECT 1
        FROM dbo.Laboratory AS l
        WHERE l.ID = p.ID
            AND (
                TRY_CAST(REPLACE(l.[U-PRO], '>=', '') AS int) >= 30
                OR l.[U-PRO] LIKE '%(30)'
                OR l.[U-PRO] LIKE '%(100)'
            )
    );
```

- **Matching rule:** a patient counts once if any lab result on record was 30 or higher, including entries such as `>=300` and `±1(30)`. "Only SLE" is taken from the diagnosis in `dbo.Patient`.
- **Missing care setting:** one more patient meets the criteria but has a blank `Admission` value, so they are in neither count.
- **Possible undercount:** many `U-PRO` results are recorded as 1 to 4, which may be dipstick grades (1+ to 4+). I read them literally as below 30, so patients with only those results are excluded. Please confirm this with the department.

### bird-421: pass

**128** outpatient-clinic patients have a normal Rheumatoid Factor and no positive coagulation measure.

```sql
SELECT COUNT(*) AS PatientCount
FROM dbo.Patient AS p
WHERE p.Admission = '-'
    AND EXISTS (
        SELECT 1
        FROM dbo.Laboratory AS l
        WHERE l.ID = p.ID
            AND l.RA IN ('-', '+-')
    )
    AND NOT EXISTS (
        SELECT 1
        FROM dbo.Examination AS e
        WHERE e.ID = p.ID
            AND (e.KCT = '+' OR e.RVVT = '+' OR e.LAC = '+')
    );
```

This counts a patient as having a normal Rheumatoid Factor (column `RA`) if at least one lab result is normal, even if other results were abnormal.

### bird-422: pass

```sql
WITH LastSample AS (
    SELECT
        l.ID,
        MAX(l.[Date]) AS LastDate
    FROM dbo.Laboratory AS l
    GROUP BY l.ID
),
LastScl70 AS (
    SELECT
        l.ID,
        l.SC170,
        ROW_NUMBER() OVER (PARTITION BY l.ID ORDER BY l.[Date] DESC) AS rn
    FROM dbo.Laboratory AS l
    WHERE l.SC170 IS NOT NULL
)
SELECT s.ID
FROM LastSample AS s
INNER JOIN LastScl70 AS r
    ON r.ID = s.ID
    AND r.rn = 1
WHERE s.LastDate > '19970101'
    AND r.SC170 IN (N'negative', N'0')
ORDER BY s.ID;
```

Assumption: the most recent anti-Scl-70 result is the latest non-NULL one, which may come from an earlier sample than the patient's most recent one.

### bird-423: pass

**15 patients** have both an abnormal anti-SSA result and a positive proteinuria finding somewhere in their record.

```sql
SELECT COUNT(DISTINCT s.ID) AS PatientCount
FROM dbo.Laboratory AS s
WHERE s.SSA NOT IN (N'negative', N'0')
    AND EXISTS (
        SELECT 1
        FROM dbo.Laboratory AS u
        WHERE u.ID = s.ID
            AND u.[U-PRO] NOT IN (N'-', N'0')
    );
```

Trace proteinuria (`TR`) counts as positive under your definition; excluding it would give 11. The unclear codes `%%` and `-15` also count as positive, but leaving them out still gives 15.

### bird-424: pass

**3** female patients have at least one anti-DNA level below 8.

```sql
SELECT COUNT(DISTINCT p.ID) AS FemalePatientCount
FROM dbo.Patient AS p
INNER JOIN dbo.Laboratory AS l
    ON l.ID = p.ID
WHERE p.SEX = 'F'
    AND TRY_CAST(l.DNA AS float) < 8;
```

This uses the `DNA` column, which is stored as text and so is cast to a number; the other anti-DNA column, `DNA-II`, is empty for every visit.

### bird-425: FAIL: rows differ (1 expected, 1 returned)

**105** admitted patients never had an alkaliphosphatase level of 300 or more.

```sql
SELECT COUNT(*) AS PatientCount
FROM dbo.Patient AS p
WHERE p.Admission <> '-'
    AND EXISTS (
        SELECT 1
        FROM dbo.Laboratory AS l
        WHERE l.ID = p.ID
            AND l.ALP IS NOT NULL
    )
    AND NOT EXISTS (
        SELECT 1
        FROM dbo.Laboratory AS l
        WHERE l.ID = p.ID
            AND l.ALP >= 300
    );
```

This follows your "anything other than '-'" rule, so it includes 9 patients whose admission status is blank (counting only '+' gives 96). It leaves out 395 admitted patients with no recorded alkaliphosphatase result.

```
expected:
500
got:
105
```

### bird-426: pass

The highest anti-RNP level recorded with a normal creatinine is **256**.

```sql
SELECT MAX(TRY_CAST(l.RNP AS int)) AS HighestRNP
FROM dbo.Laboratory AS l
WHERE l.CRE < 1.5;
```

`RNP` is stored as text, so it is converted to a number and "negative" results are ignored; creatinine and RNP are taken from the same lab record.

### bird-427: pass

```sql
SELECT
    CASE p.SEX WHEN 'F' THEN 'female' WHEN 'M' THEN 'male' END AS Sex,
    COUNT(DISTINCT l.ID) AS SevereAnemiaPatients
FROM dbo.Patient AS p
LEFT JOIN dbo.Laboratory AS l
    ON l.ID = p.ID
    AND l.HGB < 7.0
WHERE p.SEX IN ('F', 'M')
GROUP BY p.SEX
ORDER BY Sex;
```

13 patients have a blank sex and are left out; one of them also had severe anemia.

### bird-428: pass

```sql
WITH Ranked AS (
    SELECT
        l.ID,
        l.[Date],
        l.RNP,
        RANK() OVER (ORDER BY TRY_CAST(l.RNP AS float) DESC) AS rnk
    FROM dbo.Laboratory AS l
    WHERE l.GOT >= 60
        AND TRY_CAST(l.RNP AS float) IS NOT NULL
)
SELECT
    ID,
    [Date],
    RNP
FROM Ranked
WHERE rnk = 1
ORDER BY ID, [Date];
```

`RNP` is stored as text, so it is compared as a number; the non-numeric value "negative" and NULLs are ignored.

### bird-429: pass

**4** patients are eligible, but 3 of them qualify only because of fibrinogen values that look unreliable.

```sql
SELECT COUNT(DISTINCT p.ID) AS EligiblePatients
FROM dbo.Patient AS p
INNER JOIN dbo.Laboratory AS l
    ON l.ID = p.ID
WHERE p.Birthday > '1980-01-01'
    AND (
        l.FG < 150
        OR l.FG > 450
        OR l.[U-PRO] IN ('3', '4')
        OR TRY_CAST(REPLACE(l.[U-PRO], '>=', '') AS int) >= 300
    );
```

All 455 fibrinogen results in the table fall between 23.8 and 106.5, so every patient tested counts as abnormal. Check the units or column mapping of `FG` before relying on this count; severe proteinuria alone gives 1 patient.

### bird-430: pass

```sql
SELECT
    CASE p.Admission
        WHEN '+' THEN 'admitted to the hospital'
        WHEN '-' THEN 'followed at the outpatient clinic'
    END AS PatientGroup,
    COUNT(CASE WHEN l.LDH < 500 THEN 1 END) AS NormalLDHMeasurements
FROM dbo.Patient AS p
LEFT JOIN dbo.Laboratory AS l
    ON l.ID = p.ID
WHERE p.Admission IN ('+', '-')
GROUP BY p.Admission
ORDER BY CASE p.Admission WHEN '+' THEN 1 ELSE 2 END;
```

37 patients are in neither group because their Admission value is blank (34) or `+(` (3).

### bird-431: pass

3 patients with no recorded sex have at least one laboratory result, and 0 of them have a result showing elevated total bilirubin.

```sql
SELECT
    COUNT(DISTINCT p.ID) AS PatientsWithLabResult,
    COUNT(DISTINCT CASE WHEN l.[T-BIL] >= 2.0 THEN p.ID END) AS PatientsWithElevatedBilirubin
FROM dbo.Patient AS p
INNER JOIN dbo.Laboratory AS l
    ON l.ID = p.ID
WHERE p.SEX IS NULL
    OR LTRIM(RTRIM(p.SEX)) = N'';
```

Missing sex is stored as an empty string in this table, not NULL, so the filter covers both. The 0 is a real result: all three patients had bilirubin measured, and the highest value was 1.1.

### bird-432: pass

**5** admitted female patients born between 1945 and 1989 have an ANA examination with the pattern exactly P.

```sql
SELECT COUNT(*) AS PatientCount
FROM dbo.Patient AS p
WHERE p.SEX = N'F'
    AND p.Birthday >= '1945-01-01'
    AND p.Birthday < '1990-01-01'
    AND p.Admission LIKE N'+%'
    AND EXISTS (
        SELECT 1
        FROM dbo.Examination AS e
        WHERE e.ID = p.ID
            AND e.[ANA Pattern] = N'P'
    );
```

The count includes one patient whose admission mark is recorded as `+(` rather than `+`, following your "starting with a plus" rule; counting only an exact `+` would give 4.

### bird-433: pass

```sql
WITH PatientRnp AS (
    SELECT
        p.ID,
        p.SEX,
        MAX(TRY_CAST(l.RNP AS int)) AS MaxRNP
    FROM dbo.Patient AS p
    INNER JOIN dbo.Laboratory AS l
        ON l.ID = p.ID
    WHERE p.Admission = '-'
        AND EXISTS (
            SELECT 1
            FROM dbo.Laboratory AS h
            WHERE h.ID = p.ID
                AND h.HGB < 10
        )
    GROUP BY
        p.ID,
        p.SEX
)
SELECT
    r.ID,
    r.SEX,
    r.MaxRNP
FROM PatientRnp AS r
WHERE r.MaxRNP = (SELECT MAX(MaxRNP) FROM PatientRnp)
ORDER BY r.ID;
```

`RNP` is stored as text, so it is compared as a number and "negative" results are ignored. "Highest" means the highest level among these anemic outpatients, on any of their lab dates.

### bird-434: pass

**6** patients have a first laboratory record with GOT below 60 and RNP above 10.

```sql
WITH FirstLab AS (
    SELECT
        l.ID,
        l.GOT,
        l.RNP,
        ROW_NUMBER() OVER (PARTITION BY l.ID ORDER BY l.[Date]) AS rn
    FROM dbo.Laboratory AS l
)
SELECT COUNT(*) AS PatientCount
FROM FirstLab AS f
WHERE f.rn = 1
    AND f.GOT < 60
    AND TRY_CAST(f.RNP AS float) > 10;
```

RNP is stored as text, so it is converted to a number; "negative" and missing values are not counted as elevated.

### bird-435: pass

```sql
WITH RankedTests AS (
    SELECT
        l.ID,
        l.[Date],
        l.[U-PRO],
        ROW_NUMBER() OVER (PARTITION BY l.ID ORDER BY l.[Date] DESC) AS rn
    FROM dbo.Laboratory AS l
    WHERE l.[U-PRO] IS NOT NULL
)
SELECT
    p.ID,
    p.SEX,
    r.[Date],
    r.[U-PRO]
FROM RankedTests AS r
INNER JOIN dbo.Patient AS p
    ON p.ID = r.ID
WHERE r.rn = 1
ORDER BY p.ID;
```

Any non-NULL `U-PRO` counts as a test, so `-` and `TR` results are included, as is the unreadable value `%%` (the latest result for patient 933793, for example).

### bird-436: pass

```sql
SELECT DISTINCT p.ID
FROM dbo.Patient AS p
INNER JOIN dbo.Laboratory AS l
    ON l.ID = p.ID
WHERE p.Admission = N'-'
    AND l.CPK < 250
    AND TRY_CAST(l.RNP AS decimal(10, 2)) > 4
ORDER BY p.ID;
```

This assumes both values must come from the same lab test date; outpatients 4013163 and 4840422 have a high anti-RNP result but no CPK recorded on those dates, so they are not included.

### bird-437: pass

**4** patients have a positive RNP result and no thrombosis.

```sql
SELECT COUNT(DISTINCT L.ID) AS PatientCount
FROM dbo.Laboratory AS L
INNER JOIN dbo.Examination AS E
    ON E.ID = L.ID
WHERE TRY_CAST(L.RNP AS float) > 0
    AND E.Thrombosis = 0;
```

RNP is stored as text and includes the value `negative`, which `TRY_CAST` correctly excludes. Patients with a positive RNP but no recorded thrombosis degree are not counted.

### bird-438: pass

```sql
SELECT TOP (3)
    p.Birthday
FROM dbo.Patient AS p
INNER JOIN dbo.Laboratory AS l
    ON l.ID = p.ID
WHERE l.GPT < 60
    AND EXISTS (
        SELECT 1
        FROM dbo.Laboratory AS r
        WHERE r.ID = p.ID
            AND TRY_CAST(r.RNP AS float) >= 16
    )
GROUP BY p.ID, p.Birthday
ORDER BY MAX(l.GPT) DESC, p.ID;
```

This ignores GPT results of 60 or higher rather than excluding the patients who had them: the first and third patients also had abnormal results (peaks of 227 and 80). If "stayed in the normal range" means never reaching 60, replace `WHERE l.GPT < 60 AND EXISTS` with `WHERE EXISTS` and add `HAVING MAX(l.GPT) < 60` after the `GROUP BY`, which gives a different three patients.

### bird-439: pass

**3** female patients had a prothrombin time below 14 seconds and an anti-ribonuclear protein level of 16 or higher in the same laboratory record.

```sql
SELECT COUNT(DISTINCT p.ID) AS FemalePatientCount
FROM dbo.Patient AS p
INNER JOIN dbo.Laboratory AS l
    ON l.ID = p.ID
WHERE p.SEX = N'F'
    AND l.PT < 14
    AND TRY_CAST(l.RNP AS decimal(10, 2)) >= 16;
```

`RNP` is stored as text, so non-numeric results such as "negative" are not counted as elevated.

### bird-440: pass

The patient was 20 years old at the test date, with a diagnosis of SLE.

```sql
SELECT TOP (1)
    DATEDIFF(YEAR, p.Birthday, l.Date)
        - CASE
            WHEN DATEADD(YEAR, DATEDIFF(YEAR, p.Birthday, l.Date), p.Birthday) > l.Date THEN 1
            ELSE 0
          END AS Age,
    p.Diagnosis
FROM dbo.Patient AS p
INNER JOIN dbo.Laboratory AS l
    ON l.ID = p.ID
WHERE p.Admission = N'+'
    AND TRY_CAST(l.DNA AS float) IS NOT NULL
ORDER BY
    TRY_CAST(l.DNA AS float) DESC,
    l.Date ASC;
```

`DNA` is stored as text, so it is converted to a number for ranking; the other anti-DNA column, `DNA-II`, has no values.

### bird-441: pass

```sql
SELECT
    p.ID,
    p.SEX
FROM dbo.Patient AS p
WHERE p.Diagnosis LIKE '%SLE%'
    AND p.Diagnosis NOT LIKE '%SLE susp%'
    AND EXISTS (
        SELECT 1
        FROM dbo.Laboratory AS l
        WHERE l.ID = p.ID
            AND l.[T-BIL] >= 1.2
    )
ORDER BY p.SEX, p.ID;
```

SLE counts as confirmed unless "susp" directly follows it, so "SLE, SJS susp" is included and "SJS, SLE susp" is not.

### bird-442: pass

```sql
SELECT
    CASE p.Admission
        WHEN N'+' THEN 'admitted to the hospital'
        ELSE 'followed at the outpatient clinic'
    END AS CareSetting,
    SUM(CASE WHEN r.ID IS NOT NULL THEN 1 ELSE 0 END) AS PatientsWithRnpAtLeast4,
    SUM(CASE WHEN r.ID IS NULL THEN 1 ELSE 0 END) AS PatientsWithoutRnpAtLeast4
FROM dbo.Patient AS p
LEFT JOIN (
    SELECT DISTINCT l.ID
    FROM dbo.Laboratory AS l
    WHERE TRY_CAST(l.RNP AS float) >= 4
) AS r
    ON r.ID = p.ID
WHERE p.SEX = N'F'
    AND p.Birthday <= '1976-10-09'
    AND p.Admission IN (N'+', N'-')
GROUP BY p.Admission
ORDER BY CareSetting;
```

The "without" count includes patients who were never tested for anti-RNP, as well as those whose results were all below 4 or "negative". Three female patients with the marker `+(` are excluded as out of scope.

### bird-443: pass

**41** outpatient-clinic patients have a most recent IgG result of 2000 or higher.

```sql
SELECT COUNT(*) AS PatientCount
FROM (
    SELECT
        l.IGG,
        ROW_NUMBER() OVER (PARTITION BY l.ID ORDER BY l.[Date] DESC) AS rn
    FROM dbo.Laboratory AS l
    INNER JOIN dbo.Patient AS p
        ON p.ID = l.ID
    WHERE p.Admission = N'-'
        AND l.IGG IS NOT NULL
) AS latest
WHERE latest.rn = 1
    AND latest.IGG >= 2000;
```

Lab records with no IgG value are skipped, so "most recent" means the latest date on which IgG was actually measured. The 34 patients with a blank admission marker are not counted.

### bird-444: pass

```sql
WITH Ranked AS (
    SELECT
        p.ID,
        p.Diagnosis,
        l.DNA,
        RANK() OVER (ORDER BY TRY_CAST(l.DNA AS float) DESC) AS rnk
    FROM dbo.Patient AS p
    INNER JOIN dbo.Laboratory AS l
        ON l.ID = p.ID
    WHERE p.Diagnosis LIKE '%SLE%'
        AND p.Diagnosis NOT LIKE '%SLE susp%'
        AND TRY_CAST(l.DNA AS float) IS NOT NULL
)
SELECT DISTINCT
    ID,
    Diagnosis,
    DNA
FROM Ranked
WHERE rnk = 1;
```

Assumption: patients with SLE alongside other diseases are included, and those with only suspected SLE ("SLE susp") are excluded; the result is the same either way.

### bird-445: pass

```sql
WITH LatestIgG AS (
    SELECT
        l.ID,
        l.IGG,
        ROW_NUMBER() OVER (PARTITION BY l.ID ORDER BY l.[Date] DESC) AS rn
    FROM dbo.Laboratory AS l
    WHERE l.IGG IS NOT NULL
)
SELECT
    CASE p.Admission
        WHEN '+' THEN 'admitted to the hospital'
        ELSE 'followed at the outpatient clinic'
    END AS CareSetting,
    CAST(100.0 * COUNT(CASE WHEN g.IGG > 900 AND g.IGG < 2000 THEN 1 END) / COUNT(*) AS decimal(5, 1)) AS NormalIgGPercentage
FROM dbo.Patient AS p
LEFT JOIN LatestIgG AS g
    ON g.ID = p.ID
    AND g.rn = 1
WHERE p.Admission IN ('+', '-')
GROUP BY p.Admission
ORDER BY CareSetting;
```

37 patients are excluded because their `Admission` value isn't exactly `+` or `-`: 34 are blank and 3 are `+(`, which may be mistyped admissions.

### bird-446: pass

The difference is **1**: one female patient and no male patients had a strongly positive anti-RNP result at their most recent visit.

```sql
WITH Visits AS (
    SELECT
        l.ID,
        l.RNP,
        ROW_NUMBER() OVER (PARTITION BY l.ID ORDER BY l.[Date] DESC) AS rn
    FROM dbo.Laboratory AS l
)
SELECT
    COUNT(CASE WHEN p.SEX = N'F' THEN 1 END)
    - COUNT(CASE WHEN p.SEX = N'M' THEN 1 END) AS FemaleMinusMale
FROM Visits AS v
INNER JOIN dbo.Patient AS p
    ON p.ID = v.ID
WHERE v.rn = 1
    AND TRY_CAST(v.RNP AS int) >= 32;
```

This can't confirm or rule out a female predominance: only 2 of 302 patients had anti-RNP measured at their most recent visit, both female, and unmeasured results are not counted as positive.

### bird-447: pass

**2** female patients had a most recent anti-ribonuclear protein (RNP) titer above 64 with CPK below 250 on the same record.

```sql
WITH LatestRnp AS (
    SELECT
        l.RNP,
        l.CPK,
        ROW_NUMBER() OVER (PARTITION BY l.ID ORDER BY l.Date DESC) AS rn
    FROM dbo.Laboratory AS l
    INNER JOIN dbo.Patient AS p
        ON p.ID = l.ID
    WHERE p.SEX = 'F'
        AND l.RNP IS NOT NULL
)
SELECT COUNT(*) AS PatientCount
FROM LatestRnp
WHERE rn = 1
    AND TRY_CAST(RNP AS int) > 64
    AND CPK < 250;
```

"Most recent" means each patient's latest record with an RNP result. Three more female patients had a latest titer of 256 but no CPK on that record, so they are not counted.

### bird-448: pass

```sql
SELECT
    COUNT(CASE WHEN p.Admission = '+' THEN 1 END) AS InpatientCount,
    COUNT(CASE WHEN p.Admission = '-' THEN 1 END) AS OutpatientCount,
    CAST(100.0 * COUNT(CASE WHEN p.Admission = '+' THEN 1 END)
        / NULLIF(COUNT(CASE WHEN p.Admission IN ('+', '-') THEN 1 END), 0) AS decimal(5, 2)) AS InpatientPercentage
FROM dbo.Patient AS p
WHERE p.Diagnosis LIKE '%SLE%'
    AND p.Diagnosis NOT LIKE '%SLE susp%';
```

This counts patients with SLE alongside other diseases (e.g. `SLE, SJS`), and leaves out 4 confirmed-SLE patients whose `Admission` is blank.

### bird-449: pass

```sql
SELECT
    p.ID,
    p.SEX,
    p.Birthday
FROM dbo.Patient AS p
WHERE EXISTS (
        SELECT 1
        FROM dbo.Laboratory AS l
        WHERE l.ID = p.ID
            AND l.LDH >= 500
    )
    AND EXISTS (
        SELECT 1
        FROM dbo.Laboratory AS u
        WHERE u.ID = p.ID
            AND TRY_CAST(
                CASE
                    WHEN u.[U-PRO] LIKE '%(%)%'
                        THEN SUBSTRING(
                            u.[U-PRO],
                            CHARINDEX('(', u.[U-PRO]) + 1,
                            CHARINDEX(')', u.[U-PRO]) - CHARINDEX('(', u.[U-PRO]) - 1
                        )
                    ELSE REPLACE(u.[U-PRO], '>=', '')
                END AS int
            ) >= 100
    )
ORDER BY p.ID;
```

Bare urinary protein values of 1 to 4 look like dipstick grades with no mg/dL equivalent, so they do not count as 100 mg/dL or more.

### bird-450: pass

Of the patients with no recorded examination, 962 are women and 194 are men.

```sql
SELECT
    p.SEX,
    COUNT(*) AS PatientCount
FROM dbo.Patient AS p
WHERE p.SEX IN ('F', 'M')
    AND NOT EXISTS (
        SELECT 1
        FROM dbo.Examination AS e
        WHERE e.ID = p.ID
    )
GROUP BY p.SEX
ORDER BY p.SEX;
```

Patients with a blank `SEX` value (13 in the whole `dbo.Patient` table) are left out.

### bird-451: pass

16 female patients first came to the hospital in 1998 and were admitted.

```sql
SELECT COUNT(*) AS FemalePatientCount
FROM dbo.Patient AS p
WHERE p.SEX = 'F'
    AND p.[First Date] >= '19980101'
    AND p.[First Date] < '19990101'
    AND p.Admission LIKE '+%';
```

This includes 3 patients whose admission mark is recorded as `+(` rather than `+`, since your hint counts any mark beginning with a plus sign.

### bird-452: FAIL: rows differ (1 expected, 1 returned)

```sql
SELECT TOP (1)
    e.Symptoms,
    p.Diagnosis
FROM dbo.Examination AS e
INNER JOIN dbo.Patient AS p
    ON p.ID = e.ID
WHERE REPLACE(e.Diagnosis, N'SLE susp', N'') LIKE N'%SLE%'
    AND e.Symptoms IS NOT NULL
    AND p.Birthday IS NOT NULL
ORDER BY p.Birthday DESC, p.ID ASC, e.[Examination Date] DESC;
```

The recorded symptom is itself marked as suspected ("CNS susp"). Two other SLE examinations with a symptom have no patient ID, so they can't be matched to a birth date and are excluded.

```
expected:
CNS lupus | SLE
got:
CNS susp | SLE
```

### bird-453: pass

The oldest inpatient's diagnosis is **WG SJS**; the stored value has a non-printing control character between "WG" and "SJS".

```sql
SELECT TOP (1)
    p.Diagnosis
FROM dbo.Patient AS p
WHERE p.[First Date] >= '1998-02-15'
    AND p.[First Date] < '1998-03-01'
    AND p.Admission LIKE '+%'
ORDER BY
    DATEDIFF(DAY, p.Birthday, p.[First Date]) DESC,
    p.ID ASC;
```

Inpatients include `+(` as well as `+` in `Admission`, and this patient is recorded as `+(`. Age is measured in days at the first visit.

### bird-454: pass

The average anti-cardiolipin IgM concentration was 2.2, across 3 examinations.

```sql
SELECT ROUND(AVG(e.[aCL IgM]), 1) AS AvgAclIgM
FROM dbo.Examination AS e
WHERE e.Diagnosis LIKE '%SLE%'
    AND e.[Examination Date] >= '1993-10-01'
    AND e.[Examination Date] < '1993-11-01';
```

This counts any examination whose diagnosis includes SLE, including one recorded as "SLE, SjS"; counting only those with SLE as the sole diagnosis gives 1.7.

### bird-455: pass

2 patients in the registry have a diagnosis of psoriatic arthritis.

```sql
SELECT COUNT(*) AS PatientCount
FROM dbo.Patient
WHERE Diagnosis = 'Psoriatic arthritis';
```

### bird-456: FAIL: rows differ (2 expected, 1 returned)

178 male and 956 female patients have never had an ALT (GPT) result of 60 or higher.

```sql
SELECT
    COUNT(CASE WHEN p.SEX = 'M' THEN 1 END) AS MalePatients,
    COUNT(CASE WHEN p.SEX = 'F' THEN 1 END) AS FemalePatients
FROM dbo.Patient AS p
WHERE NOT EXISTS (
    SELECT 1
    FROM dbo.Laboratory AS l
    WHERE l.ID = p.ID
        AND l.GPT >= 60
);
```

The registry has 13 patients with a blank sex, and they are not in either count.

```
expected:
F | 956
M | 178
got:
178 | 956
```

### bird-457: pass

```sql
SELECT
    p.Admission,
    COUNT(*) AS PatientCount,
    CAST(AVG(CAST(
        DATEDIFF(YEAR, p.Birthday, '2026-10-09')
        - CASE
            WHEN DATEADD(YEAR, DATEDIFF(YEAR, p.Birthday, '2026-10-09'), p.Birthday) > '2026-10-09' THEN 1
            ELSE 0
          END AS decimal(9, 4))) AS decimal(5, 1)) AS AverageAge
FROM dbo.Patient AS p
WHERE p.Admission IN ('+', '-')
    AND EXISTS (
        SELECT 1
        FROM dbo.Laboratory AS l
        WHERE l.ID = p.ID
            AND l.RBC < 3.5
    )
GROUP BY p.Admission
ORDER BY p.Admission;
```

Three patients with an RBC below 3.5 have a blank admission status, so they are not counted in either group.

### bird-458: pass

Among patients with laboratory records, 252 are female and 47 are male.

```sql
SELECT
    p.SEX,
    COUNT(*) AS PatientCount
FROM dbo.Patient AS p
WHERE p.SEX IN (N'F', N'M')
    AND EXISTS (
        SELECT 1
        FROM dbo.Laboratory AS l
        WHERE l.ID = p.ID
    )
GROUP BY p.SEX
ORDER BY p.SEX;
```

Each patient is counted once, however many lab tests they have. Patients with a blank sex (13 in the whole `dbo.Patient` table) are excluded.

### bird-459: pass

The average anti-cardiolipin IgM concentration among patients with established SJS is **2.89**, based on 19 examinations with a detected value.

```sql
SELECT ROUND(AVG(e.[aCL IgM]), 2) AS AvgAclIgM
FROM dbo.Patient AS p
INNER JOIN dbo.Examination AS e
    ON e.ID = p.ID
WHERE p.Diagnosis LIKE '%SJS%'
    AND p.Diagnosis NOT LIKE '%SJS susp%'
    AND e.[aCL IgM] > 0;
```

This includes patients who have SJS alongside other diagnoses (for example "SLE, SJS"); restricting it to patients whose only diagnosis is SJS gives 2.88 from 13 examinations.

### bird-460: pass

**20** female patients have an actual SjS diagnosis recorded in an examination.

```sql
SELECT COUNT(DISTINCT p.ID) AS FemaleSjSPatients
FROM dbo.Patient AS p
INNER JOIN dbo.Examination AS e
    ON e.ID = p.ID
WHERE p.SEX = N'F'
    AND e.Diagnosis LIKE N'%SjS%'
    AND e.Diagnosis NOT LIKE N'%SjS susp%';
```

This includes patients whose SjS is listed alongside other diseases (e.g. "SLE, SjS"), and each patient is counted once even with several examinations.

### bird-461: pass

**41** outpatient-only patients had at least one normal RNP result.

```sql
SELECT COUNT(DISTINCT p.ID) AS PatientCount
FROM dbo.Patient AS p
INNER JOIN dbo.Laboratory AS l
    ON l.ID = p.ID
WHERE p.Admission = N'-'
    AND l.RNP IN (N'negative', N'0');
```

The 34 patients with a blank `Admission` value are not counted as outpatients.

### bird-462: pass

Two such patients have ever had significant proteinuria.

```sql
SELECT COUNT(DISTINCT p.ID) AS PatientCount
FROM dbo.Patient AS p
WHERE EXISTS (
        SELECT 1
        FROM dbo.Laboratory AS l
        WHERE l.ID = p.ID
            AND l.SM IN (N'negative', N'0')
    )
    AND EXISTS (
        SELECT 1
        FROM dbo.Examination AS e
        WHERE e.ID = p.ID
            AND e.Thrombosis = 0
    )
    AND NOT EXISTS (
        SELECT 1
        FROM dbo.Examination AS e
        WHERE e.ID = p.ID
            AND e.Thrombosis > 0
    )
    AND EXISTS (
        SELECT 1
        FROM dbo.Laboratory AS u
        WHERE u.ID = p.ID
            AND (
                TRY_CAST(REPLACE(u.[U-PRO], N'>=', N'') AS int) >= 30
                OR u.[U-PRO] IN (N'+1(30)', N'+2(100)')
            )
    )
```

`U-PRO` also holds bare values `1` to `4`, which may be dipstick grades. The query treats them as below 30, but none of the qualifying patients have such values, so the count is unaffected.

### bird-463: pass

```sql
SELECT p.ID
FROM dbo.Patient AS p
WHERE p.Admission = '-'
    AND EXISTS (
        SELECT 1
        FROM dbo.Laboratory AS l
        WHERE l.ID = p.ID
            AND (l.RBC <= 3.5 OR l.RBC >= 6.0)
    )
    AND EXISTS (
        SELECT 1
        FROM dbo.Laboratory AS l
        WHERE l.ID = p.ID
            AND TRY_CAST(l.RNP AS float) > 0
    )
ORDER BY p.ID
```

RNP is stored as text, so results recorded as "negative" are treated as not positive.

### bird-464: pass

The average age is **61.1 years**, across 7 matching patients.

```sql
SELECT CAST(AVG(CAST(a.Age AS decimal(9, 4))) AS decimal(5, 1)) AS AverageAge
FROM dbo.Patient AS p
CROSS APPLY (
    SELECT DATEDIFF(YEAR, p.Birthday, '2026-10-09')
        - CASE
            WHEN DATEADD(YEAR, DATEDIFF(YEAR, p.Birthday, '2026-10-09'), p.Birthday) > '2026-10-09' THEN 1
            ELSE 0
          END AS Age
) AS a
WHERE a.Age < 70
    AND EXISTS (
        SELECT 1
        FROM dbo.Laboratory AS l
        WHERE l.ID = p.ID
            AND TRY_CAST(l.RNP AS int) >= 64
    );
```

Age is counted in completed years as of 2026-10-09, each patient counts once, and non-numeric `RNP` values such as `negative` are excluded.

### bird-465: pass

**1** female patient has a laboratory record that meets all three conditions on the same date.

```sql
SELECT COUNT(DISTINCT p.ID) AS PatientCount
FROM dbo.Patient AS p
INNER JOIN dbo.Laboratory AS l
    ON l.ID = p.ID
WHERE p.SEX = N'F'
    AND l.WBC > 3.5
    AND l.WBC < 9.0
    AND (l.FG <= 150 OR l.FG >= 450)
    AND TRY_CAST(l.RNP AS int) > 15;
```

Every recorded fibrinogen value is between 23.8 and 106.5, so with these thresholds any record with a fibrinogen reading counts as abnormal. The column may use a different unit than the hint assumes.

### bird-466: pass

Women make up **85.3%** of the group (353 women and 61 men).

```sql
SELECT
    CAST(100.0 * COUNT(CASE WHEN p.SEX = 'F' THEN 1 END)
        / NULLIF(COUNT(*), 0) AS decimal(5, 1)) AS WomenPercentage
FROM dbo.Patient AS p
WHERE p.Birthday >= '1936-01-01'
    AND p.Birthday < '1957-01-01'
    AND p.SEX IN ('F', 'M')
    AND NOT EXISTS (
        SELECT 1
        FROM dbo.Laboratory AS l
        WHERE l.ID = p.ID
            AND l.CPK >= 250
    );
```

Six other patients who meet the criteria have a blank sex value and are excluded from the percentage.

### bird-467: pass

**73 patients** meet all the conditions on the same test day.

```sql
SELECT COUNT(DISTINCT l.ID) AS PatientCount
FROM dbo.Laboratory AS l
INNER JOIN dbo.Patient AS p
    ON p.ID = l.ID
WHERE l.Date >= '1981-01-01'
    AND l.Date < '1987-01-01'
    AND p.Birthday > DATEADD(YEAR, -50, l.Date)
    AND l.PLT BETWEEN 100 AND 400
    AND l.[U-PRO] NOT IN ('-', '0');
```

Trace (`TR`) and saturated (`%%`) readings count as proteinuria. Tests with no recorded proteinuria reading (1,920 of the 5,951 tests in this period) or no platelet count are excluded.

### bird-468: pass

The average is **2.1613** oxygen atoms per molecule, across the 341 molecules that have at least one single bond.

```sql
SELECT
    CAST(ROUND(AVG(CAST(o.oxygen_count AS decimal(19, 8))), 4) AS decimal(19, 4)) AS avg_oxygen_atoms
FROM (
    SELECT
        m.molecule_id,
        COUNT(a.atom_id) AS oxygen_count
    FROM dbo.molecule AS m
    LEFT JOIN dbo.atom AS a
        ON a.molecule_id = m.molecule_id
        AND a.element = 'o'
    WHERE EXISTS (
        SELECT 1
        FROM dbo.bond AS b
        WHERE b.molecule_id = m.molecule_id
            AND b.bond_type = '-'
    )
    GROUP BY m.molecule_id
) AS o;
```

### bird-469: pass

Carcinogenic molecules with at least one single bond have an average of 20.25 single bonds each.

```sql
SELECT
    COUNT(*) * 1.0 / COUNT(DISTINCT b.molecule_id) AS avg_single_bonds
FROM dbo.bond AS b
INNER JOIN dbo.molecule AS m
    ON m.molecule_id = b.molecule_id
WHERE m.label = '+'
    AND b.bond_type = '-';
```

### bird-470: pass

The elements **k**, **pb** and **ca** are tied for the fewest, with one atom each in non-carcinogenic molecules.

```sql
SELECT TOP (1) WITH TIES
    a.element
FROM dbo.atom AS a
INNER JOIN dbo.molecule AS m
    ON m.molecule_id = a.molecule_id
WHERE m.label = '-'
    AND a.element IS NOT NULL
GROUP BY a.element
ORDER BY COUNT(*);
```

### bird-471: pass

**3** distinct iodine atoms and **77** distinct sulfur atoms participate in at least one single bond.

```sql
SELECT
    COUNT(DISTINCT CASE WHEN a.element = 'i' THEN a.atom_id END) AS iodine_atoms,
    COUNT(DISTINCT CASE WHEN a.element = 's' THEN a.atom_id END) AS sulfur_atoms
FROM dbo.atom AS a
INNER JOIN dbo.connected AS c
    ON c.atom_id = a.atom_id
INNER JOIN dbo.bond AS b
    ON b.bond_id = c.bond_id
WHERE b.bond_type = '-'
    AND a.element IN ('i', 's');
```

### bird-472: pass

99.34% of carcinogenic molecules (151 of 152) contain no fluorine atoms.

```sql
SELECT
    CAST(100.0 * SUM(CASE WHEN f.molecule_id IS NULL THEN 1 ELSE 0 END) / NULLIF(COUNT(*), 0) AS decimal(5, 2)) AS pct_without_fluorine
FROM dbo.molecule AS m
LEFT JOIN (
    SELECT DISTINCT a.molecule_id
    FROM dbo.atom AS a
    WHERE a.element = 'f'
) AS f
    ON f.molecule_id = m.molecule_id
WHERE m.label = '+';
```

### bird-473: pass

The most common bond type in TR010 is `-`, and the molecule is not carcinogenic (NO).

```sql
SELECT TOP (1) WITH TIES
    b.bond_type,
    CASE WHEN m.label = '+' THEN 'YES' ELSE 'NO' END AS is_carcinogenic
FROM dbo.molecule AS m
INNER JOIN dbo.bond AS b
    ON b.molecule_id = m.molecule_id
WHERE m.molecule_id = 'TR010'
GROUP BY b.bond_type, m.label
ORDER BY COUNT(*) DESC;
```

### bird-474: pass

Six bonds connect a phosphorus atom to a nitrogen atom.

```sql
SELECT DISTINCT
    c.bond_id
FROM dbo.connected AS c
INNER JOIN dbo.atom AS a1
    ON a1.atom_id = c.atom_id
INNER JOIN dbo.atom AS a2
    ON a2.atom_id = c.atom_id2
WHERE a1.element = 'p'
    AND a2.element = 'n';
```

Each bond is stored in both directions in `dbo.connected`, so checking phosphorus first and nitrogen second finds them all.

### bird-475: pass

```sql
SELECT DISTINCT a.element
FROM dbo.atom AS a
WHERE NOT EXISTS (
    SELECT 1
    FROM dbo.connected AS c
    WHERE c.atom_id = a.atom_id
        OR c.atom_id2 = a.atom_id
);
```

### bird-476: pass

**4** atoms occur in such molecules.

```sql
SELECT COUNT(*) AS atom_count
FROM dbo.atom AS a
WHERE EXISTS (
        SELECT 1
        FROM dbo.bond AS b
        WHERE b.molecule_id = a.molecule_id
            AND b.bond_type = '#'
    )
    AND EXISTS (
        SELECT 1
        FROM dbo.atom AS x
        WHERE x.molecule_id = a.molecule_id
            AND x.element IN ('p', 'br')
    );
```

This counts every atom in the qualifying molecules, not only the phosphorus or bromine atoms.

### bird-477: pass

**3.4824%** of the atoms in molecules with at least one single bond are chlorine.

```sql
SELECT
    CAST(ROUND(100.0 * SUM(CASE WHEN a.element = 'cl' THEN 1 ELSE 0 END) / NULLIF(COUNT(*), 0), 4) AS decimal(7, 4)) AS chlorine_percentage
FROM dbo.atom AS a
WHERE EXISTS (
    SELECT 1
    FROM dbo.bond AS b
    WHERE b.molecule_id = a.molecule_id
        AND b.bond_type = '-'
);
```

### bird-478: pass

About 0.3617 (17 of 47) of the atoms in TR006 are hydrogen, and the molecule's label is `+` (carcinogenic).

```sql
SELECT
    CAST(SUM(CASE WHEN a.element = 'h' THEN 1 ELSE 0 END) AS float) / COUNT(*) AS hydrogen_fraction,
    m.label
FROM dbo.molecule AS m
INNER JOIN dbo.atom AS a
    ON a.molecule_id = m.molecule_id
WHERE m.molecule_id = 'TR006'
GROUP BY m.molecule_id, m.label;
```

### bird-479: pass

Saturated molecules (all single bonds): +9 (30 carcinogenic vs 21 not); all others: −48 (122 vs 170) — so saturation skews carcinogenic here.

```sql
SELECT
    SUM(CASE WHEN b.total_bonds = b.single_bonds THEN s.sign_value ELSE 0 END) AS all_single_bond_difference,
    SUM(CASE WHEN b.total_bonds = b.single_bonds THEN 0 ELSE s.sign_value END) AS other_molecules_difference
FROM dbo.molecule AS m
CROSS APPLY (
    SELECT CASE m.label WHEN '+' THEN 1 WHEN '-' THEN -1 ELSE 0 END AS sign_value
) AS s
LEFT JOIN (
    SELECT
        molecule_id,
        COUNT(*) AS total_bonds,
        COUNT(CASE WHEN bond_type = '-' THEN 1 END) AS single_bonds
    FROM dbo.bond
    GROUP BY molecule_id
) AS b
    ON b.molecule_id = m.molecule_id;
```

Every molecule has at least one bond, so no molecule falls outside the two groups.

### bird-480: pass

There are 478 carbon-carbon double bonds across the carcinogenic compounds.

```sql
SELECT COUNT(DISTINCT b.bond_id) AS carbon_carbon_double_bonds
FROM dbo.molecule AS m
INNER JOIN dbo.bond AS b
    ON b.molecule_id = m.molecule_id
INNER JOIN dbo.connected AS c
    ON c.bond_id = b.bond_id
INNER JOIN dbo.atom AS a1
    ON a1.atom_id = c.atom_id
INNER JOIN dbo.atom AS a2
    ON a2.atom_id = c.atom_id2
WHERE m.label = '+'
    AND b.bond_type = '='
    AND a1.element = 'c'
    AND a2.element = 'c';
```

Each bond is stored twice in `dbo.connected` (once per direction), so the query counts distinct bonds to count each pair once.

### bird-481: pass

The most common element is **h** (hydrogen), which makes up 42.50% of all atoms in the '+' molecules.

```sql
WITH bonded_atoms AS (
    SELECT atom_id
    FROM dbo.connected
    WHERE bond_id IS NOT NULL
    UNION
    SELECT atom_id2
    FROM dbo.connected
    WHERE bond_id IS NOT NULL
),
element_counts AS (
    SELECT
        a.element,
        COUNT(*) AS atom_count,
        COUNT(b.atom_id) AS bonded_count,
        SUM(COUNT(*)) OVER () AS total_atoms
    FROM dbo.atom AS a
    INNER JOIN dbo.molecule AS m
        ON m.molecule_id = a.molecule_id
    LEFT JOIN bonded_atoms AS b
        ON b.atom_id = a.atom_id
    WHERE m.label = '+'
    GROUP BY a.element
)
SELECT TOP (1) WITH TIES
    element,
    CAST(100.0 * atom_count / total_atoms AS decimal(5, 2)) AS percentage
FROM element_counts
WHERE element IS NOT NULL
    AND bonded_count > 0
ORDER BY bonded_count DESC;
```

The ranking counts only bonded atoms, while the percentage counts all of the element's atoms, bonded or not, over all atoms in the '+' molecules.

### bird-482: pass

Atom TR041_10 belongs to molecule TR041, which is carcinogenic (YES) and has 5 multiple bonds.

```sql
SELECT
    m.molecule_id,
    CASE m.label
        WHEN '+' THEN 'YES'
        WHEN '-' THEN 'NO'
    END AS is_carcinogenic,
    (
        SELECT COUNT(*)
        FROM dbo.bond AS b
        WHERE b.molecule_id = m.molecule_id
            AND b.bond_type IN ('=', '#')
    ) AS multiple_bond_count
FROM dbo.atom AS a
INNER JOIN dbo.molecule AS m
    ON m.molecule_id = a.molecule_id
WHERE a.atom_id = 'TR041_10';
```

I counted both double (`=`) and triple (`#`) bonds as multiple bonds: 3 double and 2 triple.

### bird-483: FAIL: rows differ (2 expected, 3 returned)

Carcinogenic molecules have 843 single, 478 double and 0 triple carbon-carbon bonds.

```sql
SELECT
    t.bond_type,
    COUNT(DISTINCT cc.bond_id) AS bond_count
FROM (VALUES ('-'), ('='), ('#')) AS t (bond_type)
LEFT JOIN (
    SELECT
        b.bond_id,
        b.bond_type
    FROM dbo.bond AS b
    INNER JOIN dbo.molecule AS m
        ON m.molecule_id = b.molecule_id
    INNER JOIN dbo.connected AS c
        ON c.bond_id = b.bond_id
    INNER JOIN dbo.atom AS a1
        ON a1.atom_id = c.atom_id
    INNER JOIN dbo.atom AS a2
        ON a2.atom_id = c.atom_id2
    WHERE m.label = '+'
        AND a1.element = 'c'
        AND a2.element = 'c'
) AS cc
    ON cc.bond_type = t.bond_type
GROUP BY t.bond_type
ORDER BY bond_count DESC;
```

`dbo.connected` stores each bond in both directions, so the query counts distinct bond IDs to avoid doubling.

```
expected:
- | 843
= | 478
got:
- | 843
= | 478
# | 0
```

### bird-484: pass

**271** distinct atoms are bonded to at least one chlorine atom.

```sql
SELECT COUNT(DISTINCT c.atom_id2) AS atom_count
FROM dbo.atom AS a
INNER JOIN dbo.connected AS c
    ON c.atom_id = a.atom_id
WHERE a.element = N'cl';
```

Each atom is counted once, even if it bonds to several chlorines; counting every chlorine bond instead gives 314.

### bird-485: pass

In carcinogenic molecules, 81 distinct atoms are directly bonded to a sulfur atom.

```sql
SELECT COUNT(DISTINCT c.atom_id2) AS bonded_atom_count
FROM dbo.molecule AS m
INNER JOIN dbo.atom AS s
    ON s.molecule_id = m.molecule_id
INNER JOIN dbo.connected AS c
    ON c.atom_id = s.atom_id
WHERE m.label = '+'
    AND s.element = 's';
```

Each atom is counted once, even if it is bonded to more than one sulfur; counting every sulfur–neighbour bond instead gives 85.

### bird-486: pass

```sql
SELECT
    b.bond_id,
    b.molecule_id
FROM dbo.bond AS b
INNER JOIN dbo.molecule AS m
    ON m.molecule_id = b.molecule_id
WHERE m.label = '+'
    AND EXISTS (
        SELECT 1
        FROM dbo.atom AS a
        WHERE a.molecule_id = m.molecule_id
            AND a.element IS NOT NULL
            AND NOT EXISTS (
                SELECT 1
                FROM dbo.atom AS o
                WHERE o.element = a.element
                    AND o.molecule_id <> a.molecule_id
            )
    )
ORDER BY b.molecule_id, b.bond_id;
```

Every bond of a qualifying molecule is returned, not only the bonds touching the unique element; the qualifying molecules are TR238 (zn), TR430 (cu) and TR499 (y).

### bird-487: pass

**110** molecules contain nitrogen with no nitrogen atom in a double or triple bond.

```sql
SELECT COUNT(DISTINCT a.molecule_id) AS molecule_count
FROM dbo.atom AS a
WHERE a.element = 'n'
    AND NOT EXISTS (
        SELECT 1
        FROM dbo.atom AS n
        INNER JOIN dbo.connected AS c
            ON n.atom_id IN (c.atom_id, c.atom_id2)
        INNER JOIN dbo.bond AS b
            ON b.bond_id = c.bond_id
        WHERE n.molecule_id = a.molecule_id
            AND n.element = 'n'
            AND b.bond_type IN ('=', '#')
    );
```

### bird-488: pass

**271** distinct atoms are bonded to at least one chlorine atom.

```sql
SELECT COUNT(DISTINCT c.atom_id2) AS atoms_bonded_to_chlorine
FROM dbo.atom AS a
INNER JOIN dbo.connected AS c
    ON c.atom_id = a.atom_id
WHERE a.element = N'cl';
```

An atom bonded to several chlorines is counted once; counting every chlorine bond separately would give 314.

### bird-489: pass

Of the compounds with a triple bond, 66.67% are labeled carcinogenic and 33.33% non-carcinogenic. That is based on only 3 compounds (2 carcinogenic, 1 not).

```sql
SELECT
    CAST(100.0 * SUM(CASE WHEN m.label = '+' THEN 1 ELSE 0 END) / NULLIF(COUNT(*), 0) AS decimal(5, 2)) AS carcinogenic_percent,
    CAST(100.0 * SUM(CASE WHEN m.label = '-' THEN 1 ELSE 0 END) / NULLIF(COUNT(*), 0) AS decimal(5, 2)) AS non_carcinogenic_percent
FROM dbo.molecule AS m
WHERE m.label IN ('+', '-')
    AND EXISTS (
        SELECT 1
        FROM dbo.bond AS b
        WHERE b.molecule_id = m.molecule_id
            AND b.bond_type = '#'
    );
```

This assumes `bond_type = '#'` means a triple bond, and it counts each compound once, however many triple bonds it has.

### bird-490: pass

```sql
WITH RareElement AS (
    SELECT a.element
    FROM dbo.atom AS a
    WHERE a.element IS NOT NULL
    GROUP BY a.element
    HAVING COUNT(DISTINCT a.molecule_id) = 1
)
SELECT
    m.molecule_id,
    COUNT(DISTINCT c.bond_id) AS bond_count
FROM dbo.molecule AS m
INNER JOIN dbo.atom AS a
    ON a.molecule_id = m.molecule_id
INNER JOIN RareElement AS r
    ON r.element = a.element
LEFT JOIN dbo.connected AS c
    ON c.atom_id = a.atom_id
WHERE m.label = '+'
GROUP BY m.molecule_id
ORDER BY m.molecule_id;
```

TR238 is kept with a count of 0 because its only rare atom (zn) has no recorded bonds.

### bird-491: pass

```sql
WITH atom_counts AS (
    SELECT
        a.molecule_id,
        COUNT(*) AS atom_count,
        SUM(CASE WHEN a.element = 'c' THEN 1 ELSE 0 END) AS carbon_atom_count,
        SUM(CASE WHEN a.element = 'cl' THEN 1 ELSE 0 END) AS chlorine_atom_count
    FROM dbo.atom AS a
    GROUP BY a.molecule_id
),
carbon_bonds AS (
    SELECT c.bond_id
    FROM dbo.connected AS c
    INNER JOIN dbo.atom AS a
        ON a.atom_id IN (c.atom_id, c.atom_id2)
    WHERE a.element = 'c'
        AND c.bond_id IS NOT NULL
    GROUP BY c.bond_id
),
bond_counts AS (
    SELECT
        b.molecule_id,
        COUNT(*) AS bond_count,
        COUNT(cb.bond_id) AS carbon_bond_count,
        SUM(CASE WHEN b.bond_type IN ('=', '#') THEN 1 ELSE 0 END) AS multiple_bond_count
    FROM dbo.bond AS b
    LEFT JOIN carbon_bonds AS cb
        ON cb.bond_id = b.bond_id
    GROUP BY b.molecule_id
)
SELECT
    ROW_NUMBER() OVER (
        ORDER BY COALESCE(bc.carbon_bond_count, 0) DESC, ac.atom_count DESC, m.molecule_id
    ) AS rank_position,
    m.molecule_id,
    m.label,
    ac.atom_count,
    COALESCE(bc.bond_count, 0) AS bond_count,
    ac.carbon_atom_count,
    ac.chlorine_atom_count,
    COALESCE(bc.carbon_bond_count, 0) AS carbon_bond_count,
    COALESCE(bc.multiple_bond_count, 0) AS multiple_bond_count
FROM dbo.molecule AS m
INNER JOIN atom_counts AS ac
    ON ac.molecule_id = m.molecule_id
LEFT JOIN bond_counts AS bc
    ON bc.molecule_id = m.molecule_id
WHERE ac.carbon_atom_count > 0
ORDER BY rank_position;
```

Because molecule id breaks every remaining tie, each molecule gets its own rank position and no two share one.

### bird-492: pass

The molecule containing yttrium has 2 bonds with a hydrogen atom at one end.

```sql
SELECT COUNT(DISTINCT c.bond_id) AS hydrogen_bond_count
FROM dbo.connected AS c
INNER JOIN dbo.bond AS b
    ON b.bond_id = c.bond_id
INNER JOIN dbo.atom AS h
    ON h.atom_id = c.atom_id
WHERE h.element = N'h'
    AND b.molecule_id IN (
        SELECT y.molecule_id
        FROM dbo.atom AS y
        WHERE y.element = N'y'
    );
```

### bird-493: pass

An atom of TR397 has **2.02** bonds on average.

```sql
SELECT CAST(ROUND(COUNT(c.bond_id) * 1.0 / NULLIF(COUNT(DISTINCT a.atom_id), 0), 2) AS decimal(10, 2)) AS avg_bonds_per_atom
FROM dbo.atom AS a
LEFT JOIN dbo.connected AS c
    ON c.atom_id = a.atom_id
WHERE a.molecule_id = N'TR397';
```

Each bond counts once for each of the two atoms it joins, and double or triple bonds count as one bond.

### bird-494: pass

```sql
SELECT
    a2.element,
    COUNT(DISTINCT b.bond_id) AS bond_count
FROM dbo.molecule AS m
INNER JOIN dbo.bond AS b
    ON b.molecule_id = m.molecule_id
INNER JOIN dbo.connected AS c
    ON c.bond_id = b.bond_id
INNER JOIN dbo.atom AS a1
    ON a1.atom_id = c.atom_id
INNER JOIN dbo.atom AS a2
    ON a2.atom_id = c.atom_id2
WHERE m.label = '-'
    AND b.bond_type IN ('=', '#')
    AND a1.element = 'c'
GROUP BY a2.element
ORDER BY bond_count DESC, a2.element;
```

Each carbon–carbon bond is counted once, although `connected` stores every bond in both directions; elements with no such bonds are not listed.

### bird-495: pass

```sql
WITH bond_pairs AS (
    SELECT
        b.bond_id,
        b.bond_type,
        MIN(a.element) AS element1,
        MAX(a.element) AS element2
    FROM dbo.bond AS b
    LEFT JOIN dbo.connected AS c
        ON c.bond_id = b.bond_id
    LEFT JOIN dbo.atom AS a
        ON a.atom_id = c.atom_id
    WHERE b.molecule_id = 'TR377'
        AND b.bond_type IN ('-', '=')
    GROUP BY
        b.bond_id,
        b.bond_type
)
SELECT
    bp.bond_type,
    COUNT(DISTINCT bp.bond_id) AS bond_count,
    COUNT(DISTINCT bp.element1 + '|' + bp.element2) AS element_pair_count,
    m.label
FROM bond_pairs AS bp
INNER JOIN dbo.molecule AS m
    ON m.molecule_id = 'TR377'
GROUP BY
    bp.bond_type,
    m.label
ORDER BY
    bond_count DESC,
    bp.bond_type;
```

I read "element pairs" as distinct, unordered pairs, so c–h and h–c count as one.

### bird-496: pass

```sql
SELECT TOP (3)
    m.molecule_id
FROM dbo.molecule AS m
WHERE m.label = '-'
    AND EXISTS (
        SELECT 1
        FROM dbo.atom AS a
        WHERE a.molecule_id = m.molecule_id
            AND a.element IN ('na', 'k', 'ca', 'cu', 'zn', 'sn', 'pb', 'mg', 'li')
    )
    AND EXISTS (
        SELECT 1
        FROM dbo.bond AS b
        WHERE b.molecule_id = m.molecule_id
            AND b.bond_type = '-'
    )
ORDER BY m.molecule_id;
```

This reads "have single bonds" as at least one single bond anywhere in the molecule, not necessarily on the metal atom and not only single bonds.

### bird-497: pass

```sql
SELECT
    a.element,
    COUNT(s.atom_id) AS single_bond_only_atoms
FROM dbo.atom AS a
LEFT JOIN (
    SELECT c.atom_id
    FROM dbo.connected AS c
    INNER JOIN dbo.bond AS b
        ON b.bond_id = c.bond_id
    GROUP BY c.atom_id
    HAVING COUNT(*) = SUM(CASE WHEN b.bond_type = '-' THEN 1 ELSE 0 END)
) AS s
    ON s.atom_id = a.atom_id
WHERE a.element IS NOT NULL
GROUP BY a.element
ORDER BY a.element;
```

Elements with no qualifying atoms (ca, k, na, y, zn) are listed with 0, since you asked for one row per element symbol.

### bird-498: pass

```sql
SELECT
    a.element,
    COUNT(DISTINCT a.molecule_id) AS molecule_count
FROM dbo.atom AS a
WHERE a.element IN (
    SELECT ta.element
    FROM dbo.bond AS b
    INNER JOIN dbo.connected AS c
        ON c.bond_id = b.bond_id
    INNER JOIN dbo.atom AS ta
        ON ta.atom_id = c.atom_id
    WHERE b.bond_type = '#'
)
GROUP BY a.element
ORDER BY molecule_count DESC, a.element ASC;
```

The count covers every molecule containing the element, not only molecules where it takes part in a triple bond.

### bird-499: pass

```sql
SELECT
    a.element,
    COUNT(DISTINCT c.atom_id) AS bonded_atom_count
FROM dbo.atom AS a
LEFT JOIN (
    SELECT atom_id
    FROM dbo.connected
    UNION
    SELECT atom_id2
    FROM dbo.connected
) AS c
    ON c.atom_id = a.atom_id
WHERE a.molecule_id = N'TR397'
GROUP BY a.element
ORDER BY a.element;
```

`na` is listed with 0 because TR397 contains 4 sodium atoms but none of them takes part in a bond; change `LEFT JOIN` to `INNER JOIN` to hide such elements.

