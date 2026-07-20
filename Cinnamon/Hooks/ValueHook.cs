namespace Cinnamon.Hooks;

public class ValueHook<T>(T defaultValue) : Hook
    where T : notnull
{
    private T currentValue = defaultValue;
    private T queuedValue = defaultValue;

    public override bool IsDifferent => !EqualityComparer<T>.Default.Equals(currentValue, currentValue);
    public override void Update() => currentValue = queuedValue;

    public T GetValue() => currentValue;
    
    public void SetValue(T newValue) => queuedValue = newValue;
}