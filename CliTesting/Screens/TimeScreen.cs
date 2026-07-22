using Cinnamon;
using Cinnamon.Hooks;
using Cinnamon.Screens;

namespace CliTesting.Screens;


public class TimeScreen : Screen
{
    private static readonly GetterHook<DateTime> CurrentTime = new(() => DateTime.Now);

    public override void OnUpdate()
    {
        ScreenSelector.Update<TimeScreen>();
    }

    public override void OnRender()
    {
        Roll.PushLine($"Current Time: {CurrentTime.GetValue():HH:mm:ss}");
        Roll.PushLine($"Render Time: {DateTime.Now:HH:mm:ss}");

        ScreenSelector.Render<TimeScreen>();
    }
}