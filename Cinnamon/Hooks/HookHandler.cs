namespace Cinnamon.Hooks;

public static class HookHandler
{
    private static readonly List<Hook> Hooks = [];

    public static bool AnyDiff => Hooks.Any(h => h.IsDifferent);

    internal static void RegisterHook(Hook hook)
    {
        Hooks.Add(hook);
    }

    public static void UpdateAllHooks()
    {
        foreach (var hook in Hooks)
            hook.Update();
    }
    
    internal static void ClearHooks() => Hooks.Clear();
}