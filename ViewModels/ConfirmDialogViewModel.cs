using System;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;

namespace project_manager.ViewModels;

public class ConfirmDialogViewModel
{
    public string Title { get; }
    public string Message { get; }

    public ICommand ConfirmCommand { get; }
    public ICommand CancelCommand { get; }

    public event Action<bool>? RequestClose;

    public ConfirmDialogViewModel(string title, string message)
    {
        Title = title;
        Message = message;

        ConfirmCommand = new RelayCommand(() => RequestClose?.Invoke(true));
        CancelCommand  = new RelayCommand(() => RequestClose?.Invoke(false));
    }
}