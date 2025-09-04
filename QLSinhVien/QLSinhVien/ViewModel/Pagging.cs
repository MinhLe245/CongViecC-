namespace QLSinhVien.ViewModel
{
    public class Pagging
    {
        public int PageSize { get; set; } = 20;
        public int PageIndex { get; set; } = 1;
        
        public int PageCount {
            get
            {
                return TotalItem / PageSize + (TotalItem % PageIndex > 0 ? 1: 0);
            }
        
        }
        public int TotalItem { get; set; }  
    }
}
