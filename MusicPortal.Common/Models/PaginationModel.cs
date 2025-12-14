namespace MusicPortal.Common.Models
{
    public class PaginationModel
    {
        public int CurrentPage { get; set; }
        public int PageNumber { get; set; } 
        public int TotalPages { get; set; }
        public int PageSize { get; set; }
        public int TotalItems { get; set; }
        public int TotalCount { get; set; } 

        public bool HasPreviousPage => CurrentPage > 1;
        public bool HasNextPage => CurrentPage < TotalPages;
        
        public bool HasPrevious => HasPreviousPage;
        public bool HasNext => HasNextPage;
    }
}
