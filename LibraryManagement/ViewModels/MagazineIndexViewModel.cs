using LibraryManagement.Models;

namespace LibraryManagement.ViewModels
{
    public class MagazineIndexViewModel
    {
        public List<MagazineModel> Magazines { get; set; } = new();

        public string? SearchTerm { get; set; }

        public int CurrentPage { get; set; }

        public int TotalPages { get; set; }

        public int PageSize { get; set; } = 5;
    }
}