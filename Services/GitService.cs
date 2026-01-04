using System;
using System.IO;
using System.Linq;
using LibGit2Sharp;
using project_manager.Models;

namespace project_manager.Services;

public class GitService
{
    public GitStatusModel? GetStatus(string repositoryPath)
    {
        if (!IsGitRepository(repositoryPath))
        {
            return null;
        }

        try
        {
            using var repo = new Repository(repositoryPath);
            var status = repo.RetrieveStatus();
            var currentBranch = repo.Head;
            var tracking = currentBranch.TrackedBranch;

            var gitStatus = new GitStatusModel
            {
                CurrentBranch = currentBranch.FriendlyName,
                IsClean = !status.IsDirty,
                ModifiedFiles = status.Modified.Select(m => m.FilePath).ToList(),
                AddedFiles = status.Added.Select(a => a.FilePath).ToList(),
                DeletedFiles = status.Removed.Select(r => r.FilePath).ToList(),
                UntrackedFiles = status.Untracked.Select(u => u.FilePath).ToList()
            };

            if (tracking != null)
            {
                var divergence = repo.ObjectDatabase.CalculateHistoryDivergence(currentBranch.Tip, tracking.Tip);
                gitStatus.AheadBy = divergence?.AheadBy ?? 0;
                gitStatus.BehindBy = divergence?.BehindBy ?? 0;
            }

            var lastCommit = repo.Head.Tip;
            if (lastCommit != null)
            {
                gitStatus.LatestCommitMessage = lastCommit.MessageShort;
                gitStatus.LatestCommitAuthor = lastCommit.Author.Name;
                gitStatus.LatestCommitSha = lastCommit.Sha[..7];
            }

            return gitStatus;
        }
        catch
        {
            return null;
        }
    }

    public bool IsGitRepository(string path)
    {
        try
        {
            return Repository.IsValid(path);
        }
        catch
        {
            return false;
        }
    }

    public string[] GetBranches(string repositoryPath)
    {
        if (!IsGitRepository(repositoryPath))
        {
            return Array.Empty<string>();
        }

        try
        {
            using var repo = new Repository(repositoryPath);
            return repo.Branches.Select(b => b.FriendlyName).ToArray();
        }
        catch
        {
            return Array.Empty<string>();
        }
    }

    public bool CheckoutBranch(string repositoryPath, string branchName)
    {
        if (!IsGitRepository(repositoryPath))
        {
            return false;
        }

        try
        {
            using var repo = new Repository(repositoryPath);
            var branch = repo.Branches[branchName];
            if (branch != null)
            {
                Commands.Checkout(repo, branch);
                return true;
            }
            return false;
        }
        catch
        {
            return false;
        }
    }

    public Commit[] GetRecentCommits(string repositoryPath, int count = 10)
    {
        if (!IsGitRepository(repositoryPath))
        {
            return Array.Empty<Commit>();
        }

        try
        {
            using var repo = new Repository(repositoryPath);
            return repo.Commits.Take(count).ToArray();
        }
        catch
        {
            return Array.Empty<Commit>();
        }
    }
}
