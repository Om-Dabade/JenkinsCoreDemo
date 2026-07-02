using System.ComponentModel.DataAnnotations;

namespace JenkinsCoreDemo.Models
{
    public class Student
    {
        [Required]
        public int Id { get; set; }
        public string Name { get; set; }
        public int rollno { get; set; }
    }
}
