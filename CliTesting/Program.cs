using Cinnamon;
using Cinnamon.Hooks;
using Cinnamon.Screens;
using CopperDevs.Celesium;

namespace CliTesting;

public static class Program
{
    private static readonly List<Type> Screens = [typeof(SizeScreen), typeof(TimeScreen)];

    public static void Main()
    {
        Roll.SetScreen<SizeScreen>();

        while (Roll.ShouldRun)
            Roll.Render();
    }

    public static void RenderSelector<T>() where T : Screen, new()
    {
        if (Console.KeyAvailable)
        {
            var key = Console.ReadKey(true);
        }
        
        Console.CursorTop = Console.WindowHeight - 1;

        var text = "";

        for (var i = 0; i < Screens.Count; i++)
        {
            var edge = Screens[i] == typeof(T) ? "<>" : "[]";
            text += $"{edge[0]}{i + 1}{edge[1]}{(i + 1 == Screens.Count ? "" : " ")}";
        }
        
        Console.Write(text);
        Console.CursorLeft = text.IndexOf($"{Screens.IndexOf(typeof(T)) + 1}", StringComparison.InvariantCultureIgnoreCase);
    }
}

public class SizeScreen : Screen
{
    private static readonly GetterHook<Vector2Int> ScreenSize = new(() => new Vector2Int(Console.WindowWidth, Console.WindowHeight));

    public override void OnRender()
    {
        Console.WriteLine(ScreenSize.GetValue());
        Console.WriteLine(DateTime.Now.ToString("HH:mm:ss"));

        Program.RenderSelector<SizeScreen>();
    }
}

public class TimeScreen : Screen
{
    private static readonly GetterHook<DateTime> CurrentTime = new(() => DateTime.Now);

    public override void OnRender()
    {
        Console.WriteLine($"Current Time: {CurrentTime.GetValue():HH:mm:ss}");
        Console.WriteLine($"Render Time: {CurrentTime.GetValue():HH:mm:ss}");

        Program.RenderSelector<TimeScreen>();
    }
}