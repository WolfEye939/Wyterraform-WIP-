using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Wyterraform.ViewModels;
using Wyterraform.Views;

namespace Wyterraform
{
    public class App : Application
    {
        public override void Initialize()
        {
            AvaloniaXamlLoader.Load(this);
        }

        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
#if POC_PROJ || GUI_PROJ
                desktop.MainWindow = new ProjTestsWindow();
#else
                desktop.MainWindow = new MainWindow()
                {
                    DataContext = new MainViewModel(),
                };
#endif
            }
            base.OnFrameworkInitializationCompleted();
        }
    }
}