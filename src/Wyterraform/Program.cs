using System;
using System.Diagnostics;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.ReactiveUI;
using Wyterraform.Scriptable;

namespace Wyterraform
{
    class Program
    {
        // Initialization code. Don't use any Avalonia, third-party APIs or any
        // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
        // yet and stuff might break.
        public static void Main(string[] args)
        {
            Help.SetHelpExeInfo(null, "Wyterraform program, proper.");

            if (CommandLine.EntryPoint(args, true, true, out int cliExitCode))
                BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
            else
                Environment.Exit(cliExitCode);
            
        }

        // Avalonia configuration, don't remove; also used by visual designer.
        public static AppBuilder BuildAvaloniaApp()
            => AppBuilder
                .Configure<App>()
                .UsePlatformDetect()
                .LogToTrace()
                .UseReactiveUI();
    }
}
