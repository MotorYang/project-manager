using System;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using project_manager.ViewModels;

namespace project_manager.Views;

public partial class ConfirmDialog : Window
{
    public ConfirmDialog()
    {
        AvaloniaXamlLoader.Load(this);

        if (DataContext is ConfirmDialogViewModel vm)
        {
            vm.RequestClose += result => Close(result);
        }
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);

        if (DataContext is ConfirmDialogViewModel vm)
        {
            vm.RequestClose += result => Close(result);
        }
    }
}