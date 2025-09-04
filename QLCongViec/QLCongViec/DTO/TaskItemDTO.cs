using QLCongViec.ViewModel;

namespace QLCongViec.DTO
{
    public class TaskItemDTO 
    {

        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsCompleted { get; set; }

        public int TagId { get; set; }
        public string TagName { get; set; }



    }
}
