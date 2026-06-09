namespace Task_10.DTOs
{
    public record StudentDto(
        int Id, 
        string IndexNumber, 
        string FirstName, 
        string LastName, 
        string Email, 
        int Semester
    );

    public record CourseDto(
        int Id, 
        string Name, 
        int Ects
    );

    public record StudentCourseDto(
        int StudentId, 
        int CourseId, 
        DateTime AssignedAt
    );
    
   
    public class CreateStudentModel
    {
        public string IndexNumber { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int Semester { get; set; } = 1;
    }
}