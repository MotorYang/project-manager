using System;
using System.Diagnostics;
using System.IO;

namespace project_manager.Services;

public class TerminalService
{
    public void OpenTerminal(string workingDirectory)
    {
        if (!System.IO.Directory.Exists(workingDirectory))
        {
            return;
        }

        var processStartInfo = new ProcessStartInfo
        {
            FileName = "cmd.exe",
            WorkingDirectory = workingDirectory,
            UseShellExecute = true
        };

        Process.Start(processStartInfo);
    }

    public void OpenPowerShell(string workingDirectory)
    {
        if (!System.IO.Directory.Exists(workingDirectory))
        {
            return;
        }

        var processStartInfo = new ProcessStartInfo
        {
            FileName = "powershell.exe",
            WorkingDirectory = workingDirectory,
            UseShellExecute = true
        };

        Process.Start(processStartInfo);
    }

    public void OpenWindowsTerminal(string workingDirectory)
    {
        if (!Directory.Exists(workingDirectory))
            return;
        workingDirectory = workingDirectory.Trim().Trim('"');
        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = "wt.exe",
                Arguments = $"-d {workingDirectory}",
                UseShellExecute = true,
                WorkingDirectory = workingDirectory
            };

            Process.Start(psi);
        }
        catch
        {
            OpenPowerShell(workingDirectory);
        }
    }

}
