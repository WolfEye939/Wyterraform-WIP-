using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using Wyterraform;

namespace Wyterraform.ViewModels
{
    public class TabViewModel : ViewModelBase
    {
        TabContentViewModelBase _content = null;
        public TabContentViewModelBase Content
        {
            get => _content;
            set => RASIC(ref _content, value);
        }

        string _title = string.Empty;
        public string Title
        {
            get => _title;
            set => RASIC(ref _title, value);
        }

        public bool TryCreateContent<TContentType>(params object[] parameters)
            where TContentType : TabContentViewModelBase
        {
            try
            {
                var content = Activator.CreateInstance(typeof(TContentType), parameters.Prepend(this).ToArray());
                Content = (TabContentViewModelBase)content;
                return true;
            }
            catch (Exception ex)
            {
#if DEBUG
                throw ex;
#endif
                return false;
            }
        }
    }
}