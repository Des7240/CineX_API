using CineX_API.Models;
using Microsoft.EntityFrameworkCore;

namespace CineX_API.Data;

public class CineXDbContext : DbContext
{
    public CineXDbContext(DbContextOptions<CineXDbContext> options) : base(options)
    {
    }

    public DbSet<Project> Projects { get; set; }
    public DbSet<Act> Acts { get; set; }
    public DbSet<Location> Locations { get; set; }
    public DbSet<Character> Characters { get; set; }
    public DbSet<Scene> Scenes { get; set; }
    public DbSet<SceneCharacter> SceneCharacters { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<ProductionPlan> ProductionPlans { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Cấu hình N-N giữa Scene và Character
        modelBuilder.Entity<SceneCharacter>()
            .HasKey(sc => new { sc.SceneId, sc.CharacterId });

        modelBuilder.Entity<SceneCharacter>()
            .HasOne(sc => sc.Scene)
            .WithMany(s => s.SceneCharacters)
            .HasForeignKey(sc => sc.SceneId);

        modelBuilder.Entity<SceneCharacter>()
            .HasOne(sc => sc.Character)
            .WithMany(c => c.SceneCharacters)
            .HasForeignKey(sc => sc.CharacterId);

        // Thiết lập OnDelete Cascade cho Act khi Project bị xoá
        modelBuilder.Entity<Act>()
            .HasOne(a => a.Project)
            .WithMany(p => p.Acts)
            .HasForeignKey(a => a.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        // Thiết lập OnDelete Cascade cho Character khi Project bị xoá
        modelBuilder.Entity<Character>()
            .HasOne(c => c.Project)
            .WithMany(p => p.Characters)
            .HasForeignKey(c => c.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        // Thiết lập OnDelete Cascade cho Location khi Project bị xoá
        modelBuilder.Entity<Location>()
            .HasOne(l => l.Project)
            .WithMany(p => p.Locations)
            .HasForeignKey(l => l.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        // Phase 1 production plan: one aggregate per project, isolated from screenplay entities.
        modelBuilder.Entity<ProductionPlan>()
            .HasKey(plan => plan.ProjectId);
        modelBuilder.Entity<ProductionPlan>()
            .HasOne(plan => plan.Project)
            .WithOne()
            .HasForeignKey<ProductionPlan>(plan => plan.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<ProductionPlan>()
            .Property(plan => plan.Version)
            .IsConcurrencyToken();
            
        // Thiết lập OnDelete Cascade cho Scene khi Act bị xoá
        modelBuilder.Entity<Scene>()
            .HasOne(s => s.Act)
            .WithMany(a => a.Scenes)
            .HasForeignKey(s => s.ActId)
            .OnDelete(DeleteBehavior.Cascade);
        // Database-level guards close the race-condition gap left by client checks.
        modelBuilder.Entity<Project>()
            .HasIndex(p => p.Title)
            .IsUnique();
        modelBuilder.Entity<Act>()
            .HasIndex(a => new { a.ProjectId, a.SequenceOrder })
            .IsUnique();
        modelBuilder.Entity<Scene>()
            .HasIndex(s => new { s.ActId, s.SceneNumber })
            .IsUnique()
            .HasFilter("\"IsDeleted\" = false");
        modelBuilder.Entity<Scene>().ToTable(table => table.HasCheckConstraint(
            "CK_Scenes_SceneNumber_Format", "\"SceneNumber\" ~ '^[0-9]{1,4}[A-Z]?$'"));
        modelBuilder.Entity<Character>()
            .HasIndex(c => new { c.ProjectId, c.Name })
            .IsUnique();
        modelBuilder.Entity<Location>()
            .HasIndex(l => new { l.ProjectId, l.Name, l.Setting, l.Time })
            .IsUnique();

        // Seed Data
        var baseDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Local);

        modelBuilder.Entity<Project>().HasData(
            new Project
            {
                Id = 101, Title = "Ánh Sáng Thành Phố", Genre = "Tâm lý - Tội phạm",
                Description = "Câu chuyện về một thám tử tìm kiếm sự thật giữa những bóng tối của thành phố.",
                Director = "Nguyễn A",
                StartDate = new DateTime(2024, 1, 15, 0, 0, 0, DateTimeKind.Local),
                EndDate = new DateTime(2024, 6, 30, 0, 0, 0, DateTimeKind.Local),
                PosterUrl = "https://images.unsplash.com/photo-1485846234645-a62644f84728?w=800",
                Progress = 0.65, Status = "SHOOTING", CrewCount = 45,
                CreatedAt = new DateTime(2024, 1, 15, 0, 0, 0, DateTimeKind.Local)
            },
            new Project
            {
                Id = 102, Title = "Mưa Hè", Genre = "Drama",
                Description = "Một bộ phim về tình bạn, tình yêu và những lựa chọn cuộc đời.",
                Director = "Trần B",
                StartDate = new DateTime(2024, 3, 1, 0, 0, 0, DateTimeKind.Local),
                EndDate = new DateTime(2024, 8, 15, 0, 0, 0, DateTimeKind.Local),
                PosterUrl = "https://images.unsplash.com/photo-1536440136628-849c177e76a1?w=800",
                Progress = 0.40, Status = "SHOOTING", CrewCount = 38,
                CreatedAt = new DateTime(2024, 3, 1, 0, 0, 0, DateTimeKind.Local)
            },
            new Project
            {
                Id = 103, Title = "Quái Vật Đêm", Genre = "Kinh dị",
                Description = "Một bộ phim kinh dị về những bí mật ẩn giấu trong ngôi nhà cũ.",
                Director = "Lê C",
                StartDate = new DateTime(2024, 2, 1, 0, 0, 0, DateTimeKind.Local),
                EndDate = new DateTime(2024, 7, 20, 0, 0, 0, DateTimeKind.Local),
                PosterUrl = "https://images.unsplash.com/photo-1509316975850-ff9c5deb0cd9?w=800",
                Progress = 0.85, Status = "POST_PRODUCTION", CrewCount = 32,
                CreatedAt = new DateTime(2024, 2, 1, 0, 0, 0, DateTimeKind.Local)
            },
            new Project
            {
                Id = 104, Title = "Biệt Đội Săn Bóng Đêm", Genre = "Hành động",
                Description = "Hành trình tiêu diệt thế lực hắc ám ẩn dật dưới lòng thành phố hiện đại.",
                Director = "Phạm D",
                StartDate = new DateTime(2026, 5, 10, 0, 0, 0, DateTimeKind.Local),
                EndDate = new DateTime(2026, 12, 12, 0, 0, 0, DateTimeKind.Local),
                PosterUrl = "https://images.unsplash.com/photo-1518709268805-4e9042af9f23?w=800",
                Progress = 0.0, Status = "PLANNING", CrewCount = 50,
                CreatedAt = new DateTime(2026, 5, 10, 0, 0, 0, DateTimeKind.Local)
            },
            new Project
            {
                Id = 105, Title = "Chuyến Xe Cuối Cùng", Genre = "Kịch tính",
                Description = "Một chuyến xe định mệnh mang theo những hành khách mang các câu chuyện bí mật.",
                Director = "Hoàng E",
                StartDate = new DateTime(2025, 6, 20, 0, 0, 0, DateTimeKind.Local),
                EndDate = new DateTime(2025, 11, 25, 0, 0, 0, DateTimeKind.Local),
                PosterUrl = "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=800",
                Progress = 1.0, Status = "COMPLETED", CrewCount = 20,
                CreatedAt = new DateTime(2025, 6, 20, 0, 0, 0, DateTimeKind.Local)
            },
            new Project
            {
                Id = 106, Title = "Hào Quang Rực Rỡ", Genre = "Âm nhạc / Lịch sử",
                Description = "Dự án điện ảnh hoàn thiện tái hiện hành trình vinh quang của thế hệ nghệ sĩ thập niên 90.",
                Director = "Phạm Hoàng Anh",
                StartDate = new DateTime(2025, 1, 15, 0, 0, 0, DateTimeKind.Local),
                EndDate = new DateTime(2025, 6, 30, 0, 0, 0, DateTimeKind.Local),
                PosterUrl = "https://images.unsplash.com/photo-1514525253161-7a46d19cd819?w=800",
                Progress = 1.0, Status = "COMPLETED", CrewCount = 65,
                CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Local)
            },
            new Project
            {
                Id = 107, Title = "Vệt Sáng Đêm Thu", Genre = "Lãng mạn / Tâm lý",
                Description = "Ký ức về tình yêu đầu đời giữa thành phố sương mù Đà Lạt.",
                Director = "Vũ Hà",
                StartDate = new DateTime(2026, 5, 10, 0, 0, 0, DateTimeKind.Local),
                EndDate = new DateTime(2026, 9, 30, 0, 0, 0, DateTimeKind.Local),
                PosterUrl = "https://images.unsplash.com/photo-1470071459604-3b5ec3a7fe05?w=800",
                Progress = 0.45, Status = "SHOOTING", CrewCount = 38,
                CreatedAt = new DateTime(2026, 4, 20, 0, 0, 0, DateTimeKind.Local)
            },
            new Project
            {
                Id = 108, Title = "Ký Ức Thời Gian", Genre = "Viễn tưởng / Tình cảm",
                Description = "Hành trình xuyên không trở lại thập niên 90 để sửa chữa sai lầm tuổi trẻ.",
                Director = "Nguyễn Vũ",
                StartDate = new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Local),
                EndDate = new DateTime(2026, 8, 30, 0, 0, 0, DateTimeKind.Local),
                PosterUrl = "https://images.unsplash.com/photo-1518709268805-4e9042af9f23?w=800",
                Progress = 0.85, Status = "POST_PRODUCTION", CrewCount = 50,
                CreatedAt = new DateTime(2026, 1, 15, 0, 0, 0, DateTimeKind.Local)
            }
        );

        // Seed Acts cho các dự án
        modelBuilder.Entity<Act>().HasData(
            // Acts cho Project 101 (Ánh Sáng Thành Phố)
            new Act { Id = 101, ProjectId = 101, SequenceOrder = 1, Title = "Hồi I - Khởi đầu", Summary = "Thám tử Lâm nhận vụ án đầu tiên", Status = "DONE" },
            new Act { Id = 102, ProjectId = 101, SequenceOrder = 2, Title = "Hồi II - Điều tra", Summary = "Lâm và Linh bắt đầu điều tra", Status = "IN_PROGRESS" },
            new Act { Id = 103, ProjectId = 101, SequenceOrder = 3, Title = "Hồi III - Nguy hiểm", Summary = "Manh mối dẫn đến nguy hiểm", Status = "WAITING" },
            new Act { Id = 104, ProjectId = 101, SequenceOrder = 4, Title = "Hồi IV - Kết cục", Summary = "Sự thật được phơi bày", Status = "WAITING" },
            
            // Acts cho Project 102 (Mưa Hè)
            new Act { Id = 105, ProjectId = 102, SequenceOrder = 1, Title = "Hồi I - Gặp gỡ", Summary = "Những người bạn gặp lại nhau", Status = "DONE" },
            new Act { Id = 106, ProjectId = 102, SequenceOrder = 2, Title = "Hồi II - Mâu thuẫn", Summary = "Các mối quan hệ bắt đầu rạn nứt", Status = "IN_PROGRESS" },
            new Act { Id = 107, ProjectId = 102, SequenceOrder = 3, Title = "Hồi III - Hòa giải", Summary = "Tìm lại tình bạn", Status = "WAITING" },
            
            // Acts cho Project 103 (Quái Vật Đêm)
            new Act { Id = 108, ProjectId = 103, SequenceOrder = 1, Title = "Hồi I - Chuyển đến", Summary = "Gia đình chuyển vào ngôi nhà cũ", Status = "DONE" },
            new Act { Id = 109, ProjectId = 103, SequenceOrder = 2, Title = "Hồi II - Bí ẩn", Summary = "Những sự kiện kỳ lạ xảy ra", Status = "DONE" },
            new Act { Id = 110, ProjectId = 103, SequenceOrder = 3, Title = "Hồi III - Đối mặt", Summary = "Đối mặt với bí mật ngôi nhà", Status = "IN_PROGRESS" },
            
            // Acts cho Project 104 (Biệt Đội Săn Bóng Đêm)
            new Act { Id = 111, ProjectId = 104, SequenceOrder = 1, Title = "Hồi I - Tập hợp", Summary = "Các thành viên đặc nhiệm hội tụ", Status = "WAITING" },
            new Act { Id = 112, ProjectId = 104, SequenceOrder = 2, Title = "Hồi II - Xâm nhập", Summary = "Đột nhập vào căn cứ ngầm", Status = "WAITING" },
            
            // Acts cho Project 105 (Chuyến Xe Cuối Cùng)
            new Act { Id = 113, ProjectId = 105, SequenceOrder = 1, Title = "Hồi I - Lên xe", Summary = "Hành khách lên xe trong đêm bão", Status = "DONE" },
            new Act { Id = 114, ProjectId = 105, SequenceOrder = 2, Title = "Hồi II - Sự thật", Summary = "Những bí mật dần bị lột trần", Status = "DONE" },

            // Acts cho Project 106 (Hào Quang Rực Rỡ - COMPLETED)
            new Act { Id = 115, ProjectId = 106, SequenceOrder = 1, Title = "Hồi I - Bước Chân Đầu Tiên", Summary = "Sáng tác bản hit đầu tay tại phòng thu", Status = "DONE" },
            new Act { Id = 116, ProjectId = 106, SequenceOrder = 2, Title = "Hồi II - Áp Lực Hào Quang", Summary = "Đỉnh cao sự nghiệp và xung đột nghệ thuật", Status = "DONE" },
            new Act { Id = 117, ProjectId = 106, SequenceOrder = 3, Title = "Hồi III - Đêm Nhạc Để Đời", Summary = "Concert bùng nổ tại Nhà Hát Lớn", Status = "DONE" },

            // Acts cho Project 107 (Vệt Sáng Đêm Thu)
            new Act { Id = 118, ProjectId = 107, SequenceOrder = 1, Title = "Hồi I - Bức Tranh Dở Dang", Summary = "Nét cọ đầu tiên giữa đồi mây Đà Lạt", Status = "IN_PROGRESS" },

            // Acts cho Project 108 (Ký Ức Thời Gian)
            new Act { Id = 119, ProjectId = 108, SequenceOrder = 1, Title = "Hồi I - Cỗ Máy Thời Gian", Summary = "Thử nghiệm thiết bị xuyên không", Status = "DONE" },
            new Act { Id = 120, ProjectId = 108, SequenceOrder = 2, Title = "Hồi II - Trở Về Quá Khứ", Summary = "Hành trình năm 1995", Status = "DONE" }
        );

        modelBuilder.Entity<Character>().HasData(
            // Project 101 Characters
            new Character { Id = 101, ProjectId = 101, Name = "Lâm",  Role = "MAIN",    Description = "Thám tử Nam, cứng rắn và tận tâm với công việc", CastingStatus = "APPROVED" },
            new Character { Id = 102, ProjectId = 101, Name = "Linh", Role = "MAIN",    Description = "Nữ luật sư tài ba, quyết đoán",                  CastingStatus = "APPROVED" },
            new Character { Id = 103, ProjectId = 101, Name = "Minh", Role = "SUPPORT", Description = "Đồng sự của Lâm",                               CastingStatus = "PENDING" },
            new Character { Id = 104, ProjectId = 101, Name = "Hải",  Role = "SUPPORT", Description = "Nhân chứng cốt lõi của vụ án mạng",            CastingStatus = "APPROVED" },
            new Character { Id = 105, ProjectId = 101, Name = "Phương", Role = "CROWD",   Description = "Người đi đường hoảng loạn khi thấy thi thể",    CastingStatus = "PENDING" },
            
            // Project 102 Characters
            new Character { Id = 106, ProjectId = 102, Name = "Hùng", Role = "MAIN",    Description = "Chàng sinh viên nghèo đầy nghị lực",            CastingStatus = "APPROVED" },
            new Character { Id = 107, ProjectId = 102, Name = "Vy",   Role = "MAIN",    Description = "Cô tiểu thư đài các say mê nghệ thuật",         CastingStatus = "APPROVED" },
            
            // Project 103 Characters
            new Character { Id = 108, ProjectId = 103, Name = "Ông Năm", Role = "SUPPORT", Description = "Người gác cổng bí ẩn có hành tung kỳ lạ",      CastingStatus = "APPROVED" },
            
            // Project 104 Characters
            new Character { Id = 109, ProjectId = 104, Name = "Sơn",  Role = "MAIN",    Description = "Đặc nhiệm quả cảm, kỹ năng võ thuật đỉnh cao",  CastingStatus = "PENDING" },
            new Character { Id = 110, ProjectId = 104, Name = "Dung", Role = "SUPPORT", Description = "Nữ hacker chuyên nghiệp cung cấp thông tin",   CastingStatus = "PENDING" },
            
            // Project 105 Characters
            new Character { Id = 111, ProjectId = 105, Name = "Bác Tài", Role = "MAIN",    Description = "Tài xế trung niên ít nói đầy suy tư",           CastingStatus = "APPROVED" },
            new Character { Id = 112, ProjectId = 105, Name = "Khách Lạ", Role = "SUPPORT", Description = "Vị khách bí ẩn lên xe giữa đêm mưa",          CastingStatus = "APPROVED" },

            // Project 106 Characters
            new Character { Id = 113, ProjectId = 106, Name = "Bảo Ngọc", Role = "MAIN", Description = "Ngôi sao âm nhạc thập niên 90 với giọng hát thiên bẩm", CastingStatus = "APPROVED" },
            new Character { Id = 114, ProjectId = 106, Name = "Đăng Khoa", Role = "MAIN", Description = "Nhạc sĩ thiên tài đứng đằng sau hàng loạt bản nhạc trữ tình", CastingStatus = "APPROVED" },
            new Character { Id = 115, ProjectId = 106, Name = "Quang Huy", Role = "SUPPORT", Description = "Nhà sản xuất âm nhạc quyền lực", CastingStatus = "APPROVED" },

            // Project 107 Characters
            new Character { Id = 116, ProjectId = 107, Name = "Hoàng", Role = "MAIN", Description = "Họa sĩ tài hoa tìm kiếm cảm hứng sáng tác", CastingStatus = "APPROVED" },

            // Project 108 Characters
            new Character { Id = 117, ProjectId = 108, Name = "Giáo sư Trí", Role = "MAIN", Description = "Nhà vật lý phát minh cỗ máy thời gian", CastingStatus = "APPROVED" },
            new Character { Id = 118, ProjectId = 108, Name = "Linh 90s", Role = "MAIN", Description = "Cô gái dịu dàng năm 1995", CastingStatus = "APPROVED" }
        );

        modelBuilder.Entity<Location>().HasData(
            // Project 101 Locations
            new Location { Id = 101, ProjectId = 101, Name = "Nhà Hát Lớn", Setting = "INT", Time = "NIGHT", Notes = "Cần đèn chiếu sáng chuyên nghiệp, có âm thanh surround" },
            new Location { Id = 102, ProjectId = 101, Name = "Phố Cũ Hàng Nón", Setting = "EXT", Time = "DAY", Notes = "Quay vào buổi sáng, tránh đám đông" },
            new Location { Id = 103, ProjectId = 101, Name = "Nhà Máy Khai Thác", Setting = "INT", Time = "NIGHT", Notes = "Cấu trúc bê tông bị phá hủy, yêu cầu an toàn cao" },
            
            // Project 102 Locations
            new Location { Id = 104, ProjectId = 102, Name = "Quán Cà Phê Vỉa Hè", Setting = "EXT", Time = "DAY", Notes = "Bàn ghế gỗ cũ, không quá sáng" },
            
            // Project 103 Locations
            new Location { Id = 105, ProjectId = 103, Name = "Trường Đại Học", Setting = "INT", Time = "DAY", Notes = "Hội trường rộng, kiến trúc cổ" },
            
            // Project 104 Locations
            new Location { Id = 106, ProjectId = 104, Name = "Biệt Thự Bỏ Hoang", Setting = "EXT", Time = "NIGHT", Notes = "Không khí rùng rợn, chuẩn bị thiết bị chống nước" },
            
            // Project 105 Locations
            new Location { Id = 107, ProjectId = 105, Name = "Trạm Dừng Chân", Setting = "INT", Time = "NIGHT", Notes = "Không gian ấm cúng tương phản với giông bão bên ngoài" },

            // Project 106 Locations
            new Location { Id = 108, ProjectId = 106, Name = "Sân Sân Sân Khấu Nhà Hát", Setting = "INT", Time = "NIGHT", Notes = "Sân khấu tráng lệ ánh đèn chùm" },
            new Location { Id = 109, ProjectId = 106, Name = "Phòng Thu Băng Cối", Setting = "INT", Time = "DAY", Notes = "Cách âm cổ điển thập niên 90" },

            // Project 107 Locations
            new Location { Id = 110, ProjectId = 107, Name = "Xưởng Vẽ Đồi Cầu Đất", Setting = "INT", Time = "DAY", Notes = "Nhà gỗ nhìn ra thung lũng mây" },

            // Project 108 Locations
            new Location { Id = 111, ProjectId = 108, Name = "Phòng Thí Nghiệm Gia Tốc", Setting = "INT", Time = "NIGHT", Notes = "Cỗ máy thời gian trung tâm" }
        );

        modelBuilder.Entity<Scene>().HasData(
            // ── Project 101 – Ánh Sáng Thành Phố ──────────────────────────────
            new Scene { Id = 101,  ActId = 101, LocationId = 101, SceneNumber = "1",  Title = "Lâm nhận lệnh",          Setting = "INT", Time = "NIGHT", Status = "DONE",        Summary = "Thám tử Lâm nhận được tin nhắn bí ẩn" },
            new Scene { Id = 102,  ActId = 101, LocationId = 102, SceneNumber = "2",  Title = "Phố cũ ban mai",          Setting = "EXT", Time = "DAY",   Status = "DONE",        Summary = "Lâm dạo quanh hiện trường đầu tiên" },
            new Scene { Id = 103,  ActId = 101, LocationId = 103, SceneNumber = "3",  Title = "Cuộc chạm mặt đầu tiên", Setting = "INT", Time = "NIGHT", Status = "DONE",        Summary = "Lâm gặp nhân chứng trong nhà máy cũ" },
            new Scene { Id = 104,  ActId = 102, LocationId = 102, SceneNumber = "4",  Title = "Điều tra ngoại cảnh",    Setting = "EXT", Time = "DAY",   Status = "DONE",        Summary = "Lâm và Linh khảo sát phố cũ" },
            new Scene { Id = 105,  ActId = 102, LocationId = 101, SceneNumber = "5",  Title = "Cuộc họp bí mật",        Setting = "INT", Time = "NIGHT", Status = "IN_PROGRESS", Summary = "Hai người trao đổi bằng chứng tại nhà hát" },
            new Scene { Id = 106,  ActId = 102, LocationId = 103, SceneNumber = "6",  Title = "Đối mặt kẻ gian",        Setting = "INT", Time = "NIGHT", Status = "IN_PROGRESS", Summary = "Phát hiện âm mưu trong nhà máy" },
            new Scene { Id = 107,  ActId = 103, LocationId = 101, SceneNumber = "7",  Title = "Bẫy tại nhà hát",        Setting = "INT", Time = "NIGHT", Status = "TODO",        Summary = "Lâm bị dụ vào bẫy" },
            new Scene { Id = 108,  ActId = 103, LocationId = 102, SceneNumber = "8",  Title = "Đuổi bắt trên phố",      Setting = "EXT", Time = "DAY",   Status = "TODO",        Summary = "Cuộc truy đuổi ngoài phố" },
            new Scene { Id = 109,  ActId = 104, LocationId = 101, SceneNumber = "9",  Title = "Phơi bày sự thật",       Setting = "INT", Time = "NIGHT", Status = "TODO",        Summary = "Tất cả được phơi bày dưới ánh đèn nhà hát" },
            new Scene { Id = 110,  ActId = 104, LocationId = 103, SceneNumber = "10", Title = "Kết thúc",               Setting = "INT", Time = "NIGHT", Status = "TODO",        Summary = "Cảnh kết thúc trong nhà máy" },

            // ── Project 102 – Mưa Hè ───────────────────────────────────────────
            new Scene { Id = 111, ActId = 105, LocationId = 104, SceneNumber = "1",  Title = "Buổi sáng quán cà phê",  Setting = "EXT", Time = "DAY",   Status = "DONE",        Summary = "Nhóm bạn gặp lại tại quán quen" },
            new Scene { Id = 112, ActId = 105, LocationId = 104, SceneNumber = "2",  Title = "Ký ức mùa hè",           Setting = "EXT", Time = "DAY",   Status = "DONE",        Summary = "Hồi ký về kỳ nghỉ hè xưa" },
            new Scene { Id = 113, ActId = 106, LocationId = 104, SceneNumber = "3",  Title = "Mâu thuẫn bùng phát",   Setting = "EXT", Time = "DAY",   Status = "IN_PROGRESS", Summary = "Cuộc cãi vã tại quán cà phê" },
            new Scene { Id = 114, ActId = 107, LocationId = 104, SceneNumber = "4",  Title = "Hòa giải",               Setting = "EXT", Time = "DAY",   Status = "TODO",        Summary = "Tình bạn được hàn gắn" },

            // ── Project 103 – Quái Vật Đêm ─────────────────────────────────────
            new Scene { Id = 115, ActId = 108, LocationId = 105, SceneNumber = "1", Title = "Đêm đầu tiên",           Setting = "INT", Time = "NIGHT", Status = "DONE",        Summary = "Gia đình đặt chân vào ngôi nhà" },
            new Scene { Id = 116, ActId = 108, LocationId = 105, SceneNumber = "2", Title = "Tiếng động lạ",          Setting = "INT", Time = "NIGHT", Status = "DONE",        Summary = "Tiếng kỳ lạ từ tầng hầm" },
            new Scene { Id = 117, ActId = 109, LocationId = 105, SceneNumber = "3", Title = "Khám phá tầng hầm",      Setting = "INT", Time = "NIGHT", Status = "DONE",        Summary = "Phát hiện căn phòng bí mật" },
            new Scene { Id = 118, ActId = 109, LocationId = 105, SceneNumber = "4", Title = "Bí mật được hé lộ",      Setting = "INT", Time = "NIGHT", Status = "DONE",        Summary = "Hiểu được lịch sử ngôi nhà" },
            new Scene { Id = 119, ActId = 110, LocationId = 105, SceneNumber = "5", Title = "Đêm kinh hoàng",         Setting = "INT", Time = "NIGHT", Status = "IN_PROGRESS", Summary = "Đối mặt trực tiếp với bí ẩn" },

            // ── Project 104 – Biệt Đội Săn Bóng Đêm ─────────────────────────────
            new Scene { Id = 120, ActId = 111, LocationId = 106, SceneNumber = "1", Title = "Tập hợp lực lượng",      Setting = "EXT", Time = "NIGHT", Status = "TODO",        Summary = "Sơn và Dung lên kế hoạch tác chiến tại ngoại ô" },

            // ── Project 105 – Chuyến Xe Cuối Cùng ──────────────────────────────
            new Scene { Id = 121, ActId = 113, LocationId = 107, SceneNumber = "1", Title = "Đón khách",              Setting = "INT", Time = "NIGHT", Status = "DONE",        Summary = "Bác Tài đón Khách Lạ lên xe giữa mưa to" },

            // ── Project 106 – Hào Quang Rực Rỡ (COMPLETED) ─────────────────────
            new Scene { Id = 122, ActId = 115, LocationId = 109, SceneNumber = "1", Title = "Bản demo đầu tiên", Setting = "INT", Time = "DAY", Status = "DONE", Summary = "Bảo Ngọc thu âm bản hit dưới sự hướng dẫn của Đăng Khoa" },
            new Scene { Id = 123, ActId = 116, LocationId = 109, SceneNumber = "2", Title = "Xung đột nghệ thuật", Setting = "INT", Time = "DAY", Status = "DONE", Summary = "Bất đồng phong cách sáng tác giữa Đăng Khoa và Quang Huy" },
            new Scene { Id = 124, ActId = 117, LocationId = 108, SceneNumber = "3", Title = "Concert bùng nổ", Setting = "INT", Time = "NIGHT", Status = "DONE", Summary = "Đêm trình diễn thăng hoa tại Nhà Hát Lớn" },

            // ── Project 107 – Vệt Sáng Đêm Thu ─────────────────────────────────
            new Scene { Id = 125, ActId = 118, LocationId = 110, SceneNumber = "1", Title = "Nét vẽ đầu tiên", Setting = "INT", Time = "DAY", Status = "IN_PROGRESS", Summary = "Hoàng vẽ bức họa mùa thu ngập tràn ánh nắng" },

            // ── Project 108 – Ký Ức Thời Gian ─────────────────────────────────
            new Scene { Id = 126, ActId = 119, LocationId = 111, SceneNumber = "1", Title = "Kích hoạt cổng thời gian", Setting = "INT", Time = "NIGHT", Status = "DONE", Summary = "Trí kích hoạt năng lượng từ trường" },
            new Scene { Id = 127, ActId = 120, LocationId = 111, SceneNumber = "2", Title = "Gặp lại Linh năm 1995", Setting = "INT", Time = "DAY", Status = "DONE", Summary = "Chuyến đi thành công trở về quá khứ" }
        );

        // Seed SceneCharacters (liên kết Scene - Character)
        modelBuilder.Entity<SceneCharacter>().HasData(
            // Project 101 scenes
            new SceneCharacter { SceneId = 101, CharacterId = 101 },
            new SceneCharacter { SceneId = 102, CharacterId = 101 },
            new SceneCharacter { SceneId = 102, CharacterId = 103 },
            new SceneCharacter { SceneId = 103, CharacterId = 101 },
            new SceneCharacter { SceneId = 103, CharacterId = 104 },
            new SceneCharacter { SceneId = 104, CharacterId = 101 },
            new SceneCharacter { SceneId = 104, CharacterId = 102 },
            new SceneCharacter { SceneId = 105, CharacterId = 101 },
            new SceneCharacter { SceneId = 105, CharacterId = 102 },
            new SceneCharacter { SceneId = 106, CharacterId = 101 },
            new SceneCharacter { SceneId = 106, CharacterId = 103 },
            new SceneCharacter { SceneId = 106, CharacterId = 104 },
            new SceneCharacter { SceneId = 107, CharacterId = 101 },
            new SceneCharacter { SceneId = 108, CharacterId = 101 },
            new SceneCharacter { SceneId = 108, CharacterId = 103 },
            new SceneCharacter { SceneId = 109, CharacterId = 101 },
            new SceneCharacter { SceneId = 109, CharacterId = 102 },
            new SceneCharacter { SceneId = 110, CharacterId = 101 },
            new SceneCharacter { SceneId = 110, CharacterId = 105 },

            // Project 102 scenes
            new SceneCharacter { SceneId = 111, CharacterId = 106 },
            new SceneCharacter { SceneId = 111, CharacterId = 107 },
            new SceneCharacter { SceneId = 112, CharacterId = 106 },
            new SceneCharacter { SceneId = 113, CharacterId = 106 },
            new SceneCharacter { SceneId = 113, CharacterId = 107 },
            new SceneCharacter { SceneId = 114, CharacterId = 106 },

            // Project 103 scenes
            new SceneCharacter { SceneId = 115, CharacterId = 108 },
            new SceneCharacter { SceneId = 116, CharacterId = 108 },
            new SceneCharacter { SceneId = 117, CharacterId = 108 },
            new SceneCharacter { SceneId = 118, CharacterId = 108 },

            // Project 104 scenes
            new SceneCharacter { SceneId = 120, CharacterId = 109 },
            new SceneCharacter { SceneId = 120, CharacterId = 110 },

            // Project 105 scenes
            new SceneCharacter { SceneId = 121, CharacterId = 111 },
            new SceneCharacter { SceneId = 121, CharacterId = 112 },

            // Project 106 scenes
            new SceneCharacter { SceneId = 122, CharacterId = 113 },
            new SceneCharacter { SceneId = 122, CharacterId = 114 },
            new SceneCharacter { SceneId = 123, CharacterId = 113 },
            new SceneCharacter { SceneId = 123, CharacterId = 115 },
            new SceneCharacter { SceneId = 124, CharacterId = 113 },
            new SceneCharacter { SceneId = 124, CharacterId = 114 },
            new SceneCharacter { SceneId = 124, CharacterId = 115 },

            // Project 107 scenes
            new SceneCharacter { SceneId = 125, CharacterId = 116 },

            // Project 108 scenes
            new SceneCharacter { SceneId = 126, CharacterId = 117 },
            new SceneCharacter { SceneId = 127, CharacterId = 117 },
            new SceneCharacter { SceneId = 127, CharacterId = 118 }
        );

        // Configure User unique index
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Username)
            .IsUnique();

        // Seed Users (writer123 / producer123)
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                Username = "writer",
                FullName = "Biên Kịch Chính",
                Role = "SCREENWRITER",
                PasswordHash = "955e4bf377f0ffb5748805f6e80b2d6a599d1945f7823e5904d9a6c117d74d1a", // writer123
                CreatedAt = baseDate
            },
            new User
            {
                Id = 2,
                Username = "producer",
                FullName = "Nhà Sản Xuất Trưởng",
                Role = "PRODUCER",
                PasswordHash = "3b827df64be8723c06f3630f9a2b535d88f619bcf8e0f11075677d248de30c6a", // producer123
                CreatedAt = baseDate
            }
        );
    }
}
