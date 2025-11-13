namespace Student_Service.Services
{
    public interface ICourseService
    {
        
        Task<CourseInfo?> GetCourseAsync(int courseId);
    }
    public class CourseInfo
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Instructor { get; set; } = string.Empty;
        public int Credits { get; set; }
    }
}
