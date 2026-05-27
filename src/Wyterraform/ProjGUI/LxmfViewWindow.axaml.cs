using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace LxmfPOC.Views
{
    public class LxmfViewWindow : Window
    {
        public LxmfViewWindow()
        {
            InitializeComponent();
/*#if DEBUG
            this.AttachDevTools();
#endif*/
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}