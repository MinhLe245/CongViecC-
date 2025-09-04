using QLSach.DTO;
using QLSach.Models;

namespace QLSach.ViewModel
{
    public class ProductViewModel
    {
        public List<ProductDTO> Products { get; set; }
        public int PageSize { get; set; } = 5;

        public int PageIndex { get; set; } = 0;
        public int PageCount
        {
            get
            {
                return TotalItem / PageSize + (TotalItem * PageSize > 0 ? 1 : 0);
            }
        }

        public int TotalItem { get; set; }
    }
}
