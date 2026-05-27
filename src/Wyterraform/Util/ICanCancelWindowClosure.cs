using System;
using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Wyterraform.ViewModels;

namespace Wyterraform
{
    public interface ICanCancelWindowClosure
    {
        public void InterceptWindowClosing(out bool cancel);
    }
}