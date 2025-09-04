using QLCongViec.DTO;

namespace QLCongViec.ViewModel
{
    public class TaskItemViewModel :Pagging
    {

        internal string Keyword;

        public List<TagDTO> Tags { get; set; }
        public List<TaskItemDTO> TaskItems { get; set; }
        public TaskItemDTO Request { get; set; }
        public TaskItemDTO Response  { get; set; }

    }
}
