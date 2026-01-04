using System.Collections.Generic;

namespace project_manager.Models;

public class DiskUsageModel
{
    public long TotalBytes { get; set; }
    public string TotalSize { get; set; } = string.Empty;
    public List<FileTypeUsage> FileTypeUsages { get; set; } = new();
    public List<FolderUsage> LargestFolders { get; set; } = new();
}

public class FileTypeUsage
{
    public string Extension { get; set; } = string.Empty;
    public int FileCount { get; set; }
    public long SizeInBytes { get; set; }
    public string Size { get; set; } = string.Empty;
    public double Percentage { get; set; }
}

public class FolderUsage
{
    public string Path { get; set; } = string.Empty;
    public long SizeInBytes { get; set; }
    public string Size { get; set; } = string.Empty;
    public double Percentage { get; set; }
}
