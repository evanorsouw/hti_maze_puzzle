using Maze;

namespace maze;

public class MazeRunner
{
   struct Step
   {
      // if this step is taken
      public Direction direction;
      public bool backward_step; // only used for diagnostics
      // then the next flags are valid
      public bool isExit;
      public bool isEntry;
      public bool isCollect;
      public override string ToString()
      {
         return $"{direction}, entry={isEntry}, exit={isExit}, entry={isCollect}";
      }
   }

   private readonly IMazeApi _api;
   private readonly string _mazename;
   private readonly Action<string> _log;
   private List<Step> _path;

   public MazeRunner(IMazeApi api, string mazename, Action<string> log)
   {
      _api = api;
      _mazename = mazename;
      _log = log;
      _path = new List<Step>();
   }

   public async Task<int> Run()
   {
      _log($"enter maze '{_mazename}' ");
      var options = await _api.EnterMazeAsync(_mazename);
      await ScanMaze(options);
      _log($"\nscanned: ({_path.Count}) steps\n");

      if (!_path.Any(s => s.isCollect))
      {
         _log("no collection point found\n");
         return 0;
      }
      if (!_path.Any(s => s.isExit))
      {
         _log("No collection point found\n");
         return 0;
      }
      _log("collecting points ");
      return await CollectAndExit();
   }

   private async Task ScanMaze(PossibleActionsAndCurrentScore options)
   {
      foreach (var move in options.PossibleMoveActions)
      {
         if (move.NumberOfVisitsToTile == 0)
         {
            AddStep(move.Direction, false, move.IsStart, move.AllowsExit, move.AllowsScoreCollection);
            var nextOptions = await _api.MoveAsync(move.Direction);
            await ScanMaze(nextOptions);
            var back_move = await _api.MoveAsync(move.Direction.Opposite());
            AddStep(move.Direction.Opposite(), true, false, back_move.CanExitMazeHere, back_move.CanCollectScoreHere);
         }
      }
   }

   private void AddStep(Direction direction, bool backstep, bool isEntry, bool isExit, bool isCollect)
   {
      var step = new Step
      {
         direction = direction,
         backward_step = backstep,
         isExit = isExit,
         isEntry = isEntry,
         isCollect = isCollect
      };
      _path.Add(step);
      PrintStep(step);
   }

   /// <summary>
   /// Use path build to traverse through the maze to the collection point and 
   /// from there to the exit point.
   /// </summary>
   private async Task<int> CollectAndExit()
   {
      PossibleActionsAndCurrentScore? collected = null;
      var passedexit = false;
      var i = 0;
      for (; i < _path.Count; i++)
      {
         PrintStep(_path[i]);
         passedexit |= _path[i].isExit;
         await _api.MoveAsync(_path[i].direction);
         if (_path[i].isCollect)
         {
            collected = await _api.CollectScoreAsync();
            _log(" **collect** ");
            break;
         }
      }

      if (passedexit)
      {
         // we have passed exit already, walk back
         while (!_path[i].isExit)
         {
            var backdir = _path[i].direction.Opposite();
            i--;
            var copystep = _path[i];
            copystep.direction = backdir;
            copystep.backward_step = !copystep.backward_step;            
            PrintStep(copystep);
            await _api.MoveAsync(backdir);
         }
      }
      else
      {
         // we have not passed exit, yet, just continue
         while (!_path[i].isExit)
         {
            i++;
            PrintStep(_path[i]);
            await _api.MoveAsync(_path[i].direction);
         }
      }
      await _api.ExitMazeAsync();

      _log($" **exit maze, score={collected?.CurrentScoreInBag}");
      return collected?.CurrentScoreInBag ?? 0;
   }


   private void PrintStep(Step step)
   {
      string msg = "";
      switch (step.direction)
      {
         case Direction.Left:
            msg += "L";
            break;
         case Direction.Right:
            msg += "R";
            break;
         case Direction.Up:
            msg += "U";
            break;
         case Direction.Down:
            msg += "D";
            break;
      }
      if (step.backward_step)
         msg = msg.ToLower();
      if (step.isEntry)
         msg += ":E";
      if (step.isExit)
         msg += ":X";
      if (step.isCollect)
         msg += ":$";
      _log(msg);
   }
}
