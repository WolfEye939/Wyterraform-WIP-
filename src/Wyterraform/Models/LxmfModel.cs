using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Text;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using CosmoLib.Lxmf;

namespace Wyterraform.Models
{
    public class LxmfModel : ModelBase
    {
        ObservableCollection<LxmfItemModel> _items = new();
        public IReadOnlyList<LxmfItemModel> Items
        {
            get => _items;
            set
            {
                var newItemsObs = (ObservableCollection<LxmfItemModel>)value;
                RASIC(ref _items, newItemsObs);
            }
        }

        public LxmfModel()
        { }

        public LxmfModel(LxmfFile lxmf)
            : this()
        {
            Lxmf = lxmf;
        }

        LxmfFile _lxmf = null;
        public LxmfFile Lxmf
        {
            get => _lxmf;
            set
            {
                if (_lxmf is IDisposable dispLxmf)
                    dispLxmf.Dispose();
                
                RASIC(ref _lxmf, value);
                
                if (_lxmf == null)
                {
                    Items = new ObservableCollection<LxmfItemModel>();
                }
                else
                {
                    var newItems = new ObservableCollection<LxmfItemModel>();
                    
                    foreach (var subFile in _lxmf.SubFiles)
                    {
                        var item = new LxmfItemModel(subFile);
                        newItems.Add(item);
                    }

                    Items = newItems;
                }
            }
        }
    }
}