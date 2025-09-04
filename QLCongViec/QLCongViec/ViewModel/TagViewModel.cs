using QLCongViec.DTO;

namespace QLCongViec.ViewModel
{
    public class TagViewModel :Pagging
    {
        public TagDTO  Request { get; set; }
        public TagDTO Response { get; set; }
        public List<TagDTO> Tags { get; set; }

    }
}
