using System.ComponentModel.DataAnnotations;

namespace PersonalProfileApp.Models;

public sealed class Student
{
    public int Id { get; set; }

    [Required]
    [StringLength(80)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(80)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [StringLength(120)]
    public string Specialty { get; set; } = string.Empty;

    public string? ProfileImagePath { get; set; }
}
