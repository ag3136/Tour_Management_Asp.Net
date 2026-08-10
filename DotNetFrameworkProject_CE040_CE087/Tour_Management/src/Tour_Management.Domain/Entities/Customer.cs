using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tour_Management.Domain.Entities;

/// <summary>
/// Represents a registered customer migrated from the legacy UserInfo table.
/// </summary>
[Table("customers", Schema = "public")]
public sealed class Customer
{
    [Column("id", TypeName = "integer")]
    public int Id { get; set; }

    [Required, EmailAddress, MaxLength(256)]
    [Column("email", TypeName = "character varying(256)")]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    [Column("first_name", TypeName = "character varying(100)")]
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    [Column("last_name", TypeName = "character varying(100)")]
    public string LastName { get; set; } = string.Empty;

    [MaxLength(30)]
    [Column("gender", TypeName = "character varying(30)")]
    public string? Gender { get; set; }

    [Column("date_of_birth", TypeName = "timestamp with time zone")]
    public DateTime? DateOfBirth { get; set; }

    [MaxLength(250)]
    [Column("street", TypeName = "character varying(250)")]
    public string? Street { get; set; }

    [MaxLength(100)]
    [Column("city", TypeName = "character varying(100)")]
    public string? City { get; set; }

    [MaxLength(100)]
    [Column("state", TypeName = "character varying(100)")]
    public string? State { get; set; }

    [Column("created_date", TypeName = "timestamp with time zone")]
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    [Column("modified_date", TypeName = "timestamp with time zone")]
    public DateTime? ModifiedDate { get; set; }

    [Column("is_active", TypeName = "boolean")]
    public bool IsActive { get; set; } = true;

    [Required, MaxLength(256)]
    [Column("created_by", TypeName = "character varying(256)")]
    public string CreatedBy { get; set; } = "system";

    [MaxLength(256)]
    [Column("modified_by", TypeName = "character varying(256)")]
    public string? ModifiedBy { get; set; }

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
