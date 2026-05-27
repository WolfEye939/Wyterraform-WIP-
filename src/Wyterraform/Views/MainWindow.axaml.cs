using System;
using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Wyterraform.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        ICanCancelWindowClosure _closureController = null;
        protected override void OnDataContextChanged(EventArgs e)
        {
            Debug.WriteLine($"{nameof(OnDataContextChanged)}");
            base.OnDataContextChanged(e);
            var dataContext = DataContext;
            Content = dataContext;
            
            if (_closureController == dataContext)
                return;
            

            if (_closureController != null)
            {

            }

            if (dataContext is ICanCancelWindowClosure closureController)
            {
                _closureController = closureController;
            }
        }

        protected override void OnClosing(WindowClosingEventArgs e)
        {
            base.OnClosing(e);
            
            if (_closureController == null)
                return;
            
            _closureController.InterceptWindowClosing(out bool vmCancel);
            e.Cancel = vmCancel;
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}