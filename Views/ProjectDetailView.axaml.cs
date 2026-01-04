using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using project_manager.Models;
using project_manager.ViewModels;

namespace project_manager.Views;

public partial class ProjectDetailView : UserControl
{
    public ProjectDetailView()
    {
        InitializeComponent();
    }

    private void Document_Tapped(object? sender, TappedEventArgs e)
    {
        if (sender is Border border && border.DataContext is DocumentModel doc && DataContext is ProjectDetailViewModel vm)
        {
            vm.SelectDocumentCommand.Execute(doc);
        }
    }
}
