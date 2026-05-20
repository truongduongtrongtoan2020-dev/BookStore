using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace BookStore.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Tên chủ đề không được bỏ trống")]
        [StringLength(100, ErrorMessage = "Tên chủ đề không quá 100 ký tự")]
        [Display(Name = "Tên chủ đề")]
        public string CategoryName { get; set; } = "";

        // Mối quan hệ một-nhiều: Một danh mục có nhiều sách
        public List<Book>? Books { get; set; }
    }
}