using QLSinhVien.DTO;

namespace QLSinhVien.ViewModel
{
    public class ClassViewModel : Pagging
    {

        public ClassDTO Request { get; set; }
        public ClassDTO Response { get; set; }
        public List<ClassDTO> Classes { get; set; }

    }
}
