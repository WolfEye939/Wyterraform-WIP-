using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
#if GUI_PROJ
using LxmfPOC.Views;
using System.ComponentModel;
#endif
#if POC_PROJ
using LxmfPOC;
#endif

namespace Wyterraform.Views
{
    public partial class ProjTestsWindow : Window
    {

#if POC_PROJ
        readonly DoneWindow _doneWindow = new DoneWindow();
#endif

#if GUI_PROJ
        readonly LxmfViewWindow _lxmfViewWindow = new LxmfViewWindow();
#endif

        bool _allowClose = false;

        public ProjTestsWindow()
        {
            InitializeComponent();

            this.Find<Button>("POC_ShowDoneWindow")
#if POC_PROJ
            .Click += (s, e) => 
            {
                if (_doneWindow.IsVisible)
                    _doneWindow.Hide();
                else
                    _doneWindow.Show();
            };
            _doneWindow.Closing += (s, e) =>
            {
                if (!_allowClose)
                {
                    e.Cancel = true;
                    _doneWindow.Hide();
                }
            };
#else
            .IsVisible = false;
#endif



            this.Find<Button>("GUI_ShowLxmfView")
#if GUI_PROJ
            
            .Click += (s, e) => 
            {
                if (_lxmfViewWindow.IsVisible)
                    _lxmfViewWindow.Hide();
                else
                    _lxmfViewWindow.Show();
            };
            _lxmfViewWindow.Closing += (s, e) =>
            {
                if (!_allowClose)
                {
                    e.Cancel = true;
                    _lxmfViewWindow.Hide();
                }
            };
            //_lxmfViewWindow.Styles.Add((Avalonia.Markup.Xaml.Styling.StyleInclude)Application.Current.Resources["ProjGUI"]);
#else
            .IsVisible = false;
#endif


            
            Closed += (s, e) =>
            {
                _allowClose = true;
#if POC_PROJ
                //_doneWindow.Closing -= HideWhenClosing;
                _doneWindow.Close();
#endif

#if GUI_PROJ
                //_lxmfViewWindow.Closing -= HideWhenClosing;
                _lxmfViewWindow.Close();
#endif
            };
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}