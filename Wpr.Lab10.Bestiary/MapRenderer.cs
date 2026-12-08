using Spectre.Console;

namespace Wpr.Lab10.Bestiary;

public class MapRenderer
{
    private const int Width = 24;
    private const int Height = 12;
    private readonly Tile[,] tiles;

    public MapRenderer()
    {
        tiles = CreateTiles();
    }

    public void Draw(Player player, List<Monster> monsters)
    {
        Console.WriteLine("=== RUINY / MAPA ===\n");

        Canvas canvas = new Canvas(Width, Height);

        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                canvas.SetPixel(x, y, GetTileColor(tiles[x, y].Type));
            }
        }

        foreach (Monster monster in monsters)
        {
            int mx = Math.Clamp(monster.X * 2, 1, Width - 2);
            int my = Math.Clamp(monster.Y, 1, Height - 2);
            canvas.SetPixel(mx, my, ThreatColor(monster.Threat));
        }

        int px = Math.Clamp(player.X * 2, 1, Width - 2);
        int py = Math.Clamp(player.Y, 1, Height - 2);
        canvas.SetPixel(px, py, Color.Cyan1);

        AnsiConsole.Write(canvas);
    }

    private Tile[,] CreateTiles()
    {
        Tile[,] grid = new Tile[Width, Height];

        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                bool isBorder = x == 0 || x == Width - 1 || y == 0 || y == Height - 1;
                TerrainType type = isBorder ? TerrainType.Wall : TerrainType.Floor;
                grid[x, y] = new Tile(x, y, type);
            }
        }

        grid[7, 4].Type = TerrainType.Water;
        grid[8, 4].Type = TerrainType.Water;
        grid[7, 5].Type = TerrainType.Water;

        grid[15, 7].Type = TerrainType.Lava;
        grid[16, 7].Type = TerrainType.Lava;

        return grid;
    }

    private Color GetTileColor(TerrainType type)
    {
        return type switch
        {
            TerrainType.Floor => Color.Grey,
            TerrainType.Water => Color.Blue,
            TerrainType.Lava => Color.Red,
            TerrainType.Wall => Color.Grey19,
            _ => Color.Black
        };
    }

    private Color ThreatColor(string threat)
    {
        if (threat == "niski") return Color.Green;
        if (threat == "średni") return Color.Yellow;
        return Color.Red;
    }
}