namespace SimpleEDMS.model;

public class Worker
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public WorkerPosition Position { get; set; }
    public string Department { get; set; } = string.Empty;
    public Guid? ManagerId { get; set; }
    public Worker? Manager { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<Worker> Subordinates { get; set; } = new List<Worker>();
    public ICollection<Document> AuthoredDocuments { get; set; } = new List<Document>();
    public ICollection<DocumentFlow> AssignedDocumentFlows { get; set; } = new List<DocumentFlow>();
    public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
}
