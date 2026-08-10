using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tour_Management.Domain.Entities;

/// <summary>
/// Represents a travel tour offered by the system.
/// </summary>
[Table("tours", Schema = "public")]
public sealed class Tour
{
    [Column("id", TypeName = "integer")]
    public int Id { get; set; }

    [Required, MaxLength(150)]
    [Column("name", TypeName = "character varying(150)")]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    [Column("place", TypeName = "character varying(120)")]
    public string Place { get; set; } = string.Empty;

    [Range(1, 365)]
    [Column("days", TypeName = "integer")]
    public int Days { get; set; }

    [Range(0.01, 999999.99)]
    [Column("price", TypeName = "numeric(18,2)")]
    public decimal Price { get; set; }

    [MaxLength(500)]
    [Column("locations", TypeName = "character varying(500)")]
    public string Locations { get; set; } = string.Empty;

    [MaxLength(4000)]
    [Column("description", TypeName = "text")]
    public string Description { get; set; } = string.Empty;

    [MaxLength(260)]
    [Column("image_file_name", TypeName = "character varying(260)")]
    public string? ImageFileName { get; set; }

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
