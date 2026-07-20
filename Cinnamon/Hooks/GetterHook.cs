namespace Cinnamon.Hooks;


public class GetterHook<T> : Hook
    where T : notnull
{
    private readonly Func<T> get;

    private T value;

    public GetterHook(Func<T> getter)
    {
        get = getter;
        value = get();
    }

    public override bool IsDifferent => !EqualityComparer<T>.Default.Equals(get(), value);
    public override void Update() => value = get();

    public T GetValue() => value;
}