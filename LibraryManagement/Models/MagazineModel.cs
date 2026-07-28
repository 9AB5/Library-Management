using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models
{
    public class MagazineModel
    {
        public int MagazineId { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(150)]
        public string? Title { get; set; }

        [Required(ErrorMessage = "Publisher is required")]
        [StringLength(100)]
        public string? Publisher { get; set; }

        [Required(ErrorMessage = "Category is required")]
        [StringLength(100)]
        public string? Category { get; set; }

        [Required(ErrorMessage = "Publish Date is required")]
        [DataType(DataType.Date)]
        public DateTime PublishDate { get; set; }

        [Required(ErrorMessage = "Quantity is required")]
        [Range(0, 1000)]
        public int Quantity { get; set; }
    }
}