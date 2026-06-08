using System.ComponentModel.DataAnnotations;

namespace Tutorial10.Models;

public class AssignCourseModel
{
    [Required]
    [Range(1, int.MaxValue)]
    public int CourseId { get; set; }
}