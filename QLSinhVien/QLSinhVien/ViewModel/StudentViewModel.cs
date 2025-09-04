using QLSinhVien.DTO;

namespace QLSinhVien.ViewModel
{
    public class StudentViewModel : Pagging
    {
        internal string keyword;
        public List<ClassDTO> Classes {  get; set; }
        public List<StudentDTO> Students { get; set; }
        public StudentDTO Request { get; set; }
        public StudentDTO Response { get; set; }


    }
}
