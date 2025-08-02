namespace Library.Api.Dto
{
    public class PagedResponse<T>
    {
        private IEnumerable<CategoryDto> enumerable;
        private PaginationParams pagination;

        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
        public int TotalRecords { get; set; }
        public IEnumerable<T> Data { get; set; }

        public PagedResponse(IEnumerable<T> data, int pageNumber, int pageSize, int totalRecords)
        {
            PageNumber = pageNumber;
            PageSize = pageSize;
            TotalRecords = totalRecords;
            TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);
            Data = data;
        }

        public PagedResponse(IEnumerable<CategoryDto> enumerable, PaginationParams pagination)
        {
            this.enumerable = enumerable;
            this.pagination = pagination;
        }
    }
}
