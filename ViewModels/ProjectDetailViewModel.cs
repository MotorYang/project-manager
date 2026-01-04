using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using project_manager.Models;
using project_manager.Services;

namespace project_manager.ViewModels;

public partial class ProjectDetailViewModel : ViewModelBase
{
    private readonly GitService _gitService;
    private readonly FileSystemService _fileSystemService;
    private readonly TerminalService _terminalService;
    private readonly EncryptionService _encryptionService;
    private readonly DocumentService _documentService;
    private readonly CredentialService _credentialService;
    private readonly ProjectService _projectService;

    [ObservableProperty]
    private ProjectModel? _project;

    [ObservableProperty]
    private GitStatusModel? _gitStatus;

    [ObservableProperty]
    private DiskUsageModel? _diskUsage;

    [ObservableProperty]
    private int _selectedTabIndex;

    [ObservableProperty]
    private bool _isLoadingGit;

    [ObservableProperty]
    private bool _isLoadingDisk;

    [ObservableProperty]
    private DocumentModel? _selectedDocument;

    public ProjectDetailViewModel()
    {
        _gitService = new GitService();
        _fileSystemService = new FileSystemService();
        _terminalService = new TerminalService();
        _encryptionService = new EncryptionService();
        _projectService = new ProjectService();
        _documentService = new DocumentService(_projectService);
        _credentialService = new CredentialService(_projectService, _encryptionService);
    }

    public ProjectDetailViewModel(ProjectModel project) : this()
    {
        Project = project;
        _ = LoadGitStatusAsync();
    }

    [RelayCommand]
    private void OpenFolder()
    {
        if (Project != null && Directory.Exists(Project.Path))
        {
            Process.Start("explorer.exe", Project.Path);
        }
    }

    [RelayCommand]
    private void OpenTerminal()
    {
        if (Project != null)
        {
            _terminalService.OpenWindowsTerminal(Project.Path);
        }
    }

    [RelayCommand]
    private async Task LoadGitStatusAsync()
    {
        if (Project == null) return;

        IsLoadingGit = true;
        try
        {
            await Task.Run(() =>
            {
                GitStatus = _gitService.GetStatus(Project.Path);
            });
        }
        finally
        {
            IsLoadingGit = false;
        }
    }

    [RelayCommand]
    private async Task LoadDiskUsageAsync()
    {
        if (Project == null) return;

        IsLoadingDisk = true;
        try
        {
            await Task.Run(() =>
            {
                DiskUsage = _fileSystemService.AnalyzeDiskUsage(Project.Path);
            });
        }
        finally
        {
            IsLoadingDisk = false;
        }
    }

    [RelayCommand]
    private void AddDocument()
    {
        if (Project == null) return;

        var doc = _documentService.CreateDocument(Project.Id, "New Document", "# New Document\n\nStart writing...");
        Project.Documents.Add(doc);
    }

    [RelayCommand]
    private void DeleteDocument(DocumentModel document)
    {
        if (Project == null) return;

        _documentService.DeleteDocument(Project.Id, document.Id);
        Project.Documents.Remove(document);
    }

    [RelayCommand]
    private void SelectDocument(DocumentModel document)
    {
        SelectedDocument = document;
    }

    partial void OnSelectedTabIndexChanged(int value)
    {
        if (value == 1 && GitStatus == null)
        {
            _ = LoadGitStatusAsync();
        }
        else if (value == 2 && DiskUsage == null)
        {
            _ = LoadDiskUsageAsync();
        }
    }
}
