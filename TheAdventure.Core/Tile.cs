namespace TheAdventure.Core;

public readonly record struct Tile(int Value)
{
    public static readonly Tile Empty = new(0);

    public bool IsEmpty => Value == 0;
}
