using Spectre.Console;

namespace Wpr.Lab10.Bestiary;

public class StatusPanelRenderer
{
    private const int ProximityLimit = 6;

    public void Draw(Player player, List<Monster> monsters)
    {
        Table table = new Table()
            .Border(TableBorder.Rounded)
            .AddColumn("Parametr")
            .AddColumn("Wartość");

        table.AddRow("Pozycja gracza", $"({player.X}, {player.Y})");
        table.AddRow("Liczba potworów", monsters.Count.ToString());
        table.AddRow("Najbliższy potwór", Markup.Escape(GetNearestMonsterLabel(player, monsters)));
        table.AddRow("Sterowanie", "Strzałki/WASD — ruch | Q — koniec");

        Panel panel = new Panel(table)
            .Header("[bold cyan]Status gracza[/]")
            .Border(BoxBorder.Rounded);

        AnsiConsole.Write(panel);
    }

    private string GetNearestMonsterLabel(Player player, List<Monster> monsters)
    {
        if (monsters.Count == 0) return "brak potwora w pobliżu";

        Monster? nearest = null;
        int bestDistance = int.MaxValue;

        foreach (Monster monster in monsters)
        {
            int distance = Math.Abs(monster.X - player.X) + Math.Abs(monster.Y - player.Y);
            if (distance < bestDistance)
            {
                bestDistance = distance;
                nearest = monster;
            }
        }

        if (nearest == null || bestDistance > ProximityLimit)
        {
            return "brak potwora w pobliżu";
        }

        return $"{nearest.Name} (dystans: {bestDistance})";
    }
}