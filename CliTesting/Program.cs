using Cinnamon;
using Cinnamon.Hooks;
using Cinnamon.Screens;
using CopperDevs.Celesium;

namespace CliTesting;

public static class Program
{
    public static void Main()
    {
        ScreenSelector.PushScreens(typeof(SizeScreen), typeof(TimeScreen));
        Roll.SetScreen(ScreenSelector.GetFirst());

        while (Roll.ShouldRun)
            Roll.Render();
    }
}

public class SizeScreen : Screen
{
    private static readonly GetterHook<Vector2Int> ScreenSize = new(() => new Vector2Int(Console.WindowWidth, Console.WindowHeight));

    public override void OnUpdate()
    {
        ScreenSelector.Update<SizeScreen>();
    }

    public override void OnRender()
    {
        Console.WriteLine(ScreenSize.GetValue());
        Console.WriteLine($"Render Time: {DateTime.Now:HH:mm:ss}");

        ScreenSelector.Render<SizeScreen>();
    }
}

public class TimeScreen : Screen
{
    private static readonly GetterHook<DateTime> CurrentTime = new(() => DateTime.Now);

    public override void OnUpdate()
    {
        ScreenSelector.Update<TimeScreen>();
    }

    public override void OnRender()
    {
        Console.WriteLine($"Current Time: {CurrentTime.GetValue():HH:mm:ss}");
        Console.WriteLine($"Render Time: {DateTime.Now:HH:mm:ss}");

        ScreenSelector.Render<TimeScreen>();
    }
}