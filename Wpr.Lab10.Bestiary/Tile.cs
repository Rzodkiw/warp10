namespace Wpr.Lab10.Bestiary;

public enum TerrainType
{
    Floor,
    Water,
    Lava,
    Wall
}

public class Tile
{
    public int X { get; }
    public int Y { get; }
    public TerrainType Type { get; set; }

    public Tile(int x, int y, TerrainType type)
    {
        X = x;
        Y = y;
        Type = type;
    }
}