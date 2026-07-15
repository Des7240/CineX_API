using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CineX_API.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddProjectIdToLocationAndSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 1, 2 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 3, 2 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 1, 3 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 1, 4 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 2, 4 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 1, 5 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 2, 5 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 1, 6 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 3, 6 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 1, 7 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 1, 8 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 3, 8 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 1, 9 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 2, 9 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 1, 10 });

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "ProjectId",
                table: "Locations",
                type: "integer",
                nullable: true);

            migrationBuilder.InsertData(
                table: "Projects",
                columns: new[] { "Id", "CreatedAt", "CrewCount", "Description", "Director", "EndDate", "Genre", "PosterUrl", "Progress", "StartDate", "Status", "Title" },
                values: new object[,]
                {
                    { 101, new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Local), 45, "Câu chuyện về một thám tử tìm kiếm sự thật giữa những bóng tối của thành phố.", "Nguyễn A", new DateTime(2024, 6, 30, 0, 0, 0, 0, DateTimeKind.Local), "Tâm lý - Tội phạm", "https://via.placeholder.com/300x450/FF4D00/FFFFFF?text=Project+1", 0.65000000000000002, new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Local), "SHOOTING", "Ánh Sáng Thành Phố" },
                    { 102, new DateTime(2024, 3, 1, 0, 0, 0, 0, DateTimeKind.Local), 38, "Một bộ phim về tình bạn, tình yêu và những lựa chọn cuộc đời.", "Trần B", new DateTime(2024, 8, 15, 0, 0, 0, 0, DateTimeKind.Local), "Drama", "https://via.placeholder.com/300x450/4C6EF5/FFFFFF?text=Project+2", 0.40000000000000002, new DateTime(2024, 3, 1, 0, 0, 0, 0, DateTimeKind.Local), "SHOOTING", "Mưa Hè" },
                    { 103, new DateTime(2024, 2, 1, 0, 0, 0, 0, DateTimeKind.Local), 32, "Một bộ phim kinh dị về những bí mật ẩn giấu trong ngôi nhà cũ.", "Lê C", new DateTime(2024, 7, 20, 0, 0, 0, 0, DateTimeKind.Local), "Kinh dị", "https://via.placeholder.com/300x450/51CF66/FFFFFF?text=Project+3", 0.84999999999999998, new DateTime(2024, 2, 1, 0, 0, 0, 0, DateTimeKind.Local), "POST_PRODUCTION", "Quái Vật Đêm" },
                    { 104, new DateTime(2026, 5, 10, 0, 0, 0, 0, DateTimeKind.Local), 50, "Hành trình tiêu diệt thế lực hắc ám ẩn dật dưới lòng thành phố hiện đại.", "Phạm D", new DateTime(2026, 12, 12, 0, 0, 0, 0, DateTimeKind.Local), "Hành động", "https://via.placeholder.com/300x450/FFC9C9/000000?text=Project+4", 0.0, new DateTime(2026, 5, 10, 0, 0, 0, 0, DateTimeKind.Local), "PLANNING", "Biệt Đội Săn Bóng Đêm" },
                    { 105, new DateTime(2025, 6, 20, 0, 0, 0, 0, DateTimeKind.Local), 20, "Một chuyến xe định mệnh mang theo những hành khách mang các câu chuyện bí mật.", "Hoàng E", new DateTime(2025, 11, 25, 0, 0, 0, 0, DateTimeKind.Local), "Kịch tính", "https://via.placeholder.com/300x450/12B886/FFFFFF?text=Project+5", 1.0, new DateTime(2025, 6, 20, 0, 0, 0, 0, DateTimeKind.Local), "COMPLETED", "Chuyến Xe Cuối Cùng" }
                });

            migrationBuilder.InsertData(
                table: "Acts",
                columns: new[] { "Id", "ProjectId", "SequenceOrder", "Status", "Summary", "Title" },
                values: new object[,]
                {
                    { 101, 101, 1, "DONE", "Thám tử Lâm nhận vụ án đầu tiên", "Hồi I - Khởi đầu" },
                    { 102, 101, 2, "IN_PROGRESS", "Lâm và Linh bắt đầu điều tra", "Hồi II - Điều tra" },
                    { 103, 101, 3, "WAITING", "Manh mối dẫn đến nguy hiểm", "Hồi III - Nguy hiểm" },
                    { 104, 101, 4, "WAITING", "Sự thật được phơi bày", "Hồi IV - Kết cục" },
                    { 105, 102, 1, "DONE", "Những người bạn gặp lại nhau", "Hồi I - Gặp gỡ" },
                    { 106, 102, 2, "IN_PROGRESS", "Các mối quan hệ bắt đầu rạn nứt", "Hồi II - Mâu thuẫn" },
                    { 107, 102, 3, "WAITING", "Tìm lại tình bạn", "Hồi III - Hòa giải" },
                    { 108, 103, 1, "DONE", "Gia đình chuyển vào ngôi nhà cũ", "Hồi I - Chuyển đến" },
                    { 109, 103, 2, "DONE", "Những sự kiện kỳ lạ xảy ra", "Hồi II - Bí ẩn" },
                    { 110, 103, 3, "IN_PROGRESS", "Đối mặt với bí mật ngôi nhà", "Hồi III - Đối mặt" },
                    { 111, 104, 1, "WAITING", "Các thành viên đặc nhiệm hội tụ", "Hồi I - Tập hợp" },
                    { 112, 104, 2, "WAITING", "Đột nhập vào căn cứ ngầm", "Hồi II - Xâm nhập" },
                    { 113, 105, 1, "DONE", "Hành khách lên xe trong đêm bão", "Hồi I - Lên xe" },
                    { 114, 105, 2, "DONE", "Những bí mật dần bị lột trần", "Hồi II - Sự thật" }
                });

            migrationBuilder.InsertData(
                table: "Characters",
                columns: new[] { "Id", "ActorName", "CastingStatus", "Description", "ImageUrl", "Name", "ProjectId", "Role" },
                values: new object[,]
                {
                    { 101, null, "APPROVED", "Thám tử Nam, cứng rắn và tận tâm với công việc", null, "Lâm", 101, "MAIN" },
                    { 102, null, "APPROVED", "Nữ luật sư tài ba, quyết đoán", null, "Linh", 101, "MAIN" },
                    { 103, null, "PENDING", "Đồng sự của Lâm", null, "Minh", 101, "SUPPORT" },
                    { 104, null, "APPROVED", "Nhân chứng cốt lõi của vụ án mạng", null, "Hải", 101, "SUPPORT" },
                    { 105, null, "PENDING", "Người đi đường hoảng loạn khi thấy thi thể", null, "Phương", 101, "CROWD" },
                    { 106, null, "APPROVED", "Chàng sinh viên nghèo đầy nghị lực", null, "Hùng", 102, "MAIN" },
                    { 107, null, "APPROVED", "Cô tiểu thư đài các say mê nghệ thuật", null, "Vy", 102, "MAIN" },
                    { 108, null, "APPROVED", "Người gác cổng bí ẩn có hành tung kỳ lạ", null, "Ông Năm", 103, "SUPPORT" },
                    { 109, null, "PENDING", "Đặc nhiệm quả cảm, kỹ năng võ thuật đỉnh cao", null, "Sơn", 104, "MAIN" },
                    { 110, null, "PENDING", "Nữ hacker chuyên nghiệp cung cấp thông tin", null, "Dung", 104, "SUPPORT" },
                    { 111, null, "APPROVED", "Tài xế trung niên ít nói đầy suy tư", null, "Bác Tài", 105, "MAIN" },
                    { 112, null, "APPROVED", "Vị khách bí ẩn lên xe giữa đêm mưa", null, "Khách Lạ", 105, "SUPPORT" }
                });

            migrationBuilder.InsertData(
                table: "Locations",
                columns: new[] { "Id", "Address", "Name", "Notes", "ProjectId", "Setting", "Time" },
                values: new object[,]
                {
                    { 101, null, "Nhà Hát Lớn", "Cần đèn chiếu sáng chuyên nghiệp, có âm thanh surround", 101, "INT", "NIGHT" },
                    { 102, null, "Phố Cũ Hàng Nón", "Quay vào buổi sáng, tránh đám đông", 101, "EXT", "DAY" },
                    { 103, null, "Nhà Máy Khai Thác", "Cấu trúc bê tông bị phá hủy, yêu cầu an toàn cao", 101, "INT", "NIGHT" },
                    { 104, null, "Quán Cà Phê Vỉa Hè", "Bàn ghế gỗ cũ, không quá sáng", 102, "EXT", "DAY" },
                    { 105, null, "Trường Đại Học", "Hội trường rộng, kiến trúc cổ", 103, "INT", "DAY" },
                    { 106, null, "Biệt Thự Bỏ Hoang", "Không khí rùng rợn, chuẩn bị thiết bị chống nước", 104, "EXT", "NIGHT" },
                    { 107, null, "Trạm Dừng Chân", "Không gian ấm cúng tương phản với giông bão bên ngoài", 105, "INT", "NIGHT" }
                });

            migrationBuilder.InsertData(
                table: "Scenes",
                columns: new[] { "Id", "ActId", "LocationId", "SceneNumber", "Setting", "Status", "Summary", "Time", "Title" },
                values: new object[,]
                {
                    { 101, 101, 101, "1", "INT", "DONE", "Thám tử Lâm nhận được tin nhắn bí ẩn", "NIGHT", "Lâm nhận lệnh" },
                    { 102, 101, 102, "2", "EXT", "DONE", "Lâm dạo quanh hiện trường đầu tiên", "DAY", "Phố cũ ban mai" },
                    { 103, 101, 103, "3", "INT", "DONE", "Lâm gặp nhân chứng trong nhà máy cũ", "NIGHT", "Cuộc chạm mặt đầu tiên" },
                    { 104, 102, 102, "4", "EXT", "DONE", "Lâm và Linh khảo sát phố cũ", "DAY", "Điều tra ngoại cảnh" },
                    { 105, 102, 101, "5", "INT", "IN_PROGRESS", "Hai người trao đổi bằng chứng tại nhà hát", "NIGHT", "Cuộc họp bí mật" },
                    { 106, 102, 103, "6", "INT", "IN_PROGRESS", "Phát hiện âm mưu trong nhà máy", "NIGHT", "Đối mặt kẻ gian" },
                    { 107, 103, 101, "7", "INT", "TODO", "Lâm bị dụ vào bẫy", "NIGHT", "Bẫy tại nhà hát" },
                    { 108, 103, 102, "8", "EXT", "TODO", "Cuộc truy đuổi ngoài phố", "DAY", "Đuổi bắt trên phố" },
                    { 109, 104, 101, "9", "INT", "TODO", "Tất cả được phơi bày dưới ánh đèn nhà hát", "NIGHT", "Phơi bày sự thật" },
                    { 110, 104, 103, "10", "INT", "TODO", "Cảnh kết thúc trong nhà máy", "NIGHT", "Kết thúc" },
                    { 111, 105, 104, "1", "EXT", "DONE", "Nhóm bạn gặp lại tại quán quen", "DAY", "Buổi sáng quán cà phê" },
                    { 112, 105, 104, "2", "EXT", "DONE", "Hồi ký về kỳ nghỉ hè xưa", "DAY", "Ký ức mùa hè" },
                    { 113, 106, 104, "3", "EXT", "IN_PROGRESS", "Cuộc cãi vã tại quán cà phê", "DAY", "Mâu thuẫn bùng phát" },
                    { 114, 107, 104, "4", "EXT", "TODO", "Tình bạn được hàn gắn", "DAY", "Hòa giải" },
                    { 115, 108, 105, "1", "INT", "DONE", "Gia đình đặt chân vào ngôi nhà", "NIGHT", "Đêm đầu tiên" },
                    { 116, 108, 105, "2", "INT", "DONE", "Tiếng kỳ lạ từ tầng hầm", "NIGHT", "Tiếng động lạ" },
                    { 117, 109, 105, "3", "INT", "DONE", "Phát hiện căn phòng bí mật", "NIGHT", "Khám phá tầng hầm" },
                    { 118, 109, 105, "4", "INT", "DONE", "Hiểu được lịch sử ngôi nhà", "NIGHT", "Bí mật được hé lộ" },
                    { 119, 110, 105, "5", "INT", "IN_PROGRESS", "Đối mặt trực tiếp với bí ẩn", "NIGHT", "Đêm kinh hoàng" },
                    { 120, 111, 106, "1", "EXT", "TODO", "Sơn và Dung lên kế hoạch tác chiến tại ngoại ô", "NIGHT", "Tập hợp lực lượng" },
                    { 121, 113, 107, "1", "INT", "DONE", "Bác Tài đón Khách Lạ lên xe giữa mưa to", "NIGHT", "Đón khách" }
                });

            migrationBuilder.InsertData(
                table: "SceneCharacters",
                columns: new[] { "CharacterId", "SceneId" },
                values: new object[,]
                {
                    { 101, 101 },
                    { 101, 102 },
                    { 103, 102 },
                    { 101, 103 },
                    { 104, 103 },
                    { 101, 104 },
                    { 102, 104 },
                    { 101, 105 },
                    { 102, 105 },
                    { 101, 106 },
                    { 103, 106 },
                    { 104, 106 },
                    { 101, 107 },
                    { 101, 108 },
                    { 103, 108 },
                    { 101, 109 },
                    { 102, 109 },
                    { 101, 110 },
                    { 105, 110 },
                    { 106, 111 },
                    { 107, 111 },
                    { 106, 112 },
                    { 106, 113 },
                    { 107, 113 },
                    { 106, 114 },
                    { 108, 115 },
                    { 108, 116 },
                    { 108, 117 },
                    { 108, 118 },
                    { 109, 120 },
                    { 110, 120 },
                    { 111, 121 },
                    { 112, 121 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Locations_ProjectId",
                table: "Locations",
                column: "ProjectId");

            migrationBuilder.AddForeignKey(
                name: "FK_Locations_Projects_ProjectId",
                table: "Locations",
                column: "ProjectId",
                principalTable: "Projects",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Locations_Projects_ProjectId",
                table: "Locations");

            migrationBuilder.DropIndex(
                name: "IX_Locations_ProjectId",
                table: "Locations");

            migrationBuilder.DeleteData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 101, 101 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 101, 102 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 103, 102 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 101, 103 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 104, 103 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 101, 104 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 102, 104 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 101, 105 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 102, 105 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 101, 106 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 103, 106 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 104, 106 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 101, 107 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 101, 108 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 103, 108 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 101, 109 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 102, 109 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 101, 110 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 105, 110 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 106, 111 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 107, 111 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 106, 112 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 106, 113 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 107, 113 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 106, 114 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 108, 115 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 108, 116 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 108, 117 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 108, 118 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 109, 120 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 110, 120 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 111, 121 });

            migrationBuilder.DeleteData(
                table: "SceneCharacters",
                keyColumns: new[] { "CharacterId", "SceneId" },
                keyValues: new object[] { 112, 121 });

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 119);

            migrationBuilder.DeleteData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 120);

            migrationBuilder.DeleteData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DropColumn(
                name: "ProjectId",
                table: "Locations");

            migrationBuilder.InsertData(
                table: "Locations",
                columns: new[] { "Id", "Address", "Name", "Notes", "Setting", "Time" },
                values: new object[,]
                {
                    { 1, null, "Nhà Hát Lớn", "Cần đèn chiếu sáng chuyên nghiệp, có âm thanh surround", "INT", "NIGHT" },
                    { 2, null, "Phố Cũ Hàng Nón", "Quay vào buổi sáng, tránh đám đông", "EXT", "DAY" },
                    { 3, null, "Nhà Máy Khai Thác", "Cấu trúc bê tông bị phá hủy, yêu cầu an toàn cao", "INT", "NIGHT" },
                    { 4, null, "Quán Cà Phê Vỉa Hè", "Bàn ghế gỗ cũ, không quá sáng", "EXT", "DAY" }
                });

            migrationBuilder.InsertData(
                table: "Projects",
                columns: new[] { "Id", "CreatedAt", "CrewCount", "Description", "Director", "EndDate", "Genre", "PosterUrl", "Progress", "StartDate", "Status", "Title" },
                values: new object[,]
                {
                    { 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Local), 45, "Câu chuyện về một thám tử tìm kiếm sự thật giữa những bóng tối của thành phố.", "Nguyễn A", new DateTime(2024, 6, 30, 0, 0, 0, 0, DateTimeKind.Local), "Tâm lý - Tội phạm", "https://via.placeholder.com/300x450/FF4D00/FFFFFF?text=Project+1", 0.65000000000000002, new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Local), "SHOOTING", "Ánh Sáng Thành Phố" },
                    { 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Local), 38, "Một bộ phim về tình bạn, tình yêu và những lựa chọn cuộc đời.", "Trần B", new DateTime(2024, 8, 15, 0, 0, 0, 0, DateTimeKind.Local), "Drama", "https://via.placeholder.com/300x450/4C6EF5/FFFFFF?text=Project+2", 0.40000000000000002, new DateTime(2024, 3, 1, 0, 0, 0, 0, DateTimeKind.Local), "SHOOTING", "Mưa Hè" },
                    { 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Local), 32, "Một bộ phim kinh dị về những bí mật ẩn giấu trong ngôi nhà cũ.", "Lê C", new DateTime(2024, 7, 20, 0, 0, 0, 0, DateTimeKind.Local), "Kinh dị", "https://via.placeholder.com/300x450/51CF66/FFFFFF?text=Project+3", 0.84999999999999998, new DateTime(2024, 2, 1, 0, 0, 0, 0, DateTimeKind.Local), "POST_PRODUCTION", "Quái Vật Đêm" }
                });

            migrationBuilder.InsertData(
                table: "Acts",
                columns: new[] { "Id", "ProjectId", "SequenceOrder", "Status", "Summary", "Title" },
                values: new object[,]
                {
                    { 1, 1, 1, "DONE", "Thám tử Lâm nhận vụ án đầu tiên", "Hồi I - Khởi đầu" },
                    { 2, 1, 2, "IN_PROGRESS", "Lâm và Linh bắt đầu điều tra", "Hồi II - Điều tra" },
                    { 3, 1, 3, "WAITING", "Manh mối dẫn đến nguy hiểm", "Hồi III - Nguy hiểm" },
                    { 4, 1, 4, "WAITING", "Sự thật được phơi bày", "Hồi IV - Kết cục" },
                    { 5, 2, 1, "DONE", "Những người bạn gặp lại nhau", "Hồi I - Gặp gỡ" },
                    { 6, 2, 2, "IN_PROGRESS", "Các mối quan hệ bắt đầu rạn nứt", "Hồi II - Mâu thuẫn" },
                    { 7, 2, 3, "WAITING", "Tìm lại tình bạn", "Hồi III - Hòa giải" },
                    { 8, 3, 1, "DONE", "Gia đình chuyển vào ngôi nhà cũ", "Hồi I - Chuyển đến" },
                    { 9, 3, 2, "DONE", "Những sự kiện kỳ lạ xảy ra", "Hồi II - Bí ẩn" },
                    { 10, 3, 3, "IN_PROGRESS", "Đối mặt với bí mật ngôi nhà", "Hồi III - Đối mặt" }
                });

            migrationBuilder.InsertData(
                table: "Characters",
                columns: new[] { "Id", "ActorName", "CastingStatus", "Description", "ImageUrl", "Name", "ProjectId", "Role" },
                values: new object[,]
                {
                    { 1, null, "APPROVED", "Thám tử Nam, cứng rắn và tận tâm với công việc", null, "Lâm", 1, "MAIN" },
                    { 2, null, "APPROVED", "Nữ luật sư tài ba, quyết đoán", null, "Linh", 1, "MAIN" },
                    { 3, null, "PENDING", "Đồng sự của Lâm", null, "Minh", 1, "SUPPORT" }
                });

            migrationBuilder.InsertData(
                table: "Scenes",
                columns: new[] { "Id", "ActId", "LocationId", "SceneNumber", "Setting", "Status", "Summary", "Time", "Title" },
                values: new object[,]
                {
                    { 1, 1, 1, "1", "INT", "DONE", "Thám tử Lâm nhận được tin nhắn bí ẩn", "NIGHT", "Lâm nhận lệnh" },
                    { 2, 1, 2, "2", "EXT", "DONE", "Lâm dạo quanh hiện trường đầu tiên", "DAY", "Phố cũ ban mai" },
                    { 3, 1, 3, "3", "INT", "DONE", "Lâm gặp nhân chứng trong nhà máy cũ", "NIGHT", "Cuộc chạm mặt đầu tiên" },
                    { 4, 2, 2, "4", "EXT", "DONE", "Lâm và Linh khảo sát phố cũ", "DAY", "Điều tra ngoại cảnh" },
                    { 5, 2, 1, "5", "INT", "IN_PROGRESS", "Hai người trao đổi bằng chứng tại nhà hát", "NIGHT", "Cuộc họp bí mật" },
                    { 6, 2, 3, "6", "INT", "IN_PROGRESS", "Phát hiện âm mưu trong nhà máy", "NIGHT", "Đối mặt kẻ gian" },
                    { 7, 3, 1, "7", "INT", "TODO", "Lâm bị dụ vào bẫy", "NIGHT", "Bẫy tại nhà hát" },
                    { 8, 3, 2, "8", "EXT", "TODO", "Cuộc truy đuổi ngoài phố", "DAY", "Đuổi bắt trên phố" },
                    { 9, 4, 1, "9", "INT", "TODO", "Tất cả được phơi bày dưới ánh đèn nhà hát", "NIGHT", "Phơi bày sự thật" },
                    { 10, 4, 3, "10", "INT", "TODO", "Cảnh kết thúc trong nhà máy", "NIGHT", "Kết thúc" },
                    { 11, 5, 4, "1", "EXT", "DONE", "Nhóm bạn gặp lại tại quán quen", "DAY", "Buổi sáng quán cà phê" },
                    { 12, 5, 4, "2", "EXT", "DONE", "Hồi ký về kỳ nghỉ hè xưa", "DAY", "Ký ức mùa hè" },
                    { 13, 6, 4, "3", "EXT", "IN_PROGRESS", "Cuộc cãi vã tại quán cà phê", "DAY", "Mâu thuẫn bùng phát" },
                    { 14, 7, 4, "4", "EXT", "TODO", "Tình bạn được hàn gắn", "DAY", "Hòa giải" },
                    { 15, 8, 1, "1", "INT", "DONE", "Gia đình đặt chân vào ngôi nhà", "NIGHT", "Đêm đầu tiên" },
                    { 16, 8, 3, "2", "INT", "DONE", "Tiếng kỳ lạ từ tầng hầm", "NIGHT", "Tiếng động lạ" },
                    { 17, 9, 1, "3", "INT", "DONE", "Phát hiện căn phòng bí mật", "NIGHT", "Khám phá tầng hầm" },
                    { 18, 9, 3, "4", "INT", "DONE", "Hiểu được lịch sử ngôi nhà", "NIGHT", "Bí mật được hé lộ" },
                    { 19, 10, 1, "5", "INT", "IN_PROGRESS", "Đối mặt trực tiếp với bí ẩn", "NIGHT", "Đêm kinh hoàng" }
                });

            migrationBuilder.InsertData(
                table: "SceneCharacters",
                columns: new[] { "CharacterId", "SceneId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 1, 2 },
                    { 3, 2 },
                    { 1, 3 },
                    { 1, 4 },
                    { 2, 4 },
                    { 1, 5 },
                    { 2, 5 },
                    { 1, 6 },
                    { 3, 6 },
                    { 1, 7 },
                    { 1, 8 },
                    { 3, 8 },
                    { 1, 9 },
                    { 2, 9 },
                    { 1, 10 }
                });
        }
    }
}
