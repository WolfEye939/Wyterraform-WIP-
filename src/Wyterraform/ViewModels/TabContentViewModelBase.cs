using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using ReactiveUI;

namespace Wyterraform.ViewModels
{
    public abstract class TabContentViewModelBase : ViewModelBase
    {
        readonly WeakReference<TabViewModel> _tabVM = null;
        protected TabViewModel TabVM
        {
            get => _tabVM.TryGetTarget(out TabViewModel tabVM) ? tabVM : null;
        }

        string _title = string.Empty;
        public string Title
        {
            get => TabVM?.Title ?? _title;
            set
            {
                RASIC(ref _title, value);
                
                var tabVM = TabVM;
                if (tabVM != null)
                    tabVM.Title = _title;
                
                /*if (TabVM == null)
                    return;
                
                string title = Title;
                RASIC(ref title, value);
                TabVM.Title = title;*/
            }
        }

        public TabContentViewModelBase(TabViewModel tabVM)
        {
            _tabVM = new(tabVM);
        }
    }
}
