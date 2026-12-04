using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BanhaTask02.Entities
{
    public class Course
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int Duration { get; set; }

        [ForeignKey("Department")]
        public int DeptId { get; set; }

        public Department? Department { get; set; }
    }
}
