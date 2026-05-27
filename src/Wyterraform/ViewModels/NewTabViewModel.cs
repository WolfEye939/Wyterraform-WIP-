using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using Wyterraform;

namespace Wyterraform.ViewModels
{
    public class NewTabViewModel : TabContentViewModelBase
    {
        public NewTabViewModel(TabViewModel tabVM)
            : base(tabVM)
        {
            Title = "New tab";
        }

        public void OpenLxmfCommand(object parameter)
        {
            if (!StorageProviderHelper.TryGetStorageProvider(parameter, out IStorageProvider storageProvider))
                return;
            
            Debug.WriteLine($"{storageProvider != null}");
        }
    }
}
