using System.Collections.Generic;

namespace project_manager.Models;

public class GitStatusModel
{
    public string CurrentBranch { get; set; } = string.Empty;
    public bool IsClean { get; set; }
    public int AheadBy { get; set; }
    public int BehindBy { get; set; }
    public List<string> ModifiedFiles { get; set; } = new();
    public List<string> AddedFiles { get; set; } = new();
    public List<string> DeletedFiles { get; set; } = new();
    public List<string> UntrackedFiles { get; set; } = new();
    public string LatestCommitMessage { get; set; } = string.Empty;
    public string LatestCommitAuthor { get; set; } = string.Empty;
    public string LatestCommitSha { get; set; } = string.Empty;
}
