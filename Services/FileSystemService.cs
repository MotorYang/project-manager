using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using project_manager.Models;

namespace project_manager.Services;

public class FileSystemService
{
    public DiskUsageModel AnalyzeDiskUsage(string directoryPath)
    {
        if (!Directory.Exists(directoryPath))
        {
            throw new DirectoryNotFoundException($"Directory not found: {directoryPath}");
        }

        var fileTypeDict = new Dictionary<string, (int count, long size)>();
        var folderSizes = new Dictionary<string, long>();
        long totalBytes = 0;

        try
        {
            AnalyzeDirectory(directoryPath, directoryPath, fileTypeDict, folderSizes, ref totalBytes);
        }
        catch
        {
        }

        var fileTypeUsages = fileTypeDict
            .Select(kvp => new FileTypeUsage
            {
                Extension = string.IsNullOrEmpty(kvp.Key) ? "No Extension" : kvp.Key,
                FileCount = kvp.Value.count,
                SizeInBytes = kvp.Value.size,
                Size = FormatFileSize(kvp.Value.size),
                Percentage = totalBytes > 0 ? (double)kvp.Value.size / totalBytes * 100 : 0
            })
            .OrderByDescending(f => f.SizeInBytes)
            .Take(10)
            .ToList();

        var largestFolders = folderSizes
            .Select(kvp => new FolderUsage
            {
                Path = kvp.Key.Replace(directoryPath, "").TrimStart(Path.DirectorySeparatorChar),
                SizeInBytes = kvp.Value,
                Size = FormatFileSize(kvp.Value),
                Percentage = totalBytes > 0 ? (double)kvp.Value / totalBytes * 100 : 0
            })
            .OrderByDescending(f => f.SizeInBytes)
            .Take(10)
            .ToList();

        return new DiskUsageModel
        {
            TotalBytes = totalBytes,
            TotalSize = FormatFileSize(totalBytes),
            FileTypeUsages = fileTypeUsages,
            LargestFolders = largestFolders
        };
    }

    private void AnalyzeDirectory(
        string currentPath,
        string rootPath,
        Dictionary<string, (int count, long size)> fileTypeDict,
        Dictionary<string, long> folderSizes,
        ref long totalBytes)
    {
        try
        {
            long folderSize = 0;

            foreach (var file in Directory.GetFiles(currentPath))
            {
                try
                {
                    var fileInfo = new FileInfo(file);
                    var size = fileInfo.Length;
                    var extension = fileInfo.Extension.ToLowerInvariant();

                    if (fileTypeDict.ContainsKey(extension))
                    {
                        var current = fileTypeDict[extension];
                        fileTypeDict[extension] = (current.count + 1, current.size + size);
                    }
                    else
                    {
                        fileTypeDict[extension] = (1, size);
                    }

                    folderSize += size;
                    totalBytes += size;
                }
                catch
                {
                }
            }

            foreach (var directory in Directory.GetDirectories(currentPath))
            {
                try
                {
                    var dirInfo = new DirectoryInfo(directory);
                    if (dirInfo.Name == ".git" || dirInfo.Name == "node_modules" ||
                        dirInfo.Name == "bin" || dirInfo.Name == "obj")
                    {
                        continue;
                    }

                    long subFolderSize = 0;
                    var beforeTotal = totalBytes;
                    AnalyzeDirectory(directory, rootPath, fileTypeDict, folderSizes, ref totalBytes);
                    subFolderSize = totalBytes - beforeTotal;
                    folderSize += subFolderSize;
                }
                catch
                {
                }
            }

            if (currentPath != rootPath)
            {
                folderSizes[currentPath] = folderSize;
            }
        }
        catch
        {
        }
    }

    public static string FormatFileSize(long bytes)
    {
        string[] sizes = { "B", "KB", "MB", "GB", "TB" };
        double len = bytes;
        int order = 0;

        while (len >= 1024 && order < sizes.Length - 1)
        {
            order++;
            len = len / 1024;
        }

        return $"{len:0.##} {sizes[order]}";
    }
}
