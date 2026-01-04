using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using project_manager.Models;
using project_manager.Services;

namespace project_manager.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly ProjectService _projectService;
    private readonly GitService _gitService;
    private readonly FileSystemService _fileSystemService;
    private readonly TerminalService _terminalService;
    private readonly ShortcutService _shortcutService;

    [ObservableProperty]
    private ObservableCollection<ProjectModel> _projects;

    [ObservableProperty]
    private ProjectModel? _selectedProject;

    [ObservableProperty]
    private ProjectDetailViewModel? _projectDetailViewModel;

    [ObservableProperty]
    private bool _isProjectDetailVisible;

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private ObservableCollection<ShortcutModel> _shortcuts;

    public MainWindowViewModel()
    {
        _projectService = new ProjectService();
        _gitService = new GitService();
        _fileSystemService = new FileSystemService();
        _terminalService = new TerminalService();
        _shortcutService = new ShortcutService();

        _projects = new ObservableCollection<ProjectModel>(_projectService.GetAllProjects());
        _shortcuts = new ObservableCollection<ShortcutModel>(_shortcutService.GetAllShortcuts());
    }

    [RelayCommand]
    private async Task AddProject()
    {
        var dialog = new Views.AddProjectDialog();
        var mainWindow = Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop
            ? desktop.MainWindow
            : null;

        if (mainWindow == null) return;

        var result = await dialog.ShowDialog<bool>(mainWindow);

        if (result)
        {
            try
            {
                var project = _projectService.AddProject(
                    dialog.ProjectName,
                    dialog.ProjectPath,
                    dialog.ProjectDescription
                );
                Projects.Add(project);
            }
            catch (System.Exception ex)
            {
                // Handle error - in a real app, show an error dialog
                System.Diagnostics.Debug.WriteLine($"Error adding project: {ex.Message}");
            }
        }
    }

    [RelayCommand]
    private void SelectProject(ProjectModel project)
    {
        SelectedProject = project;
        ProjectDetailViewModel = new ProjectDetailViewModel(project);
        IsProjectDetailVisible = true;
        _projectService.UpdateLastAccessed(project.Id);
    }

    [RelayCommand]
    private void BackToList()
    {
        IsProjectDetailVisible = false;
        SelectedProject = null;
        ProjectDetailViewModel = null;
    }

    [RelayCommand]
    private void DeleteProject(ProjectModel project)
    {
        _projectService.DeleteProject(project.Id);
        Projects.Remove(project);
        if (SelectedProject?.Id == project.Id)
        {
            BackToList();
        }
    }

    [RelayCommand]
    private void OpenTerminal(ProjectModel project)
    {
        _terminalService.OpenWindowsTerminal(project.Path);
    }

    partial void OnSearchTextChanged(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            Projects = new ObservableCollection<ProjectModel>(_projectService.GetAllProjects());
        }
        else
        {
            var filtered = _projectService.GetAllProjects()
                .Where(p => p.Name.Contains(value, System.StringComparison.OrdinalIgnoreCase) ||
                           p.Description.Contains(value, System.StringComparison.OrdinalIgnoreCase))
                .ToList();
            Projects = new ObservableCollection<ProjectModel>(filtered);
        }
    }

    [RelayCommand]
    private async Task AddShortcut()
    {
        var dialog = new Views.AddShortcutDialog();
        var mainWindow = Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop
            ? desktop.MainWindow
            : null;

        if (mainWindow == null) return;

        var result = await dialog.ShowDialog<bool>(mainWindow);

        if (result)
        {
            try
            {
                var shortcut = _shortcutService.AddShortcut(
                    dialog.ShortcutName,
                    dialog.ShortcutTarget,
                    dialog.ShortcutType,
                    dialog.ShortcutIcon
                );
                Shortcuts.Add(shortcut);
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error adding shortcut: {ex.Message}");
            }
        }
    }

    [RelayCommand]
    private async Task EditShortcut(ShortcutModel shortcut)
    {
        var dialog = new Views.AddShortcutDialog(shortcut);
        var mainWindow = Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop
            ? desktop.MainWindow
            : null;

        if (mainWindow == null) return;

        var result = await dialog.ShowDialog<bool>(mainWindow);

        if (result)
        {
            shortcut.Name = dialog.ShortcutName;
            shortcut.Target = dialog.ShortcutTarget;
            shortcut.Type = dialog.ShortcutType;
            shortcut.IconCode = dialog.ShortcutIcon;
            _shortcutService.UpdateShortcut(shortcut);
        }
    }

    [RelayCommand]
    private void DeleteShortcut(ShortcutModel shortcut)
    {
        _shortcutService.DeleteShortcut(shortcut.Id);
        Shortcuts.Remove(shortcut);
    }

    [RelayCommand]
    private void OpenShortcut(ShortcutModel shortcut)
    {
        _shortcutService.OpenShortcut(shortcut);
    }
}