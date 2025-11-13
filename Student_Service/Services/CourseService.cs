using System.Text.Json;

namespace Student_Service.Services
{
    public class CourseService: ICourseService
    {
        private readonly HttpClient _httpClient;

        public CourseService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<CourseInfo?> GetCourseAsync(int courseId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/courses/{courseId}");

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var course = JsonSerializer.Deserialize<CourseInfo>(content, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    return course;
                }
                return null;
            }
            catch (HttpRequestException)
            {
                return null;
            }
        }
    }
}
