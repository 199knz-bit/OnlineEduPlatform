using System.ComponentModel.DataAnnotations;
using OnlineEduPlatform.Models;

namespace OnlineEduPlatform.Models.ViewModels
{
    public class CreateCourseViewModel
    {
        [Required(ErrorMessage = "Името на курса е задължително.")]
        [Display(Name = "Име на курса")]
        public string Name { get; set; } = string.Empty;

        // Това поле се използва само когато Admin създава курс
        [Display(Name = "Учител")]
        public int? SelectedTeacherId { get; set; }

        // Списък с учители, който да попълним, ако потребителят е Admin
        public List<Teacher> AvailableTeachers { get; set; } = new();
    }
}