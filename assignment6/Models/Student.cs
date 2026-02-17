using System.ComponentModel.DataAnnotations;

namespace assignment6.Models
{
    public class Student
    {
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Course is required")]
        public string Course { get; set; }
    }
}

