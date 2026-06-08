using System.Net.Http.Json;
using Tutorial10.Models;

namespace Tutorial10.Services;

public class StudentsApiClient
{
    private readonly HttpClient _httpClient;

    public StudentsApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<StudentDto>> GetStudentsAsync()
    {
        var response = await _httpClient.GetFromJsonAsync<List<StudentDto>>("api/students");
        return response ?? new List<StudentDto>();
    }

    public async Task<StudentDto?> GetStudentByIdAsync(int id)
    {
        var response = await _httpClient.GetAsync($"api/students/{id}");
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content.ReadFromJsonAsync<StudentDto>();
    }

    public async Task<StudentDto> CreateStudentAsync(StudentDto student)
    {
        var response = await _httpClient.PostAsJsonAsync("api/students", student);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<StudentDto>())!;
    }

    public async Task<List<CourseDto>> GetCoursesAsync()
    {
        var response = await _httpClient.GetFromJsonAsync<List<CourseDto>>("api/courses");
        return response ?? new List<CourseDto>();
    }

    public async Task<List<CourseDto>> GetAssignedCoursesAsync(int studentId)
    {
        var response = await _httpClient.GetFromJsonAsync<List<CourseDto>>($"api/students/{studentId}/courses");
        return response ?? new List<CourseDto>();
    }

    public async Task AssignCourseAsync(int studentId, int courseId)
    {
        var model = new AssignCourseModel { CourseId = courseId };
        var response = await _httpClient.PostAsJsonAsync($"api/students/{studentId}/courses", model);
        response.EnsureSuccessStatusCode();
    }
}
