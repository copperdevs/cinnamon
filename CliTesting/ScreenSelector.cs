using Cinnamon;
using Cinnamon.Screens;

namespace CliTesting;

public static class ScreenSelector
{
    private const string SelectorCharacters = "abcdefghijklmnopqrstuvwxyz";

    private static readonly List<Type> Screens = [];

    public static void PushScreens(params Type[] newScreens)
    {
        Screens.AddRange(newScreens);
    }

    public static Type GetFirst() => Screens.First();
    
    public static void Render<T>() where T : Screen, new()
    {
        // Console.CursorTop = Console.WindowHeight - 1;

        var text = "";

        for (var i = 0; i < Screens.Count; i++)
            text += $"{SelectorCharacters[i]}: {Screens[i].Name}{(i + 1 == Screens.Count ? "" : " ")}";

        // Console.Write(text);
        // Console.CursorLeft = text.IndexOf(SelectorCharacters[Screens.IndexOf(typeof(T))], StringComparison.OrdinalIgnoreCase);
        Roll.ReserveBottom(text); // TODO: cursor doesn't hover over the current page as its suppose to d
    }

    public static void Update<T>() where T : Screen, new()
    {
        if (!Console.KeyAvailable)
            return;

        var key = Console.ReadKey(true);
        
        if (SelectorCharacters.Contains(key.KeyChar))
            Roll.SetScreen(Screens[SelectorCharacters.IndexOf(key.KeyChar, StringComparison.OrdinalIgnoreCase)]);
    }
}