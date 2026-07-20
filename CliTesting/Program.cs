using Cinnamon;
using CliTesting.Screens;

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