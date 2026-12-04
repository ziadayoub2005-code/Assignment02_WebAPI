using System.ComponentModel.DataAnnotations;

namespace BanhaTask02.Entities
{
    public class Department
    {
        [Key]
        public int stID { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public List<Course> Courses { get; set; } = new List<Course>();
    }
}
