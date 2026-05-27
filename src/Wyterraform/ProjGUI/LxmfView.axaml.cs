using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace LxmfPOC.Views
{
    public class LxmfView : UserControl
    {
        public LxmfView()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}