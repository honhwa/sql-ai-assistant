// dotnet run --project test/SqlAgent.Tests -- unit
// dotnet run --project test/SqlAgent.Tests -- live [--server <dir>]
// dotnet run --project test/SqlAgent.Tests -- eval [--config new|baseline|baseline-clean] [--server <dir>] [--model <alias>] [--local <ollama model>]
//                                                  [--filter <id-part>] [--parallel 4] [--gold] [--large] [--bird]
using SqlAgent.Tests;

if (args.Length > 0 && args[0] == "unit") return UnitTests.Run();
if (args.Length > 0 && args[0] == "live") return await LiveTests.RunAsync(args);
if (args.Length > 0 && args[0] == "eval") return await Eval.RunAsync(args);
Console.Error.WriteLine("usage: unit | live [--server <dir>] | eval [--config new|baseline|baseline-clean] [--server <dir>] [--model <alias>] [--filter <text>] [--parallel n] [--gold]");
return 2;
