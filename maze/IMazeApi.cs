namespace Maze;

/// <summary>
/// Interface for the A-maze-ing API
/// Base URL: https://maze.kluster.htiprojects.nl
/// </summary>
public interface IMazeApi
{
    // Player Management
    Task<PlayerInfo> RegisterPlayerAsync(string name);
    Task<PlayerInfo> GetPlayerAsync();
    Task ForgetPlayerAsync();

    // Maze Selection
    Task<MazeInfo[]> GetAllMazesAsync();
    Task<PossibleActionsAndCurrentScore> EnterMazeAsync(string mazeName);

    // Maze Navigation
    Task<PossibleActionsAndCurrentScore> GetPossibleActionsAsync();
    Task<PossibleActionsAndCurrentScore> MoveAsync(Direction direction);
    Task<PossibleActionsAndCurrentScore> TagTileAsync(int tagValue);
    Task<PossibleActionsAndCurrentScore> CollectScoreAsync();
    Task ExitMazeAsync();
}

public record PlayerInfo(
    string PlayerId,
    string Name,
    bool IsInMaze,
    string? Maze,
    bool HasFoundEasterEgg,
    int? MazeScoreInHand,
    int? MazeScoreInBag,
    int PlayerScore
);

public record MazeInfo(
    string Name,
    int TotalTiles,
    int PotentialReward
);

public record PossibleActionsAndCurrentScore(
    MoveAction[] PossibleMoveActions,
    bool CanCollectScoreHere,
    bool CanExitMazeHere,
    int CurrentScoreInHand,
    int CurrentScoreInBag,
    int? TagOnCurrentTile,
    int NumberOfVisitsToTile
);

public record MoveAction(
    Direction Direction,
    bool IsStart,
    bool AllowsExit,
    bool AllowsScoreCollection,
    bool HasBeenVisited,
    int NumberOfVisitsToTile,
    int RewardOnDestination,
    int? TagOnTile
);

public enum Direction
{
    Up,
    Right,
    Down,
    Left
}

public static class DirectionExtensions
{
    public static Direction Opposite(this Direction direction) => direction switch
    {
        Direction.Up => Direction.Down,
        Direction.Down => Direction.Up,
        Direction.Left => Direction.Right,
        Direction.Right => Direction.Left,
        _ => throw new ArgumentOutOfRangeException(nameof(direction))
    };
}
