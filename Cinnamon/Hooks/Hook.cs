namespace Cinnamon.Hooks;

public abstract class Hook
{
    public abstract bool IsDifferent { get; }
    public abstract void Update();

    protected Hook()
    {
        HookHandler.RegisterHook(this);
        Written.PushLine($"Registered hook of type {GetType().FullName}");
    }
}