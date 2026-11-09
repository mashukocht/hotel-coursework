using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hotel.DomainModel.Entities;

[Table("users")]
public class User
{
    [Key]
    [Column("user_id")]
    public int UserId { get; set; }

    [Required]
    [StringLength(50)]
    [Column("login")]
    public string Login { get; set; } = "";

    [Required]
    [Column("password_hash")]
    public string PasswordHash { get; set; } = "";

    [Required]
    [StringLength(100)]
    [Column("full_name")]
    public string FullName { get; set; } = "";

    [Column("role")]
    public string Role { get; set; } = "admin"; // пока оставим строкой
}