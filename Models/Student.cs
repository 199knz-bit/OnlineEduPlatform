using System.Runtime.CompilerServices;

namespace OnlineEduPlatform.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty ;
        public string? UserId { get; set; }
        public List<Course> Courses { get; set; } = new();
    }
}
