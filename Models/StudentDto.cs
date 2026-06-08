using System.ComponentModel.DataAnnotations;

namespace Tutorial10.Models;

public class StudentDto
{
    public int Id { get; set; }

    [Required]
    public string IndexNumber { get; set; } = string.Empty;

    [Required]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [Range(1, 8)]
    public int Semester { get; set; }
}