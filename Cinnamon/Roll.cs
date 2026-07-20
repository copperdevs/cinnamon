using System.Numerics;
using Cinnamon.Hooks;
using Cinnamon.Screens;

[assembly: System.Reflection.Metadata.MetadataUpdateHandler(typeof(Cinnamon.Roll))]

namespace Cinnamon;

/// <summary>
/// cli app
/// </summary>
public static class Roll
{
    public static bool ShouldRun { get; private set; } = true;
    private static bool firstRun = true;

    private static Screen? currentScreenInstance;
    private static bool finishedScreenFirstWrite = false;

    private static bool forceRefresh = false;
    public static void UpdateApplication(Type[]? types) => forceRefresh = true;

    private static Vector2 currentConsoleWindowSize = new(Console.WindowWidth, Console.WindowHeight);

    public static void Render()
    {
        var resized = false;
        if ((int)currentConsoleWindowSize.X != Console.WindowWidth || (int)currentConsoleWindowSize.Y != Console.WindowHeight)
        {
            resized = true;
            currentConsoleWindowSize = currentConsoleWindowSize with { X = Console.WindowWidth, Y = Console.WindowHeight };
        }

        if (firstRun || forceRefresh || resized)
            Console.Clear();

        if (HookHandler.AnyDiff || (currentScreenInstance is not null && !finishedScreenFirstWrite) || (firstRun || forceRefresh))
        {
            HookHandler.UpdateAllHooks();

            Console.CursorLeft = 0;
            Console.CursorTop = 0;

            Write();
        }

        firstRun = false;
        forceRefresh = false;
        Thread.Sleep(1);
    }

    private static void Write()
    {
        // ReSharper disable once UseNullPropagation
        if (currentScreenInstance is null)
            return;

        currentScreenInstance.OnRender();
        finishedScreenFirstWrite = true;
    }

    public static void SetScreen<T>() where T : Screen, new() => SetScreen(new T());

    public static void SetScreen(Screen? screen)
    {
        HookHandler.ClearHooks();
        currentScreenInstance = screen;
        finishedScreenFirstWrite = false;
    }
}