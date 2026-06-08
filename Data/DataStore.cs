using Tutorial10.Models;

namespace Tutorial10.Data;

public static class DataStore
{
    public static List<StudentDto> Students { get; } = new()
    {
        new StudentDto { Id = 1, IndexNumber = "s12345", FirstName = "John", LastName = "Doe", Email = "john.doe@edu.com", Semester = 3 },
        new StudentDto { Id = 2, IndexNumber = "s67890", FirstName = "Jane", LastName = "Smith", Email = "jane.smith@edu.com", Semester = 5 }
    };

    public static List<CourseDto> Courses { get; } = new()
    {
        new CourseDto { Id = 1, Name = "Web Programming", Ects = 5 },
        new CourseDto { Id = 2, Name = "Database Systems", Ects = 4 },
        new CourseDto { Id = 3, Name = "Software Engineering", Ects = 6 }
    };

    public static List<StudentCourseDto> StudentCourses { get; } = new()
    {
        new StudentCourseDto { StudentId = 1, CourseId = 1, AssignedAt = DateTime.Now.AddDays(-10) }
    };
}