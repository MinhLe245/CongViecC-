namespace QLCongViec.ViewModel
{
    public class Pagging
    {

        public int PageSize { get; set; } = 5;
        public int PageIndex { get; set; } = 1;
        public int TotalItem {  get; set;}
        public int PageCount {
            get {
                return TotalItem / PageSize + (TotalItem % PageSize > 0 ? 1 : 0);
            }
        }
    }
}
