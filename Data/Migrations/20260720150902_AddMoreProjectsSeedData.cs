using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CineX_API.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddMoreProjectsSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 101,
                column: "PosterUrl",
                value: "https://images.unsplash.com/photo-1485846234645-a62644f84728?w=800");

            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 102,
                column: "PosterUrl",
                value: "https://images.unsplash.com/photo-1536440136628-849c177e76a1?w=800");

            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 103,
                column: "PosterUrl",
                value: "https://images.unsplash.com/photo-1509316975850-ff9c5deb0cd9?w=800");

            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 104,
                column: "PosterUrl",
                value: "https://images.unsplash.com/photo-1518709268805-4e9042af9f23?w=800");

            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 105,
                column: "PosterUrl",
                value: "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=800");

            migrationBuilder.InsertData(
                table: "Projects",
                columns: new[] { "Id", "CreatedAt", "CrewCount", "Description", "Director", "EndDate", "Genre", "PosterUrl", "Progress", "StartDate", "Status", "Title" },
                values: new object[,]
                {
                    { 106, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Local), 65, "Dự án điện ảnh hoàn thiện tái hiện hành trình vinh quang của thế hệ nghệ sĩ thập niên 90.", "Phạm Hoàng Anh", new DateTime(2025, 6, 30, 0, 0, 0, 0, DateTimeKind.Local), "Âm nhạc / Lịch sử", "https://images.unsplash.com/photo-1514525253161-7a46d19cd819?w=800", 1.0, new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Local), "COMPLETED", "Hào Quang Rực Rỡ" },
                    { 107, new DateTime(2026, 4, 20, 0, 0, 0, 0, DateTimeKind.Local), 38, "Ký ức về tình yêu đầu đời giữa thành phố sương mù Đà Lạt.", "Vũ Hà", new DateTime(2026, 9, 30, 0, 0, 0, 0, DateTimeKind.Local), "Lãng mạn / Tâm lý", "https://images.unsplash.com/photo-1470071459604-3b5ec3a7fe05?w=800", 0.45000000000000001, new DateTime(2026, 5, 10, 0, 0, 0, 0, DateTimeKind.Local), "SHOOTING", "Vệt Sáng Đêm Thu" },
                    { 108, new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Local), 50, "Hành trình xuyên không trở lại thập niên 90 để sửa chữa sai lầm tuổi trẻ.", "Nguyễn Vũ", new DateTime(2026, 8, 30, 0, 0, 0, 0, DateTimeKind.Local), "Viễn tưởng / Tình cảm", "https://images.unsplash.com/photo-1518709268805-4e9042af9f23?w=800", 0.84999999999999998, new DateTime(2026, 2, 1, 0, 0, 0, 0, DateTimeKind.Local), "POST_PRODUCTION", "Ký Ức Thời Gian" }
                });

            migrationBuilder.InsertData(
                table: "Acts",
                columns: new[] { "Id", "IsDeleted", "ProjectId", "SequenceOrder", "Status", "Summary", "Title" },
                values: new object[,]
                {
                    { 115, false, 106, 1, "DONE", "Sáng tác bản hit đầu tay tại phòng thu", "Hồi I - Bước Chân Đầu Tiên" },
                    { 116, false, 106, 2, "DONE", "Đỉnh cao sự nghiệp và xung đột nghệ thuật", "Hồi II - Áp Lực Hào Quang" },
                    { 117, false, 106, 3, "DONE", "Concert bùng nổ tại Nhà Hát Lớn", "Hồi III - Đêm Nhạc Để Đời" },
                    { 118, false, 107, 1, "IN_PROGRESS", "Nét cọ đầu tiên giữa đồi mây Đà Lạt", "Hồi I - Bức Tranh Dở Dang" },
                    { 119, false, 108, 1, "DONE", "Thử nghiệm thiết bị xuyên không", "Hồi I - Cỗ Máy Thời Gian" },
                    { 120, false, 108, 2, "DONE", "Hành trình năm 1995", "Hồi II - Trở Về Quá Khứ" }
                });

            migrationBuilder.InsertData(
                table: "Characters",
                columns: new[] { "Id", "ActorName", "CastingStatus", "Description", "ImageUrl", "Name", "ProjectId", "Role" },
                values: new object[,]
                {
                    { 113, null, "APPROVED", "Ngôi sao âm nhạc thập niên 90 với giọng hát thiên bẩm", null, "Bảo Ngọc", 106, "MAIN" },
                    { 114, null, "APPROVED", "Nhạc sĩ thiên tài đứng đằng sau hàng loạt bản nhạc trữ tình", null, "Đăng Khoa", 106, "MAIN" },
                    { 115, null, "APPROVED", "Nhà sản xuất âm nhạc quyền lực", null, "Quang Huy", 106, "SUPPORT" },
                    { 116, null, "APPROVED", "Họa sĩ tài hoa tìm kiếm cảm hứng sáng tác", null, "Hoàng", 107, "MAIN" },
                    { 117, null, "APPROVED", "Nhà vật lý phát minh cỗ máy thời gian", null, "Giáo sư Trí", 108, "MAIN" },
                    { 118, null, "APPROVED", "Cô gái dịu dàng năm 1995", null, "Linh 90s", 108, "MAIN" }
                });

            migrationBuilder.InsertData(
                table: "Locations",
                columns: new[] { "Id", "Address", "Name", "Notes", "ProjectId", "Setting", "Time" },
                values: new object[,]
                {
                    { 108, null, "Sân Sân Sân Khấu Nhà Hát", "Sân khấu tráng lệ ánh đèn chùm", 106, "INT", "NIGHT" },
                    { 109, null, "Phòng Thu Băng Cối", "Cách âm cổ điển thập niên 90", 106, "INT", "DAY" },
                    { 110, null, "Xưởng Vẽ Đồi Cầu Đất", "Nhà gỗ nhìn ra thung lũng mây", 107, "INT", "DAY" },
                    { 111, null, "Phòng Thí Nghiệm Gia Tốc", "Cỗ máy thời gian trung tâm", 108, "INT", "NIGHT" }
                });

            migrationBuilder.InsertData(
                table: "Scenes",
                columns: new[] { "Id", "ActId", "IsDeleted", "LocationId", "SceneNumber", "Setting", "Status", "Summary", "Time", "Title" },
                values: new object[,]
                {
                    { 122, 115, false, 109, "1", "INT", "DONE", "Bảo Ngọc thu âm bản hit dưới sự hướng dẫn của Đăng Khoa", "DAY", "Bản demo đầu tiên" },
                    { 123, 116, false, 109, "2", "INT", "DONE", "Bất đồng phong cách sáng tác giữa Đăng Khoa và Quang Huy", "DAY", "Xung đột nghệ thuật" },
                    { 124, 117, false, 108, "3", "INT", "DONE", "Đêm trình diễn thăng hoa tại Nhà Hát Lớn", "NIGHT", "Concert bùng nổ" },
                    { 125, 118, false, 110, "1", "INT", "IN_PROGRESS", "Hoàng vẽ bức họa mùa thu ngập tràn ánh nắng", "DAY", "Nét vẽ đầu tiên" },
                    { 126, 119, false, 111, "1", "INT", "DONE", "Trí kích hoạt năng lượng từ trường", "NIGHT", "Kích hoạt cổng thời gian" },
                    { 127, 120, false, 111, "2", "INT", "DONE", "Chuyến đi thành công trở về quá khứ", "DAY", "Gặp lại Linh năm 1995" }
                });

            migrationBuilder.InsertData(
                table: "SceneCharacters",
                columns: new[] { "CharacterId", "SceneId" },
                values: new object[,]
                {
                    { 113, 122 },
                    { 114, 122 },
                    { 113, 123 },
                    { 115, 123 },
                    { 113, 124 },
                    { 114, 124 },
                    { 115, 124 },
                    { 116, 125 },
                    { 117, 126 },
                    { 117, 127 },
                    { 118, 127 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 113, 122 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 114, 122 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 113, 123 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 115, 123 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 113, 124 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 114, 124 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 115, 124 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 116, 125 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 117, 126 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 117, 127 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 118, 127 });

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 124);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 125);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 126);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 127);

            migrationBuilder.DeleteData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 119);

            migrationBuilder.DeleteData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 120);

            migrationBuilder.DeleteData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 108);

            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 101,
                column: "PosterUrl",
                value: "https://via.placeholder.com/300x450/FF4D00/FFFFFF?text=Project+1");

            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 102,
                column: "PosterUrl",
                value: "https://via.placeholder.com/300x450/4C6EF5/FFFFFF?text=Project+2");

            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 103,
                column: "PosterUrl",
                value: "https://via.placeholder.com/300x450/51CF66/FFFFFF?text=Project+3");

            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 104,
                column: "PosterUrl",
                value: "https://via.placeholder.com/300x450/FFC9C9/000000?text=Project+4");

            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 105,
                column: "PosterUrl",
                value: "https://via.placeholder.com/300x450/12B886/FFFFFF?text=Project+5");
        }
    }
}
