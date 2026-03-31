using System.ComponentModel.DataAnnotations;

namespace CRUDAppUsingASPCoreWebAPI.Models
{
    public class Student
    {
        public int id { get; set; }

        [Required]
        public string studentName { get; set; }

        [Required]
        public string studentGender { get; set; }

        public int? age { get; set; }        // nullable, removed [Required]

        public int? standard { get; set; }   // nullable, removed [Required]

        [Required]
        public string fatherName { get; set; }
    }
}