using System.Threading.Tasks;
using Avalonia.Controls;
using project_manager.ViewModels;
using project_manager.Views;

public static class DialogService
{
    public static async Task<bool> ConfirmDeleteAsync(
        Window owner,
        string title,
        string message)
    {
        var vm = new ConfirmDialogViewModel(title, message);
        var dialog = new ConfirmDialog
        {
            DataContext = vm
        };

        return await dialog.ShowDialog<bool>(owner);
    }
}