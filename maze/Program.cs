using maze;
using Maze;
using System.Diagnostics;

const string mykey = "????";
const string myname = "EvO";

var api = new MazeApiClient(mykey);
await api.ForgetPlayerAsync();
await api.RegisterPlayerAsync(myname);

var mazes = await api.GetAllMazesAsync();
var sw = new Stopwatch();
sw.Start();

foreach (var maze in mazes)
{
   var runner = new MazeRunner(api, maze.Name, Console.Write);
   var score = await runner.Run();
   Console.WriteLine($"\nran maze '{maze.Name}', score={score}/{maze.PotentialReward}");
}

//var runner = new MazeRunner(api, "Michiel", Console.Write);
//var score = await runner.Run();

var elapsed = sw.Elapsed.TotalSeconds;
Console.WriteLine($"Ran {mazes.Count()} mazes in{elapsed} seconds");
