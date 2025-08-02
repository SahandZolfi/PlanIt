namespace PlanIt.Application.Models
{
    public class QueryParameters
    {
        private int _pageSize = 15;
        public int PageNumber { get; set; } = 1;
        public int PageSize
        {
            get
            {
                return _pageSize;
            }
            set
            {
                _pageSize = value;
            }
        }
    }
}
