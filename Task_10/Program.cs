using Task_10.DTOs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazor", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowBlazor");

var students = new List<StudentDto>
{
    new(1, "s23456", "Jan", "Kowalski", "jan.kowalski@edu.pl", 3),
    new(2, "s34567", "Anna", "Nowak", "anna.nowak@edu.pl", 1)
};

var courses = new List<CourseDto>
{
    new(101, "Advanced Programming in .NET", 5),
    new(102, "Relational Databases (SQL)", 4),
    new(103, "Web Application Security", 6)
};

var studentCourses = new List<StudentCourseDto>
{
    new(1, 101, DateTime.UtcNow.AddDays(-10)),
    new(1, 102, DateTime.UtcNow.AddDays(-5))
};

app.MapGet("/api/students", () => Results.Ok(students));

app.MapGet("/api/students/{id:int}", (int id) =>
{
    var student = students.FirstOrDefault(s => s.Id == id);
    if (student is null) return Results.NotFound();
    
    var assignedCourseIds = studentCourses.Where(sc => sc.StudentId == id).Select(sc => sc.CourseId);
    var assignedCourses = courses.Where(c => assignedCourseIds.Contains(c.Id)).ToList();
    
    return Results.Ok(new { Student = student, Courses = assignedCourses });
});

app.MapPost("/api/students", (CreateStudentModel model) =>
{
    int newId = students.Any() ? students.Max(s => s.Id) + 1 : 1;
    var newStudent = new StudentDto(newId, model.IndexNumber, model.FirstName, model.LastName, model.Email, model.Semester);
    students.Add(newStudent);
    return Results.Created($"/api/students/{newId}", newStudent);
});

app.MapGet("/api/courses", () => Results.Ok(courses));

app.MapPost("/api/students/{id:int}/courses", (int id, int courseId) =>
{
    if (!students.Any(s => s.Id == id) || !courses.Any(c => c.Id == courseId))
        return Results.NotFound("Student or Course not found.");

    if (studentCourses.Any(sc => sc.StudentId == id && sc.CourseId == courseId))
        return Results.BadRequest("Course already assigned.");

    var assignment = new StudentCourseDto(id, courseId, DateTime.UtcNow);
    studentCourses.Add(assignment);
    return Results.Ok(assignment);
});

app.Run();