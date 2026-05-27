using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace LxmfPOC
{
    public class DoneWindow : Window
    {
        public DoneWindow()
        {
            InitializeComponent();
/*#if DEBUG
            this.AttachDevTools();
#endif*/
        }
        public DoneWindow(string text)
            : this()
        {
            this.Find<TextBlock>("BodyText").Text = text;
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
            var okButton = this.Find<Button>("OkButton");
            okButton.Click += (s, e) => Close();
            okButton.Focus();
        }
    }
}