using System;
using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Wyterraform.ViewModels;

namespace Wyterraform
{
    public interface IViewLocatable : IRxObject
    {
        Type ViewType
        {
            get;
        }
    }
}