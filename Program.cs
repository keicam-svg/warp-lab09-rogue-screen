using Spectre.Console;
using System.Globalization;
using CsvHelper;
using warp_lab09_rogue_screen;

AnsiConsole.Write(new FigletText("HERO FORGE").Color(Color.Cyan1));
AnsiConsole.MarkupLine("[grey]Kreator bohatera RPG[/]");
AnsiConsole.WriteLine();

// Pytania o bohatera
var name = AnsiConsole.Ask<string>("Podaj imię Bohatera:");

var heroClass = AnsiConsole.Prompt(
    new SelectionPrompt<string>()
        .Title("Wybierz [green]klasę[/] bohatera")
        .AddChoices("Wojownik", "Mag", "Kusznik"));

var race = AnsiConsole.Prompt(
    new SelectionPrompt<string>()
        .Title("Wybierz [green]rasę[/] bohatera")
        .AddChoices("Człowiek", "Elf", "Krasnolud"));

var skills = AnsiConsole.Prompt(
    new MultiSelectionPrompt<string>()
        .Title("Wybierz umiejętności")
        .NotRequired()
        .AddChoices("Odwaga", "Magia", "Skradanie", "Alchemia"));

// Utworzenie bohatera
var hero = new Hero(
    name, heroClass, race, skills,
    100, 8, 7, 6);

// Pasek postępu
AnsiConsole.Progress().Start(ctx =>
{
    var identity = ctx.AddTask("Tożsamość");
    var statistics = ctx.AddTask("Statystyki");
    var equipment = ctx.AddTask("Wyposażenie");

    identity.Increment(100);
    statistics.Increment(100);
    equipment.Increment(100);
});

// Komunikaty
AnsiConsole.MarkupLine(
    $"Bohater [bold cyan]{Markup.Escape(hero.Name)}[/] " +
    $"jest gotowy jako [yellow]{Markup.Escape(hero.ClassName)}[/].");

// Panel bohatera
var heroPanel = new Panel(
    $"[bold cyan]{Markup.Escape(hero.Name)}[/]\n" +
    $"[grey]Rasa:[/] {Markup.Escape(hero.Race)}\n" +
    $"[grey]Klasa:[/] [yellow]{Markup.Escape(hero.ClassName)}[/]\n" +
    $"[grey]Umiejętności:[/] {Markup.Escape(string.Join(", ", hero.Skills))}")
{
    Header = new PanelHeader(" [bold]BOHATER[/] "),
    Border = BoxBorder.Rounded,
    Expand = true
};

AnsiConsole.Write(heroPanel);

// Tabela statystyk
var stats = new Table()
    .Border(TableBorder.Rounded)
    .AddColumn("[bold]Cecha[/]")
    .AddColumn("[bold]Wartość[/]")
    .AddColumn("[bold]Opis[/]");

stats.AddRow("Zdrowie", hero.Health.ToString(), "Punkty życia");
stats.AddRow("Siła", hero.Strength.ToString(), "Obrażenia fizyczne");
stats.AddRow("Zręczność", hero.Agility.ToString(), "Szybkość i unik");
stats.AddRow("Inteligencja", hero.Intelligence.ToString(), "Moc zaklęć");

AnsiConsole.Write(stats);

// Wykres statystyk
var chart = new BarChart()
    .Width(60)
    .Label("STATYSTYKI BOHATERA")
    .CenterLabel();

chart.AddItem("Siła", hero.Strength, Color.Red);
chart.AddItem("Zręczność", hero.Agility, Color.Green);
chart.AddItem("Inteligencja", hero.Intelligence, Color.Blue);

AnsiConsole.Write(chart);

// Wczytanie przeciwników z CSV
var monsters = LoadMonsters();

// Tworzenie kart przeciwników
var enemyCards = monsters
    .Select(monster =>
    {
        var threatColor = monster.Threat switch
        {
            "niski" => "green",
            "średni" => "yellow",
            "wysoki" => "orange3",
            "krytyczny" => "red",
            _ => "white"
        };

        return new Panel(
            $"[bold]{Markup.Escape(monster.Symbol.ToString())}[/] " +
            $"[bold]{Markup.Escape(monster.Name)}[/]\n" +
            $"[grey]HP:[/] {monster.Health}\n" +
            $"[grey]Zagrożenie:[/] [{threatColor}]{Markup.Escape(monster.Threat)}[/]")
        {
            Header = new PanelHeader($" [bold]{Markup.Escape(monster.Name)}[/] "),
            Border = BoxBorder.Rounded,
            Expand = true
        };
    })
    .ToList();

// Siatka z dwiema kolumnami
var grid = new Grid();
grid.AddColumn();
grid.AddColumn();

for (int i = 0; i < enemyCards.Count; i += 2)
{
    if (i + 1 < enemyCards.Count)
        grid.AddRow(enemyCards[i], enemyCards[i + 1]);
    else
        grid.AddRow(enemyCards[i], new Text(""));
}

AnsiConsole.Write(new Rule("[bold red]PRZECIWNICY[/]"));
AnsiConsole.Write(grid);

// Funkcja odczytująca CSV
static List<Monster> LoadMonsters()
{
    var path = Path.Combine(
        AppContext.BaseDirectory,
        "Data",
        "monsters.csv");

    using var reader = new StreamReader(path);
    using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

    return csv.GetRecords<Monster>().ToList();
}

public record Hero(
    string Name,
    string ClassName,
    string Race,
    IReadOnlyList<string> Skills,
    int Health,
    int Strength,
    int Agility,
    int Intelligence);
