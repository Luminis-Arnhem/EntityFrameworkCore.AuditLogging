using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Luminis.EntityFrameworkCore.AuditLogging.Models;

[Table("AuditLog", Schema = "audit")]
public class AuditLog
{
    [Key]
    public int Id { get; set; }

    [MaxLength(100)]
    public string TableName { get; set; } = null!;

    public DateTimeOffset DateTime { get; set; }

    public string KeyValues { get; set; } = null!;

    public string? OldValues { get; set; }

    public string? NewValues { get; set; }

    public Guid? TransactionId { get; set; }

    [MaxLength(100)]
    public string? UserId { get; set; }

    public Guid ApplicationId { get; set; } = Guid.Empty;

    public Action Action { get; set; }
}
