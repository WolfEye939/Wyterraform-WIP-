using System;
using System.Collections.Generic;
using System.Text;
using Avalonia.Controls;
using Avalonia.Platform.Storage;

namespace Wyterraform
{
    public static class StorageProviderHelper
    {
        public static bool TryGetStorageProvider(object parameter, out IStorageProvider storageProvider)
        {
            if (parameter is TopLevel topLevel)
            {
                storageProvider = topLevel.GetStorageProvider();
                return true;
            }
            else
            {
                storageProvider = null;
                return false;
            }
        }
        public static IStorageProvider GetStorageProvider(this TopLevel topLevel)
            => (topLevel is Window window)
                ? window.StorageProvider
                : topLevel.StorageProvider
            ;
    }
}