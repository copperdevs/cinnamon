namespace Cinnamon.Hooks;

public static class HookHandler
{
    private static readonly Dictionary<Guid, List<Hook>> HookGroups = [];
    public static readonly Guid DefaultGroup = Guid.Empty;

    private static Guid currentGroup = DefaultGroup;

    public static bool AnyDiff => HookGroups[currentGroup].Any(h => h.IsDifferent);

    internal static void RegisterHook(Hook hook)
    {
        HookGroups[currentGroup].Add(hook);
        Written.PushLine($"Hook of type {hook.GetType().FullName} registered to group {currentGroup}");
    }

    public static void UpdateAllHooks()
    {
        foreach (var hook in HookGroups[currentGroup])
            hook.Update();
    }

    public static void SetGroup(Guid group)
    {
        currentGroup = group;
        if (!HookGroups.ContainsKey(currentGroup))
            HookGroups.Add(currentGroup, []);
        
        var inGroup = HookGroups[currentGroup].Count;
        Written.PushLine($"Set hook group to {group} (enabling {inGroup} hook{(inGroup == 1 ? "" : "s")})");
    }

    internal static void ClearHooks() => HookGroups[currentGroup].Clear();
    internal static void ClearAllHooks() => HookGroups.Clear();
}