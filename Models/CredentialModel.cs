using System;

namespace project_manager.Models;

public class CredentialModel
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public CredentialType Type { get; set; }
    public string EncryptedData { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public Guid ProjectId { get; set; }
}

public enum CredentialType
{
    Database,
    Redis,
    AdminPanel,
    ApiKey,
    Other
}
