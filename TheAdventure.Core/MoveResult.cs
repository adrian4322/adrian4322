namespace TheAdventure.Core;

public readonly record struct MoveResult(bool BoardChanged, int ScoreDelta);
