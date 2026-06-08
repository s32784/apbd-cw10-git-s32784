using Tutorial10.Components;
using Tutorial10.Data;
using Tutorial10.Models;
using Tutorial10.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddScoped<StateContainer>();

builder.Services.AddHttpClient<StudentsApiClient>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5200/");
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapGet("/api/students", () =>
    Results.Ok(DataStore.Students));

app.MapGet("/api/students/{id:int}", (int id) =>
{
    var student = DataStore.Students.FirstOrDefault(s => s.Id == id);
    return student is null ? Results.NotFound() : Results.Ok(student);
});

app.MapPost("/api/students", (StudentDto student) =>
{
    student.Id = DataStore.Students.Any() ? DataStore.Students.Max(s => s.Id) + 1 : 1;
    DataStore.Students.Add(student);
    return Results.Created($"/api/students/{student.Id}", student);
});

app.MapGet("/api/courses", () =>
    Results.Ok(DataStore.Courses));

app.MapGet("/api/students/{id:int}/courses", (int id) =>
{
    if (DataStore.Students.All(s => s.Id != id))
    {
        return Results.NotFound();
    }

    var assigned = DataStore.StudentCourses
        .Where(sc => sc.StudentId == id)
        .Join(DataStore.Courses, sc => sc.CourseId, c => c.Id, (sc, c) => c)
        .ToList();

    return Results.Ok(assigned);
});

app.MapPost("/api/students/{id:int}/courses", (int id, AssignCourseModel model) =>
{
    var studentExists = DataStore.Students.Any(s => s.Id == id);
    var courseExists = DataStore.Courses.Any(c => c.Id == model.CourseId);

    if (!studentExists || !courseExists)
    {
        return Results.BadRequest();
    }

    var alreadyAssigned = DataStore.StudentCourses
        .Any(sc => sc.StudentId == id && sc.CourseId == model.CourseId);

    if (!alreadyAssigned)
    {
        DataStore.StudentCourses.Add(new StudentCourseDto
        {
            StudentId = id,
            CourseId = model.CourseId,
            AssignedAt = DateTime.Now
        });
    }

    return Results.Ok();
});

app.Run();
