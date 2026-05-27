using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Text;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using Wyterraform;

namespace Wyterraform.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        ObservableCollection<TabViewModel> _tabs = new();
        public ObservableCollection<TabViewModel> Tabs
        {
            get => _tabs;
            protected set => RASIC(ref _tabs, value);
        }

        TabViewModel _currentTab = null;
        TabViewModel CurrentTab
        {
            get => _currentTab;
            set => RASIC(ref _currentTab, value);
        }


        public MainViewModel()
        {
            TabViewModel initTab = new TabViewModel();
            initTab.TryCreateContent<NewTabViewModel>();
            //initTab.Content = new NewTabViewModel(initTab);
            Tabs.Add(initTab);
        }
    }
}
