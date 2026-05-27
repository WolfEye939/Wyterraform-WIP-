using System;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Wyterraform.ViewModels;

namespace Wyterraform
{
    public class ViewLocator : IDataTemplate
    {
        public bool SupportsRecycling => false;

        public Control Build(object data)
        {
            if
            (
                (data is IViewLocatable viewLocatable)
                &&
                (viewLocatable.ViewType != null)
                &&
                (Activator.CreateInstance(viewLocatable.ViewType) is Control ctrl)
            )
            {
                return ctrl;
            }
            
            

            string name = data.GetType().FullName!.Replace("ViewModel", "View");
            
            var type = Type.GetType(name);

            if (type != null)
            {
                return (Control)Activator.CreateInstance(type)!;
            }

            
            return new TextBlock()
            {
                Text = $"Not Found: {name}"
            };
        }

        public bool Match(object data)
        {
            return data is ViewModelBase;
        }
    }
}