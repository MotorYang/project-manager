using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using project_manager.Models;

namespace project_manager.Services;

public class CredentialService
{
    private readonly ProjectService _projectService;
    private readonly EncryptionService _encryptionService;

    public CredentialService(ProjectService projectService, EncryptionService encryptionService)
    {
        _projectService = projectService;
        _encryptionService = encryptionService;
    }

    public CredentialModel AddCredential(Guid projectId, string name, CredentialType type, Dictionary<string, string> data, string password)
    {
        var project = _projectService.GetProject(projectId);
        if (project == null)
        {
            throw new InvalidOperationException("Project not found");
        }

        var jsonData = JsonConvert.SerializeObject(data);
        var encryptedData = _encryptionService.Encrypt(jsonData, password);

        var credential = new CredentialModel
        {
            Name = name,
            Type = type,
            EncryptedData = encryptedData,
            ProjectId = projectId
        };

        project.Credentials.Add(credential);
        _projectService.UpdateProject(project);

        return credential;
    }

    public Dictionary<string, string>? GetCredentialData(Guid projectId, Guid credentialId, string password)
    {
        var project = _projectService.GetProject(projectId);
        if (project == null) return null;

        var credential = project.Credentials.FirstOrDefault(c => c.Id == credentialId);
        if (credential == null) return null;

        try
        {
            var decryptedJson = _encryptionService.Decrypt(credential.EncryptedData, password);
            return JsonConvert.DeserializeObject<Dictionary<string, string>>(decryptedJson);
        }
        catch
        {
            return null;
        }
    }

    public void DeleteCredential(Guid projectId, Guid credentialId)
    {
        var project = _projectService.GetProject(projectId);
        if (project == null) return;

        var credential = project.Credentials.FirstOrDefault(c => c.Id == credentialId);
        if (credential == null) return;

        project.Credentials.Remove(credential);
        _projectService.UpdateProject(project);
    }

    public List<CredentialModel> GetProjectCredentials(Guid projectId)
    {
        var project = _projectService.GetProject(projectId);
        return project?.Credentials.ToList() ?? new List<CredentialModel>();
    }
}
