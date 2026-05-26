using System.Text;

namespace TellerDisplay;

public static class Logger
{
    private static readonly string LogPath =
        Path.Combine(AppContext.BaseDirectory, "display.log");

    public static void Log(string message)
    {
        try
        {
            string text =
                $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}";

            File.AppendAllText(LogPath, text, Encoding.UTF8);
        }
        catch
        {
        }
    }
}