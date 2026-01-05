using System.Diagnostics;
using System.IO;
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
    private readonly MarkdownRenderService _markdownRenderService;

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

    public string PreviewContent => _markdownRenderService.RenderToFormattedText(SelectedDocument?.Content ?? "");

    public ProjectDetailViewModel()
    {
        _gitService = new GitService();
        _fileSystemService = new FileSystemService();
        _terminalService = new TerminalService();
        _encryptionService = new EncryptionService();
        _projectService = new ProjectService();
        _documentService = new DocumentService(_projectService);
        _credentialService = new CredentialService(_projectService, _encryptionService);
        _markdownRenderService = new MarkdownRenderService();
    }

    public ProjectDetailViewModel(ProjectModel project) : this()
    {
        Project = project;
        _ = LoadGitStatusAsync();

        // 默认选中第一个文档
        if (Project.Documents.Count > 0)
        {
            SelectedDocument = Project.Documents[0];
            if (SelectedDocument != null)
            {
                SelectedDocument.PropertyChanged += OnSelectedDocumentPropertyChanged;
            }
        }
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

        var doc = _documentService.CreateDocument(Project.Id, "新文档", "# 新文档\n\n开始编辑...");
        Project.Documents.Add(doc);

        // 自动选中新创建的文档
        SelectDocumentCommand.Execute(doc);
    }

    [RelayCommand]
    private void DeleteDocument(DocumentModel document)
    {
        if (Project == null) return;

        // 取消订阅被删除文档的事件
        if (document != null)
        {
            document.PropertyChanged -= OnSelectedDocumentPropertyChanged;
        }

        // 记录当前文档在列表中的索引
        var index = Project.Documents.IndexOf(document);
        var wasSelected = SelectedDocument == document;

        // 删除文档
        _documentService.DeleteDocument(Project.Id, document.Id);
        Project.Documents.Remove(document);

        // 如果删除的是当前选中的文档，自动选中其他文档
        if (wasSelected && Project.Documents.Count > 0)
        {
            // 优先选择同位置的文档，如果没有则选择前一个
            var newIndex = index < Project.Documents.Count ? index : Project.Documents.Count - 1;
            SelectDocumentCommand.Execute(Project.Documents[newIndex]);
        }
        else if (Project.Documents.Count == 0)
        {
            // 如果没有文档了，清空选中
            SelectedDocument = null;
        }
    }

    [RelayCommand]
    private void SelectDocument(DocumentModel document)
    {
        // Unsubscribe from previous document's property changes
        if (SelectedDocument != null)
        {
            SelectedDocument.PropertyChanged -= OnSelectedDocumentPropertyChanged;
        }

        SelectedDocument = document;

        // Subscribe to new document's property changes
        if (SelectedDocument != null)
        {
            SelectedDocument.PropertyChanged += OnSelectedDocumentPropertyChanged;
        }
    }

    private void OnSelectedDocumentPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(DocumentModel.Content))
        {
            OnPropertyChanged(nameof(PreviewContent));
        }
    }

    [RelayCommand]
    private void SaveDocument()
    {
        if (Project == null || SelectedDocument == null) return;

        _documentService.UpdateDocument(Project.Id, SelectedDocument.Id, SelectedDocument.Title, SelectedDocument.Content);
    }

    partial void OnSelectedDocumentChanged(DocumentModel? value)
    {
        OnPropertyChanged(nameof(PreviewContent));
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
