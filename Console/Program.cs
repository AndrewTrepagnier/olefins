using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;

namespace OlefinsDashboard
{
    internal static class Program
    {
        public static void Main(string[] args)
        {
            BuildAvaloniaApp()
                .StartWithClassicDesktopLifetime(args);
        }

        public static AppBuilder BuildAvaloniaApp()
            => AppBuilder.Configure<App>()
                         .UsePlatformDetect()
                         .UseSkia()   // Force the Skia backend (stable on macOS)
                         .LogToTrace();
    }
}
