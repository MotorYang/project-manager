using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using project_manager.Models;
using project_manager.ViewModels;
using System.Linq;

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

            // Update selection visual state
            UpdateDocumentSelection(border);
        }
    }

    private async void DeleteDocument_Click(object? sender, RoutedEventArgs e)
    {
        // 阻止事件冒泡到 Border，防止触发文档切换
        e.Handled = true;

        if (sender is Button button && button.DataContext is DocumentModel doc && DataContext is ProjectDetailViewModel vm)
        {

            var owner = this.VisualRoot as Window;
            if (owner is null)
                return;
            
            var confirmed =
                await DialogService.ConfirmDeleteAsync(
                    owner, 
                    "确认删除", 
                    $"确定要删除文档 \"{doc.Title}\" 吗？\n\n此操作无法撤销。"
                    );

            if (!confirmed)
                return;
            vm.DeleteDocumentCommand.Execute(doc);

        }
    }

    private void UpdateDocumentSelection(Border selectedBorder)
    {
        // Find the ScrollViewer that contains all document items
        var scrollViewer = this.FindControl<ScrollViewer>("DocumentScrollViewer");
        if (scrollViewer == null) return;

        // Find all Border elements in the ItemsControl and remove the 'selected' class
        var allBorders = scrollViewer.GetVisualDescendants()
            .OfType<Border>()
            .Where(b => b.DataContext is DocumentModel && b.Name == "DocumentItem");

        foreach (var border in allBorders)
        {
            border.Classes.Remove("selected");
        }

        // Add the 'selected' class to the clicked border
        selectedBorder.Classes.Add("selected");
    }
}
