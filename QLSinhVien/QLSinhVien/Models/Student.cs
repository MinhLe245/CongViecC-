using System.ComponentModel.DataAnnotations.Schema;

namespace QLSinhVien.Models
{
    [Table ("Student")]
    public class Student
    {

        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime DateOfBirth { get; set; }

        public int NumberPhone { get; set; }
        public int ClassId { get; set; }
        [ForeignKey ("ClassId")]
        public Class Class { get; set; }
    }
}
