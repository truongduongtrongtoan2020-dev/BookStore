using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookStore.Models
{
    public class Book
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên sách không được để trống")]
        [StringLength(150, ErrorMessage = "Tên sách không quá 150 ký tự")]
        [Display(Name = "Tên sách")]
        public string Title { get; set; } = ""; // Đã sửa: Thêm giá trị mặc định để tránh lỗi Nullable

        [Required(ErrorMessage = "Tên tác giả không được để trống")]
        [StringLength(150, ErrorMessage = "Tên tác giả không quá 150 ký tự")]
        [Display(Name = "Tác giả")]
        public string Author { get; set; } = ""; // Đã sửa

        [Required(ErrorMessage = "Giá tiền không được để trống")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá tiền phải lớn hơn hoặc bằng 0")]
        [Column(TypeName = "decimal(18,0)")]
        [Display(Name = "Giá bán")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Mô tả không được để trống")]
        [Display(Name = "Mô tả chi tiết")]
        public string Description { get; set; } = ""; // Đã sửa

        [StringLength(100)]
        [Display(Name = "Hình ảnh")]
        public string? Image { get; set; } // Giữ nguyên có dấu ? vì ảnh có thể để trống

        // Khóa ngoại liên kết tới Category
        [Required(ErrorMessage = "Vui lòng chọn chủ đề cho sách")]
        [Display(Name = "Chủ đề")]
        public int CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }
    }
}