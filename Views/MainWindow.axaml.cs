using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using project_manager.Models;
using project_manager.ViewModels;

namespace project_manager.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void TitleBar_PointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            BeginMoveDrag(e);
        }
    }

    private void MinimizeWindow(object? sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    private void MaximizeWindow(object? sender, RoutedEventArgs e)
    {
        WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
    }

    private void CloseWindow(object? sender, RoutedEventArgs e)
    {
        Close();
    }

    // Resize handlers
    private void TopBorder_PointerPressed(object? sender, PointerPressedEventArgs e)
    {
        BeginResizeDrag(WindowEdge.North, e);
    }

    private void BottomBorder_PointerPressed(object? sender, PointerPressedEventArgs e)
    {
        BeginResizeDrag(WindowEdge.South, e);
    }

    private void LeftBorder_PointerPressed(object? sender, PointerPressedEventArgs e)
    {
        BeginResizeDrag(WindowEdge.West, e);
    }

    private void RightBorder_PointerPressed(object? sender, PointerPressedEventArgs e)
    {
        BeginResizeDrag(WindowEdge.East, e);
    }

    private void TopLeftCorner_PointerPressed(object? sender, PointerPressedEventArgs e)
    {
        BeginResizeDrag(WindowEdge.NorthWest, e);
    }

    private void TopRightCorner_PointerPressed(object? sender, PointerPressedEventArgs e)
    {
        BeginResizeDrag(WindowEdge.NorthEast, e);
    }

    private void BottomLeftCorner_PointerPressed(object? sender, PointerPressedEventArgs e)
    {
        BeginResizeDrag(WindowEdge.SouthWest, e);
    }

    private void BottomRightCorner_PointerPressed(object? sender, PointerPressedEventArgs e)
    {
        BeginResizeDrag(WindowEdge.SouthEast, e);
    }

    private void Shortcut_Click(object? sender, PointerPressedEventArgs e)
    {
        if (sender is Border border && border.DataContext is ShortcutModel shortcut)
        {
            var viewModel = (MainWindowViewModel)DataContext!;
            viewModel.OpenShortcutCommand.Execute(shortcut);
        }
    }
}