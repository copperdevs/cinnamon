namespace Cinnamon;

public static class Written
{
    private const string Path = "written.log";
    
    static Written() => File.WriteAllText(Path, string.Empty);

    public static void PushLine(string text) => File.AppendAllText(Path, $"{DateTime.Now:HH:mm:ss} | {text}{Environment.NewLine}");
}