using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookStore.Migrations
{
    public partial class Themdulieumau : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Thêm dữ liệu mẫu cho bảng Categories (Chủ đề)
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName" },
                values: new object[,]
                {
                    { 1, "Cuộc sống" },
                    { 2, "Lập trình" },
                    { 3, "Sức khỏe" }
                });

            // 2. Thêm dữ liệu mẫu cho bảng Books (Sách)
            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Title", "Author", "Price", "Description", "Image", "CategoryId" },
                values: new object[,]
                {
                    // 2 cuốn thuộc chủ đề Cuộc sống (CategoryId = 1)
                    { 1, "Đắc Nhân Tâm", "Dale Carnegie", 85000m, "Cuốn sách đưa ra các lời khuyên về cách thức cư xử, ứng xử và giao tiếp với mọi người trong cuộc sống hàng ngày.", "dacnhantam.jpg", 1 },
                    { 2, "Hạt Giống Tâm Hồn", "Nhiều tác giả", 50000m, "Bộ sách bao gồm những câu chuyện nghệ thuật sống, giá trị đạo đức đầy ý nghĩa về tình yêu thương.", "hatgiongtamhon.jpg", 1 },
                    
                    // 2 cuốn thuộc chủ đề Lập trình (CategoryId = 2)
                    { 3, "Lập Trình C# Cho Người Mới", "Nguyễn Văn A", 120000m, "Sách hướng dẫn học lập trình C# căn bản, làm quen với cấu trúc dữ liệu và lập trình hướng đối tượng.", "csharp.jpg", 2 },
                    { 4, "Clean Code (Mã Sạch)", "Robert C. Martin", 280000m, "Cuốn sách kinh điển giúp các lập trình viên nâng cao tư duy viết mã nguồn sạch sẽ, dễ bảo trì.", "cleancode.jpg", 2 }
                    
                    // Chủ đề Sức khỏe (CategoryId = 3) để trống không thêm sách nào để hiển thị số lượng (0)
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Lệnh hoàn tác xóa dữ liệu khi cần gỡ Migration
            migrationBuilder.DeleteData(table: "Books", keyColumn: "Id", keyValues: new object[] { 1, 2, 3, 4 });
            migrationBuilder.DeleteData(table: "Categories", keyColumn: "CategoryId", keyValues: new object[] { 1, 2, 3 });
        }
    }
}