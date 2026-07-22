using Cinnamon;
using Cinnamon.Hooks;
using Cinnamon.Screens;
using CopperDevs.Celesium;

namespace CliTesting.Screens;


public class SizeScreen : Screen
{
    private static readonly GetterHook<Vector2Int> ScreenSize = new(() => new Vector2Int(Console.WindowWidth, Console.WindowHeight));

    public override void OnUpdate()
    {
        ScreenSelector.Update<SizeScreen>();
    }

    public override void OnRender()
    {
        Roll.PushLine($"{ScreenSize.GetValue()}");
        Roll.PushLine($"Render Time: {DateTime.Now:HH:mm:ss}");
        
        Console.WriteLine();

        ScreenSelector.Render<SizeScreen>();
    }
}