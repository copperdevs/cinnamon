using System.Collections.Concurrent;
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
    private static Dictionary<Type, Guid> screenHookGroups = [];

    private static bool finishedScreenFirstWrite;

    private static bool forceRefresh;
    public static void UpdateApplication(Type[]? types) => forceRefresh = true;

    private static Vector2 currentConsoleWindowSize = new(Console.WindowWidth, Console.WindowHeight);

    private static readonly ConcurrentBag<string> UnorderedLineContents = [];
    private static readonly Dictionary<int, string> OrderedLineContents = [];
    private static string? reservedBottom;

    public static void Render()
    {
        if ((int)currentConsoleWindowSize.X != Console.WindowWidth || (int)currentConsoleWindowSize.Y != Console.WindowHeight)
        {
            forceRefresh = true;
            currentConsoleWindowSize = currentConsoleWindowSize with { X = Console.WindowWidth, Y = Console.WindowHeight };
        }

        currentScreenInstance?.OnUpdate();

        if (firstRun || forceRefresh)
            Console.Clear();

        if (HookHandler.AnyDiff || (currentScreenInstance is not null && !finishedScreenFirstWrite) || (firstRun || forceRefresh))
        {
            HookHandler.UpdateAllHooks();

            Console.CursorLeft = 0;
            Console.CursorTop = 0;

            if (currentScreenInstance is not null) // note: idk if this check is *really* needed, but im too lazy to check
            {
                currentScreenInstance.OnRender();
                finishedScreenFirstWrite = true;
            }
        }

        firstRun = false;
        forceRefresh = false;
        Thread.Sleep(1);
    }

    #region screen handling

    public static void SetScreen<T>() where T : Screen, new() => SetScreen(new T());

    public static void SetScreen(Type type) => SetScreen(Activator.CreateInstance(type) as Screen); // TODO: error handling / checking

    public static void SetScreen(Screen? screen)
    {
        Written.PushLine($"Set screen to {(screen is not null ? screen.GetType().FullName : "none")}");
        HookHandler.SetGroup(screen is null ? HookHandler.DefaultGroup : GetGroup(screen.GetType()));
        currentScreenInstance = screen;
        finishedScreenFirstWrite = false;
        forceRefresh = true;
    }

    private static Guid GetGroup(Type type)
    {
        if (screenHookGroups.TryGetValue(type, out var value))
            return value;

        var group = Guid.NewGuid();
        screenHookGroups.Add(type, group);
        return group;
    }

    #endregion

    // todo: wrote this and commited it without ANY testing 😛 
    private static string[] CollapseLineContents()
    {
        var amount = UnorderedLineContents.Count + OrderedLineContents.Count;
        var lines = new string[amount];

        for (var i = 0; i < amount; i++)
        {
            if (OrderedLineContents.TryGetValue(i - 1, out var content) || UnorderedLineContents.TryTake(out content))
                lines[i] = content;
            else
                lines[i] = string.Empty;
        }

        return lines;
    }

    // note: woah wtf actual documentation? (its shit still LOL)
    /// <summary>
    /// specify the exact line certain text should be on
    /// </summary>
    /// <param name="line">which line it should be on</param>
    /// <param name="contents">text the line should display</param>
    /// <exception cref="ArgumentOutOfRangeException">thrown if line is equal to or below zero</exception>
    /// <remarks>does not refer to the actual line of the console</remarks>
    public static void SetLineContents(int line, string contents)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(line);
        OrderedLineContents[line] = contents;
    }

    // TODO: Console.Write/Console.WriteLine support a fuckton more datatypes than just string :p probally need to look into handling those too
    public static void PushLine(string contents)
    {
        UnorderedLineContents.Add(contents);
    }

    public static void ReserveBottom(string contents)
    {
        reservedBottom = contents;
    }
}