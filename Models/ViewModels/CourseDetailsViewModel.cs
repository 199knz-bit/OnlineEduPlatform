using OnlineEduPlatform.Models;

namespace OnlineEduPlatform.Models.ViewModels
{
    public class CourseDetailsViewModel
    {
        public Course Course { get; set; } = null!;
        public bool IsEnrolled { get; set; }
        public bool IsOwner { get; set; } 
    }
}