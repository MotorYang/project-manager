using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using project_manager.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace project_manager.Views;

public partial class AddShortcutDialog : Window
{
    public string ShortcutName => NameTextBox.Text ?? string.Empty;
    public string ShortcutTarget => GetTarget();
    public ShortcutType ShortcutType => GetShortcutType();
    public string ShortcutIcon => _selectedIcon;

    private string _selectedIcon = "&#xf0c1;"; // Default link icon
    private ShortcutModel? _editingShortcut;

    public AddShortcutDialog()
    {
        InitializeComponent();
        SelectedIconPreview.Text = _selectedIcon;
    }

    // Constructor for editing existing shortcut
    public AddShortcutDialog(ShortcutModel shortcut) : this()
    {
        _editingShortcut = shortcut;
        NameTextBox.Text = shortcut.Name;
        TypeComboBox.SelectedIndex = (int)shortcut.Type;
        _selectedIcon = shortcut.IconCode;
        SelectedIconPreview.Text = _selectedIcon;

        // Set submit button text to "保存"
        SubmitButton.Content = "保存";

        // Update title
        var titleBar = this.FindControl<Border>("TitleBar");
        if (titleBar != null)
        {
            var titleText = titleBar.FindDescendantOfType<TextBlock>();
            if (titleText != null)
            {
                titleText.Text = "&#xf044; 编辑快捷方式";
            }
        }

        switch (shortcut.Type)
        {
            case ShortcutType.Url:
                UrlTextBox.Text = shortcut.Target;
                break;
            case ShortcutType.Application:
            case ShortcutType.Folder:
                PathTextBox.Text = shortcut.Target;
                break;
        }
    }

    private ShortcutType GetShortcutType()
    {
        return TypeComboBox.SelectedIndex switch
        {
            0 => ShortcutType.Url,
            1 => ShortcutType.Application,
            2 => ShortcutType.Folder,
            _ => ShortcutType.Url
        };
    }

    private string GetTarget()
    {
        return TypeComboBox.SelectedIndex switch
        {
            0 => UrlTextBox.Text ?? string.Empty,
            1 or 2 => PathTextBox.Text ?? string.Empty,
            _ => string.Empty
        };
    }

    private void IconButton_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is string iconCode)
        {
            _selectedIcon = iconCode;
            SelectedIconPreview.Text = _selectedIcon;
        }
    }

    private async void BrowseButton_Click(object? sender, RoutedEventArgs e)
    {
        var topLevel = GetTopLevel(this);
        if (topLevel == null) return;

        if (TypeComboBox.SelectedIndex == 1) // Application
        {
            var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "选择应用程序",
                AllowMultiple = false,
                FileTypeFilter = new[]
                {
                    new FilePickerFileType("应用程序") { Patterns = new[] { "*.exe" } }
                }
            });

            if (files.Count > 0)
            {
                PathTextBox.Text = files[0].Path.LocalPath;
            }
        }
        else if (TypeComboBox.SelectedIndex == 2) // Folder
        {
            var folders = await topLevel.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
            {
                Title = "选择文件夹",
                AllowMultiple = false
            });

            if (folders.Count > 0)
            {
                PathTextBox.Text = folders[0].Path.LocalPath;
            }
        }
    }

    private void TypeComboBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        // Check if controls are initialized (avoid NullReferenceException during InitializeComponent)
        if (TargetLabel == null || UrlTextBox == null || PathTextBox == null || BrowseButton == null || SelectedIconPreview == null)
            return;

        if (TypeComboBox.SelectedIndex == 0) // URL
        {
            TargetLabel.Text = "URL：";
            UrlTextBox.IsVisible = true;
            PathTextBox.IsVisible = false;
            BrowseButton.IsVisible = false;

            // Suggest default icon if not customized
            if (_selectedIcon == "&#xf121;" || _selectedIcon == "&#xf07c;") // code or folder
            {
                _selectedIcon = "&#xf0c1;"; // link
                SelectedIconPreview.Text = _selectedIcon;
            }
        }
        else if (TypeComboBox.SelectedIndex == 1) // Application
        {
            TargetLabel.Text = "应用程序路径：";
            UrlTextBox.IsVisible = false;
            PathTextBox.IsVisible = true;
            BrowseButton.IsVisible = true;

            if (_selectedIcon == "&#xf0c1;" || _selectedIcon == "&#xf07c;") // link or folder
            {
                _selectedIcon = "&#xf121;"; // code
                SelectedIconPreview.Text = _selectedIcon;
            }
        }
        else if (TypeComboBox.SelectedIndex == 2) // Folder
        {
            TargetLabel.Text = "文件夹路径：";
            UrlTextBox.IsVisible = false;
            PathTextBox.IsVisible = true;
            BrowseButton.IsVisible = true;

            if (_selectedIcon == "&#xf0c1;" || _selectedIcon == "&#xf121;") // link or code
            {
                _selectedIcon = "&#xf07c;"; // folder
                SelectedIconPreview.Text = _selectedIcon;
            }
        }
    }

    private void AddButton_Click(object? sender, RoutedEventArgs e)
    {
        System.Diagnostics.Debug.WriteLine($"Name: '{ShortcutName}'");
        System.Diagnostics.Debug.WriteLine($"Target: '{ShortcutTarget}'");
        System.Diagnostics.Debug.WriteLine($"Type: {GetShortcutType()}");

        if (string.IsNullOrWhiteSpace(ShortcutName))
        {
            System.Diagnostics.Debug.WriteLine("Validation failed: Name is empty");
            return;
        }

        if (string.IsNullOrWhiteSpace(ShortcutTarget))
        {
            System.Diagnostics.Debug.WriteLine("Validation failed: Target is empty");
            return;
        }

        // Validate URL format for URL type
        if (GetShortcutType() == ShortcutType.Url)
        {
            if (!Uri.TryCreate(ShortcutTarget, UriKind.Absolute, out _))
            {
                System.Diagnostics.Debug.WriteLine("Validation failed: Invalid URL format");
                return;
            }
        }

        System.Diagnostics.Debug.WriteLine("Validation passed, closing dialog");
        Close(true);
    }

    private void CancelButton_Click(object? sender, RoutedEventArgs e)
    {
        Close(false);
    }

    private void CloseButton_Click(object? sender, RoutedEventArgs e)
    {
        Close(false);
    }

    private void TitleBar_PointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            BeginMoveDrag(e);
        }
    }
}

// Extension method to find descendant controls
public static class ControlExtensions
{
    public static T? FindDescendantOfType<T>(this Control control) where T : Control
    {
        if (control is T result)
        {
            return result;
        }

        if (control is Panel panel)
        {
            foreach (var child in panel.Children)
            {
                if (child is Control childControl)
                {
                    var found = FindDescendantOfType<T>(childControl);
                    if (found != null)
                        return found;
                }
            }
        }
        else if (control is ContentControl contentControl && contentControl.Content is Control contentChild)
        {
            return FindDescendantOfType<T>(contentChild);
        }
        else if (control is Decorator decorator && decorator.Child is Control decoratorChild)
        {
            return FindDescendantOfType<T>(decoratorChild);
        }

        return null;
    }
}
