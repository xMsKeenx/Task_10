using System.Net.Http.Json;
using Task_10.DTOs;

namespace UniversityBlazorClient
{
    public class StudentsApiClient
    {
        private readonly HttpClient _http;

        public StudentsApiClient(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<StudentDto>> GetStudentsAsync()
        {
            return await _http.GetFromJsonAsync<List<StudentDto>>("api/students") ?? new List<StudentDto>();
        }

        public async Task<StudentDetailsResponse?> GetStudentDetailsAsync(int id)
        {
            var response = await _http.GetAsync($"api/students/{id}");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<StudentDetailsResponse>();
        }

        public async Task<bool> CreateStudentAsync(CreateStudentModel model)
        {
            var response = await _http.PostAsJsonAsync("api/students", model);
            return response.IsSuccessStatusCode;
        }

        public async Task<List<CourseDto>> GetCoursesAsync()
        {
            return await _http.GetFromJsonAsync<List<CourseDto>>("api/courses") ?? new List<CourseDto>();
        }

        public async Task<bool> AssignCourseAsync(int studentId, int courseId)
        {
            var response = await _http.PostAsync($"api/students/{studentId}/courses?courseId={courseId}", null);
            return response.IsSuccessStatusCode;
        }
    }

    public class StudentDetailsResponse
    {
        public StudentDto Student { get; set; } = null!;
        public List<CourseDto> Courses { get; set; } = new();
    }
}