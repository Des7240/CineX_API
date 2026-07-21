using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CineX_API.Data.Migrations
{
    /// <inheritdoc />
    public partial class ResetDemoDataForShowcase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
TRUNCATE TABLE "SceneCharacters", "Notifications", "Scenes", "Acts", "Characters", "Locations", "Projects", "Users" RESTART IDENTITY CASCADE;

INSERT INTO "Users" ("Id", "Username", "PasswordHash", "FullName", "Role", "CreatedAt") VALUES
(1, 'writer', '955e4bf377f0ffb5748805f6e80b2d6a599d1945f7823e5904d9a6c117d74d1a', 'Bien Kich Chinh', 'SCREENWRITER', '2024-01-01 00:00:00'),
(2, 'producer', '3b827df64be8723c06f3630f9a2b535d88f619bcf8e0f11075677d248de30c6a', 'Nha San Xuat Truong', 'PRODUCER', '2024-01-01 00:00:00');

INSERT INTO "Projects" ("Id", "Title", "Genre", "Description", "Director", "StartDate", "EndDate", "PosterUrl", "Progress", "Status", "CrewCount", "CreatedAt") VALUES
(1, 'Dem Dau Tien', 'Tam ly / Gian diep', 'Mot cuu diep vien nhan nhiem vu cuoi cung trong thanh pho suong mu.', 'Tran Van Nam', '2026-08-01 00:00:00', '2026-11-15 00:00:00', 'https://images.unsplash.com/photo-1485846234645-a62644f84728?w=800', 0.58, 'SHOOTING', 45, '2026-07-01 10:00:00'),
(2, 'Ranh Gioi Binh Yen', 'Hanh dong / Drama', 'Luc luong cuu ho doi mat voi tran sat lo lon tren vung cao.', 'Le Minh', '2026-09-10 00:00:00', '2027-01-20 00:00:00', 'https://images.unsplash.com/photo-1500530855697-b586d89ba3ee?w=800', 0.18, 'SHOOTING', 36, '2026-07-05 08:30:00'),
(3, 'Hao Quang Ruc Ro', 'Am nhac / Lich su', 'Hanh trinh vinh quang va mat trai san khau cua mot ngoi sao thap nien 90.', 'Pham Hoang Anh', '2025-01-15 00:00:00', '2025-06-30 00:00:00', 'https://images.unsplash.com/photo-1514525253161-7a46d19cd819?w=800', 1.0, 'COMPLETED', 65, '2025-01-01 08:00:00'),
(4, 'Ky Uc Thoi Gian', 'Vien tuong / Tinh cam', 'Mot nha vat ly tro ve nam 1995 de sua sai lam tuoi tre.', 'Nguyen Vu', '2026-02-01 00:00:00', '2026-08-30 00:00:00', 'https://images.unsplash.com/photo-1518709268805-4e9042af9f23?w=800', 0.82, 'POST_PRODUCTION', 50, '2026-01-15 09:00:00'),
(5, 'Bao Xanh', 'Phieu luu / Tham hiem', 'Doan thuy thu tre ra khoi va doi mat voi con bao lon tren bien Dong.', 'Dang Tuan', '2026-11-01 00:00:00', '2027-03-15 00:00:00', 'https://images.unsplash.com/photo-1507525428034-b723cf961d3e?w=800', 0.0, 'PLANNING', 28, '2026-07-12 14:00:00'),
(6, 'Vet Sang Dem Thu', 'Lang man / Tam ly', 'Mot hoa si Da Lat tim lai cam hung giua mua suong mu.', 'Vu Ha', '2026-05-10 00:00:00', '2026-09-30 00:00:00', 'https://images.unsplash.com/photo-1470071459604-3b5ec3a7fe05?w=800', 0.43, 'SHOOTING', 38, '2026-04-20 11:20:00'),
(7, 'Thanh Pho Khong Ngu', 'Toi pham / Thriller', 'Doi dieu tra truy theo duong day tien ao trong dem Sai Gon.', 'Bui Quoc Huy', '2026-07-20 00:00:00', '2026-12-22 00:00:00', 'https://images.unsplash.com/photo-1519608487953-e999c86e7455?w=800', 0.35, 'SHOOTING', 52, '2026-06-18 13:15:00'),
(8, 'Tram Cuoi Mua Dong', 'Tinh cam / Chien tranh', 'Hai nguoi tre gap lai nhau tai mot ga tau cu sau nhieu nam xa cach.', 'Do Mai Anh', '2025-10-01 00:00:00', '2026-04-12 00:00:00', 'https://images.unsplash.com/photo-1488415032361-b7e238421f1b?w=800', 0.78, 'POST_PRODUCTION', 41, '2025-09-12 09:45:00'),
(9, 'Duong Den Sao Hoa', 'Khoa hoc vien tuong', 'Phi hanh doan Viet dau tien chuan bi chuyen bay mo phong len Sao Hoa.', 'Hoang Nhat', '2027-01-10 00:00:00', '2027-07-30 00:00:00', 'https://images.unsplash.com/photo-1446776811953-b23d57bd21aa?w=800', 0.0, 'PLANNING', 60, '2026-07-15 16:10:00'),
(10, 'Nhung Ngay Khong Ten', 'Gia dinh / Doi thuong', 'Mot gia dinh ba the he hoc cach tha thu trong nhung ngay cuoi nam.', 'Nguyen Khanh Linh', '2024-08-05 00:00:00', '2025-02-28 00:00:00', 'https://images.unsplash.com/photo-1492684223066-81342ee5ff30?w=800', 1.0, 'COMPLETED', 24, '2024-07-22 07:50:00');

INSERT INTO "Acts" ("Id", "ProjectId", "SequenceOrder", "Title", "Summary", "Status", "IsDeleted") VALUES
(1, 1, 1, 'Hoi I - Tin Hieu', 'Nam nhan thong diep ma hoa dau tien.', 'DONE', false),
(2, 1, 2, 'Hoi II - Dot Nhap', 'Nhom dieu tra lan theo dau vet trong dem.', 'IN_PROGRESS', false),
(3, 1, 3, 'Hoi III - Lat Mat', 'Ke chu muu lo dien tai can ho bi mat.', 'WAITING', true),
(4, 2, 1, 'Hoi I - Len Duong', 'Doi cuu ho nhan tin bao khan cap.', 'IN_PROGRESS', false),
(5, 2, 2, 'Hoi II - Tam Bao', 'Ca doi doi mat voi mua lu va sat lo.', 'WAITING', false),
(6, 2, 3, 'Hoi III - Binh Minh', 'Nguoi bi nan duoc dua ve noi an toan.', 'WAITING', false),
(7, 3, 1, 'Hoi I - Ban Demo', 'Bao Ngoc gap Dang Khoa tai phong thu.', 'DONE', false),
(8, 3, 2, 'Hoi II - Ap Luc', 'Danh tieng keo theo xung dot nghe thuat.', 'DONE', false),
(9, 3, 3, 'Hoi III - Dem Nhac', 'Concert lon khep lai hanh trinh ruc ro.', 'DONE', false),
(10, 4, 1, 'Hoi I - Co May', 'Giao su Tri kich hoat thiet bi thoi gian.', 'DONE', false),
(11, 4, 2, 'Hoi II - Nam 1995', 'Tri tim lai Linh giua pho cu.', 'DONE', false),
(12, 4, 3, 'Hoi III - Vong Lap', 'Su that ve ky uc duoc giai ma.', 'IN_PROGRESS', false),
(13, 5, 1, 'Hoi I - Ra Khoi', 'Thuyen truong Son tap hop thuy thu.', 'WAITING', false),
(14, 5, 2, 'Hoi II - Tam Bao Xanh', 'Con tau di vao vung ap thap nguy hiem.', 'WAITING', false),
(15, 5, 3, 'Hoi III - Hai Dang', 'Anh sang cuu ho xuat hien tren bien.', 'WAITING', false),
(16, 6, 1, 'Hoi I - Buc Tranh', 'Hoang tim thay khung canh mua thu.', 'DONE', false),
(17, 6, 2, 'Hoi II - La Thu', 'Mai gui lai nhung dieu chua tung noi.', 'IN_PROGRESS', false),
(18, 6, 3, 'Hoi III - Vet Sang', 'Buc tranh cuoi cung duoc hoan thanh.', 'WAITING', false),
(19, 7, 1, 'Hoi I - Man Dem', 'Doi dieu tra tiep can vu an tien ao.', 'DONE', false),
(20, 7, 2, 'Hoi II - Giao Dich', 'Dau vet dan den mot club ngam.', 'IN_PROGRESS', false),
(21, 7, 3, 'Hoi III - Mat Na', 'Noi bo doi dieu tra co ke phan boi.', 'IN_PROGRESS', false),
(22, 8, 1, 'Hoi I - Ga Tau', 'Hai nguoi cu gap lai trong mua dong.', 'DONE', false),
(23, 8, 2, 'Hoi II - Buc Thu', 'Qua khu chien tranh hien ve qua nhung la thu.', 'DONE', false),
(24, 8, 3, 'Hoi III - Chuyen Tau Cuoi', 'Ho chon cach roi di hay o lai.', 'IN_PROGRESS', false),
(25, 9, 1, 'Hoi I - Mo Phong', 'Phi hanh doan bat dau chuong trinh huan luyen.', 'WAITING', false),
(26, 9, 2, 'Hoi II - Su Co', 'He thong mo phong mat on dinh.', 'WAITING', false),
(27, 9, 3, 'Hoi III - Quyet Dinh', 'Lenh phong duoc can nhac trong 24 gio.', 'WAITING', false),
(28, 10, 1, 'Hoi I - Tro Ve', 'Cac thanh vien gia dinh ve nha cuoi nam.', 'DONE', false),
(29, 10, 2, 'Hoi II - Khoang Cach', 'Nhung xung dot cu duoc goi lai.', 'DONE', false),
(30, 10, 3, 'Hoi III - Bua Com', 'Bua com tat nien noi lai gia dinh.', 'DONE', false);

INSERT INTO "Locations" ("Id", "Name", "Setting", "Time", "Notes", "ProjectId") VALUES
(1, 'Quan Cafe Co', 'INT', 'DAY', 'Khong gian hep, anh sang tu cua kinh lon.', 1),
(2, 'Ben Cang Dem', 'EXT', 'NIGHT', 'Can may tao suong va den xanh do phan quang.', 1),
(3, 'Tram Cuu Ho Vung Cao', 'INT', 'DAY', 'Tram go don so, nhieu ban do dia hinh.', 2),
(4, 'Rung Gia Mu Suong', 'EXT', 'DAY', 'Duong dat doc, can thiet bi bao ho.', 2),
(5, 'Phong Thu Bang Coi', 'INT', 'DAY', 'Phong thu co dien voi may ghi am analog.', 3),
(6, 'Nha Hat Lon', 'INT', 'NIGHT', 'San khau lon, anh den vang va hang ghe khan gia.', 3),
(7, 'Phong Thi Nghiem Co Kinh', 'INT', 'NIGHT', 'May gia toc trung tam va bang mach sang.', 4),
(8, 'Pho Cu Thap Nien 90', 'EXT', 'DAY', 'Bang hieu ve tay va xe dap co.', 4),
(9, 'Boong Tau Bien Dong', 'EXT', 'DAY', 'Gio manh, day neo va thung hang.', 5),
(10, 'Khoang May Tau', 'INT', 'NIGHT', 'Khong gian hep, can am thanh dong co.', 5),
(11, 'Xuong Ve Da Lat', 'INT', 'DAY', 'Nha go nhin ra thung lung may.', 6),
(12, 'Doi Thong Suong Mu', 'EXT', 'DAY', 'Duong mon day la kho va suong som.', 6),
(13, 'Van Phong An Ninh Mang', 'INT', 'NIGHT', 'Man hinh lon va den neon lanh.', 7),
(14, 'Hem Sai Gon Mua Dem', 'EXT', 'NIGHT', 'Mat duong uot, bien quang cao phan chieu.', 7),
(15, 'Ga Tau Cu', 'INT', 'DAY', 'San ga vang nguoi voi ghe go cu.', 8),
(16, 'Cau Sat Mua Dong', 'EXT', 'NIGHT', 'Can canh tuyet gia va den pha tau.', 8),
(17, 'Trung Tam Mo Phong Vu Tru', 'INT', 'DAY', 'Buong lai mo phong va man hinh chien thuat.', 9),
(18, 'Sa Mac Do Mo Phong', 'EXT', 'DAY', 'Cat do, khong gian rong cho rover.', 9),
(19, 'Can Nha Cuoi Nam', 'INT', 'DAY', 'Phong khach am ap va ban tho gia dinh.', 10),
(20, 'San Thuong Dem Giao Thua', 'EXT', 'NIGHT', 'Phap hoa xa va anh den thanh pho.', 10);

INSERT INTO "Characters" ("Id", "Name", "Role", "ActorName", "Description", "ImageUrl", "CastingStatus", "ProjectId") VALUES
(1, 'Vu Quoc Nam', 'MAIN', 'Nguyen Thai Hoa', 'Cuu diep vien tram lang va quyet doan.', 'https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=400', 'APPROVED', 1),
(2, 'Le Mai Anh', 'MAIN', 'Tran Thu Ha', 'Nha bao dieu tra sac sao.', 'https://images.unsplash.com/photo-1494790108377-be9c29b29330?w=400', 'APPROVED', 1),
(3, 'Hoang Bach', 'SUPPORT', 'Pham Huy', 'Chuyen gia ma hoa ho tro tu xa.', 'https://images.unsplash.com/photo-1500648767791-00dcc994a43e?w=400', 'PENDING', 1),
(4, 'Doi Truong Hung', 'MAIN', 'Dang Quan', 'Chi huy cuu ho day kinh nghiem.', 'https://images.unsplash.com/photo-1472099645785-5658abf4ff4e?w=400', 'APPROVED', 2),
(5, 'Bac Si Tuan', 'SUPPORT', 'Trinh Thang', 'Bac si tre theo doi cuu ho.', 'https://images.unsplash.com/photo-1506794778202-cad84cf45f1d?w=400', 'APPROVED', 2),
(6, 'Tinh Nguyen Vien Thao', 'SUPPORT', 'Le Thanh', 'Phu trach hau can va lien lac.', 'https://images.unsplash.com/photo-1544005313-94ddf0286df2?w=400', 'PENDING', 2),
(7, 'Bao Ngoc', 'MAIN', 'Minh Hang', 'Ngoi sao am nhac co giong hat noi bat.', 'https://images.unsplash.com/photo-1517841905240-472988babdf9?w=400', 'APPROVED', 3),
(8, 'Dang Khoa', 'MAIN', 'Hua Vi Van', 'Nhac si dung sau cac ban hit.', 'https://images.unsplash.com/photo-1539571696357-5a69c17a67c6?w=400', 'APPROVED', 3),
(9, 'Quang Huy', 'SUPPORT', 'Quang Minh', 'Nha san xuat am nhac quyen luc.', 'https://images.unsplash.com/photo-1522075469751-3a6694fb2f61?w=400', 'APPROVED', 3),
(10, 'Giao Su Tri', 'MAIN', 'Thanh Loc', 'Nha vat ly tao ra co may thoi gian.', 'https://images.unsplash.com/photo-1501196354995-cbb51c65aaea?w=400', 'APPROVED', 4),
(11, 'Linh 90s', 'MAIN', 'Ninh Duong Lan Ngoc', 'Co gai nam 1995 gan voi ky uc cua Tri.', 'https://images.unsplash.com/photo-1534528741775-53994a69daeb?w=400', 'APPROVED', 4),
(12, 'Tro Ly An', 'SUPPORT', 'Lam Bao Chau', 'Nguoi canh giu phong thi nghiem.', 'https://images.unsplash.com/photo-1527980965255-d3b416303d12?w=400', 'PENDING', 4),
(13, 'Thuyen Truong Son', 'MAIN', 'Lien Binh Phat', 'Thuyen truong tre kien cuong.', 'https://images.unsplash.com/photo-1500648767791-00dcc994a43e?w=400', 'PENDING', 5),
(14, 'May Truong Kiet', 'SUPPORT', 'Huynh Dong', 'Nguoi giu trai tim con tau.', 'https://images.unsplash.com/photo-1560250097-0b93528c311a?w=400', 'PENDING', 5),
(15, 'Hoa Tieu Linh', 'SUPPORT', 'Kha Ngan', 'Hoa tieu tre co ban linh bien.', 'https://images.unsplash.com/photo-1544005313-94ddf0286df2?w=400', 'PENDING', 5),
(16, 'Hoa Si Hoang', 'MAIN', 'Quoc Truong', 'Hoa si tim lai cam hung sang tac.', 'https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=400', 'APPROVED', 6),
(17, 'Mai', 'MAIN', 'Jun Vu', 'Nguoi giu nhung la thu chua gui.', 'https://images.unsplash.com/photo-1517841905240-472988babdf9?w=400', 'APPROVED', 6),
(18, 'Chu Quan Tung', 'SUPPORT', 'Cong Ninh', 'Nguoi chung kien cau chuyen tinh cu.', 'https://images.unsplash.com/photo-1522075469751-3a6694fb2f61?w=400', 'PENDING', 6),
(19, 'Thanh Tra Khoa', 'MAIN', 'Kieu Minh Tuan', 'Canh sat dieu tra toi pham cong nghe.', 'https://images.unsplash.com/photo-1506794778202-cad84cf45f1d?w=400', 'APPROVED', 7),
(20, 'Hacker Nhi', 'MAIN', 'Hoang Yen Chibi', 'Chuyen gia truy vet tien ao.', 'https://images.unsplash.com/photo-1494790108377-be9c29b29330?w=400', 'APPROVED', 7),
(21, 'Ong Trum Zero', 'SUPPORT', 'Thai Hoa', 'Ke dieu hanh duong day ngam.', 'https://images.unsplash.com/photo-1560250097-0b93528c311a?w=400', 'PENDING', 7),
(22, 'An', 'MAIN', 'Avin Lu', 'Nguoi linh tre tro ve ga tau cu.', 'https://images.unsplash.com/photo-1539571696357-5a69c17a67c6?w=400', 'APPROVED', 8),
(23, 'Hoa', 'MAIN', 'Miu Le', 'Co gai giu buc thu cuoi cung.', 'https://images.unsplash.com/photo-1544005313-94ddf0286df2?w=400', 'APPROVED', 8),
(24, 'Ong Bao Ve Ga', 'SUPPORT', 'Huu Chau', 'Nguoi giu nhung cau chuyen cua ga tau.', 'https://images.unsplash.com/photo-1522075469751-3a6694fb2f61?w=400', 'APPROVED', 8),
(25, 'Chi Huy Lan', 'MAIN', 'Ngo Thanh Van', 'Chi huy chuong trinh vu tru.', 'https://images.unsplash.com/photo-1534528741775-53994a69daeb?w=400', 'PENDING', 9),
(26, 'Ky Su Minh', 'SUPPORT', 'Song Luan', 'Ky su dieu khien rover mo phong.', 'https://images.unsplash.com/photo-1472099645785-5658abf4ff4e?w=400', 'PENDING', 9),
(27, 'Ba Hanh', 'MAIN', 'Le Khanh', 'Nguoi me giu nep nha cuoi nam.', 'https://images.unsplash.com/photo-1544005313-94ddf0286df2?w=400', 'APPROVED', 10),
(28, 'Minh', 'SUPPORT', 'Tran Nghia', 'Nguoi con tro ve sau nhieu nam xa cach.', 'https://images.unsplash.com/photo-1539571696357-5a69c17a67c6?w=400', 'APPROVED', 10);

INSERT INTO "Scenes" ("Id", "ActId", "LocationId", "SceneNumber", "Title", "Setting", "Time", "Status", "Summary", "IsDeleted") VALUES
(1, 1, 1, '1', 'Tin hieu luc nua dem', 'INT', 'DAY', 'DONE', 'Nam nhan tap tin ma hoa tai quan cafe.', false),
(2, 1, 2, '2', 'Theo dau container', 'EXT', 'NIGHT', 'DONE', 'Mai Anh lan theo chiec container kha nghi.', false),
(3, 2, 1, '3', 'Giai ma du lieu', 'INT', 'DAY', 'IN_PROGRESS', 'Bach phat hien khoa truy cap bi an.', false),
(4, 2, 2, '4', 'Cuoc truy duoi tren cang', 'EXT', 'NIGHT', 'IN_PROGRESS', 'Nhom doi dau voi ke theo doi.', false),
(5, 3, 1, '5', 'Loi khai bat ngo', 'INT', 'DAY', 'TODO', 'Nhan chung tiet lo danh tinh ke chu muu.', true),
(6, 3, 2, '6', 'Mat na trong dem', 'EXT', 'NIGHT', 'TODO', 'Nam doi mat voi nguoi quen cu.', true),
(7, 4, 3, '1', 'Lenh goi khan cap', 'INT', 'DAY', 'DONE', 'Doi cuu ho chuan bi roi tram.', false),
(8, 4, 4, '2', 'Dau chan tren bun', 'EXT', 'DAY', 'IN_PROGRESS', 'Hung phat hien dau vet cua nguoi mat tich.', false),
(9, 5, 3, '3', 'Phong phau thuat tam', 'INT', 'DAY', 'TODO', 'Bac si Tuan xu ly ca chan thuong dau tien.', false),
(10, 5, 4, '4', 'Vuot doc sat lo', 'EXT', 'DAY', 'TODO', 'Doan cuu ho vuot qua con doc nguy hiem.', false),
(11, 6, 3, '5', 'Tin hieu tu ban lang', 'INT', 'DAY', 'TODO', 'Thao bat duoc lien lac bi dut quang.', false),
(12, 6, 4, '6', 'Binh minh sau mua', 'EXT', 'DAY', 'TODO', 'Nguoi dan duoc dua ra khoi vung nguy hiem.', false),
(13, 7, 5, '1', 'Ban demo dau tien', 'INT', 'DAY', 'DONE', 'Bao Ngoc thu am ca khuc chu de.', false),
(14, 7, 6, '2', 'Buoi dien tap', 'INT', 'NIGHT', 'DONE', 'Dang Khoa huong dan tong duyet tren san khau.', false),
(15, 8, 5, '3', 'Hop dong doc quyen', 'INT', 'DAY', 'DONE', 'Quang Huy de nghi mot thoa thuan mao hiem.', false),
(16, 8, 6, '4', 'Anh den san khau', 'INT', 'NIGHT', 'DONE', 'Bao Ngoc doi mat voi ap luc danh tieng.', false),
(17, 9, 5, '5', 'Dem mat ngu', 'INT', 'DAY', 'DONE', 'Dang Khoa viet lai phan cao trao.', false),
(18, 9, 6, '6', 'Concert bung no', 'INT', 'NIGHT', 'DONE', 'Dem dien khep lai hanh trinh ruc ro.', false),
(19, 10, 7, '1', 'Kich hoat co may', 'INT', 'NIGHT', 'DONE', 'Tri bat dau thu nghiem thoi gian.', false),
(20, 10, 8, '2', 'Cua hang bang dia', 'EXT', 'DAY', 'DONE', 'Tri dat chan den nam 1995.', false),
(21, 11, 7, '3', 'Nhat ky thoi gian', 'INT', 'NIGHT', 'DONE', 'Du lieu tuong lai bat dau bien doi.', false),
(22, 11, 8, '4', 'Gap lai Linh', 'EXT', 'DAY', 'IN_PROGRESS', 'Tri gap Linh tren con pho cu.', false),
(23, 12, 7, '5', 'Canh bao nghich ly', 'INT', 'NIGHT', 'IN_PROGRESS', 'Tro ly An phat hien su co vong lap.', false),
(24, 12, 8, '6', 'Chuyen xe cuoi ngay', 'EXT', 'DAY', 'TODO', 'Tri phai lua chon giua qua khu va hien tai.', false),
(25, 13, 9, '1', 'Kiem tra day neo', 'EXT', 'DAY', 'TODO', 'Son chuan bi cho chuyen ra khoi.', false),
(26, 13, 10, '2', 'Dong co bat thuong', 'INT', 'NIGHT', 'TODO', 'Kiet nghe thay am thanh la trong khoang may.', false),
(27, 14, 9, '3', 'Song lon dau tien', 'EXT', 'DAY', 'TODO', 'Con tau bat dau rung lac manh.', false),
(28, 14, 10, '4', 'Mat dien toan bo', 'INT', 'NIGHT', 'TODO', 'Hoa tieu Linh chuyen sang dieu huong thu cong.', false),
(29, 15, 9, '5', 'Tin hieu hai dang', 'EXT', 'DAY', 'TODO', 'Anh sang cuu ho xuat hien phia chan troi.', false),
(30, 15, 10, '6', 'Giu trai tim tau', 'INT', 'NIGHT', 'TODO', 'Kiet co gang khoi dong lai dong co.', false),
(31, 16, 11, '1', 'Net ve dau tien', 'INT', 'DAY', 'DONE', 'Hoang bat dau buc tranh mua thu.', false),
(32, 16, 12, '2', 'Duong mon suong som', 'EXT', 'DAY', 'DONE', 'Mai dan Hoang den doi thong vang.', false),
(33, 17, 11, '3', 'La thu chua gui', 'INT', 'DAY', 'IN_PROGRESS', 'Hoang tim thay la thu cu trong hop go.', false),
(34, 17, 12, '4', 'Cuoc hen bi lo', 'EXT', 'DAY', 'TODO', 'Mai tranh ne loi noi that.', false),
(35, 18, 11, '5', 'Mau sac cuoi cung', 'INT', 'DAY', 'TODO', 'Buc tranh gan hoan thanh.', false),
(36, 18, 12, '6', 'Vet sang dem thu', 'EXT', 'DAY', 'TODO', 'Hai nguoi gap lai duoi anh hoang hon.', false),
(37, 19, 13, '1', 'Ban do tien ao', 'INT', 'NIGHT', 'DONE', 'Khoa tim ra dong tien bat thuong.', false),
(38, 19, 14, '2', 'Doi dau trong mua', 'EXT', 'NIGHT', 'IN_PROGRESS', 'Nhi theo dau vi dien tu trong hem toi.', false),
(39, 20, 13, '3', 'May chu bi khoa', 'INT', 'NIGHT', 'IN_PROGRESS', 'He thong an ninh bi tan cong.', false),
(40, 20, 14, '4', 'Giao dich luc 2 gio', 'EXT', 'NIGHT', 'TODO', 'Zero sap xep cuoc giao dich ngam.', false),
(41, 21, 13, '5', 'Noi gian', 'INT', 'NIGHT', 'TODO', 'Khoa nghi ngo mot dong doi.', false),
(42, 21, 14, '6', 'Mat na Zero', 'EXT', 'NIGHT', 'TODO', 'Ke chu muu lo dien giua man mua.', false),
(43, 22, 15, '1', 'Chuyen tau tre', 'INT', 'DAY', 'DONE', 'An tro ve nha ga cu sau chien tranh.', false),
(44, 22, 16, '2', 'Cay cau dong bang', 'EXT', 'NIGHT', 'DONE', 'Hoa dung cho ben cau sat.', false),
(45, 23, 15, '3', 'Buc thu trong vali', 'INT', 'DAY', 'DONE', 'Ong bao ve giao lai buc thu cu.', false),
(46, 23, 16, '4', 'Tieng coi tau dem', 'EXT', 'NIGHT', 'DONE', 'Qua khu hien ve trong tieng coi tau.', false),
(47, 24, 15, '5', 'Phong cho vang', 'INT', 'DAY', 'IN_PROGRESS', 'An doc loi hua da bo lo.', false),
(48, 24, 16, '6', 'Tram cuoi mua dong', 'EXT', 'NIGHT', 'TODO', 'Hoa quyet dinh len chuyen tau cuoi.', false),
(49, 25, 17, '1', 'Buoi mo phong dau tien', 'INT', 'DAY', 'TODO', 'Lan trien khai giao an huan luyen.', false),
(50, 25, 18, '2', 'Rover qua doi cat', 'EXT', 'DAY', 'TODO', 'Minh dieu khien rover vuot dia hinh do.', false),
(51, 26, 17, '3', 'Canh bao oxy', 'INT', 'DAY', 'TODO', 'Chi so oxy trong khoang lai tut nhanh.', false),
(52, 26, 18, '4', 'Bao cat mo phong', 'EXT', 'DAY', 'TODO', 'Phi hanh doan mat lien lac voi trung tam.', false),
(53, 27, 17, '5', 'Lenh phong thu nghiem', 'INT', 'DAY', 'TODO', 'Lan phai bao cao hoi dong.', false),
(54, 27, 18, '6', 'Binh minh Sao Hoa', 'EXT', 'DAY', 'TODO', 'Minh nhin thay thanh cong dau tien.', false),
(55, 28, 19, '1', 'Ngay tro ve', 'INT', 'DAY', 'DONE', 'Minh ve nha sau nhieu nam xa cach.', false),
(56, 28, 20, '2', 'Thanh pho len den', 'EXT', 'NIGHT', 'DONE', 'Ba Hanh cho con tren san thuong.', false),
(57, 29, 19, '3', 'Chiec hop cu', 'INT', 'DAY', 'DONE', 'Gia dinh tim lai nhung ky vat cu.', false),
(58, 29, 20, '4', 'Loi xin loi muon', 'EXT', 'NIGHT', 'DONE', 'Minh noi loi xin loi voi me.', false),
(59, 30, 19, '5', 'Bua com tat nien', 'INT', 'DAY', 'DONE', 'Moi nguoi cung quay lai ban an.', false),
(60, 30, 20, '6', 'Phap hoa sau mai nha', 'EXT', 'NIGHT', 'DONE', 'Gia dinh don nam moi trong yen binh.', false);

WITH scene_project AS (
    SELECT s."Id" AS scene_id,
           a."ProjectId" AS project_id,
           ((s."Id" - 1) % 6) + 1 AS scene_order
    FROM "Scenes" s
    JOIN "Acts" a ON a."Id" = s."ActId"
),
character_rank AS (
    SELECT c."Id" AS character_id,
           c."ProjectId" AS project_id,
           ROW_NUMBER() OVER (PARTITION BY c."ProjectId" ORDER BY c."Id") AS rn,
           COUNT(*) OVER (PARTITION BY c."ProjectId") AS character_count
    FROM "Characters" c
),
links AS (
    SELECT sp.scene_id,
           sp.project_id,
           ((sp.scene_order - 1) % cr.character_count) + 1 AS rn
    FROM scene_project sp
    JOIN (SELECT DISTINCT project_id, character_count FROM character_rank) cr ON cr.project_id = sp.project_id
    UNION
    SELECT sp.scene_id,
           sp.project_id,
           (sp.scene_order % cr.character_count) + 1 AS rn
    FROM scene_project sp
    JOIN (SELECT DISTINCT project_id, character_count FROM character_rank) cr ON cr.project_id = sp.project_id
    UNION
    SELECT sp.scene_id,
           sp.project_id,
           3 AS rn
    FROM scene_project sp
    JOIN (SELECT DISTINCT project_id, character_count FROM character_rank) cr ON cr.project_id = sp.project_id
    WHERE cr.character_count > 2 AND sp.scene_order IN (1, 4)
)
INSERT INTO "SceneCharacters" ("SceneId", "CharacterId")
SELECT links.scene_id, character_rank.character_id
FROM links
JOIN character_rank
  ON character_rank.project_id = links.project_id
 AND character_rank.rn = links.rn
ORDER BY links.scene_id, character_rank.character_id;

INSERT INTO "Notifications" ("Id", "UserId", "ProjectId", "ProjectTitle", "ActId", "SceneId", "Title", "Body", "Timestamp", "IsRead", "ActionType") VALUES
(1, 1, 1, 'Dem Dau Tien', 2, 4, 'Cap nhat canh quay', 'Canh truy duoi tren cang da chuyen sang dang viet.', '2026-07-21 08:00:00', false, 'STATUS_CHANGE'),
(2, 1, 3, 'Hao Quang Ruc Ro', 9, 18, 'Du an hoan tat', 'Concert bung no da duoc danh dau hoan tat.', '2026-07-21 08:15:00', true, 'STATUS_CHANGE'),
(3, 1, 7, 'Thanh Pho Khong Ngu', 20, 39, 'Them phan canh', 'May chu bi khoa da duoc them vao storyboard.', '2026-07-21 08:30:00', false, 'CREATE'),
(4, 1, 9, 'Duong Den Sao Hoa', 25, 49, 'Can chot lich quay', 'Buoi mo phong dau tien dang cho lich san xuat.', '2026-07-21 08:45:00', false, 'UPDATE'),
(5, 1, null, 'Thong bao chung', null, null, 'Seed demo moi', 'Neon da duoc lam moi voi bo du lieu demo day du.', '2026-07-21 09:00:00', false, 'CREATE'),
(6, 1, 10, 'Nhung Ngay Khong Ten', 30, 60, 'Khoa du an', 'Du an da san sang de demo man hinh completed.', '2026-07-21 09:15:00', true, 'UPDATE'),
(7, 2, 1, 'Dem Dau Tien', 2, 4, 'Cap nhat canh quay', 'Canh truy duoi tren cang da chuyen sang dang viet.', '2026-07-21 08:00:00', false, 'STATUS_CHANGE'),
(8, 2, 3, 'Hao Quang Ruc Ro', 9, 18, 'Du an hoan tat', 'Concert bung no da duoc danh dau hoan tat.', '2026-07-21 08:15:00', true, 'STATUS_CHANGE'),
(9, 2, 7, 'Thanh Pho Khong Ngu', 20, 39, 'Them phan canh', 'May chu bi khoa da duoc them vao storyboard.', '2026-07-21 08:30:00', false, 'CREATE'),
(10, 2, 9, 'Duong Den Sao Hoa', 25, 49, 'Can chot lich quay', 'Buoi mo phong dau tien dang cho lich san xuat.', '2026-07-21 08:45:00', false, 'UPDATE'),
(11, 2, null, 'Thong bao chung', null, null, 'Seed demo moi', 'Neon da duoc lam moi voi bo du lieu demo day du.', '2026-07-21 09:00:00', false, 'CREATE'),
(12, 2, 10, 'Nhung Ngay Khong Ten', 30, 60, 'Khoa du an', 'Du an da san sang de demo man hinh completed.', '2026-07-21 09:15:00', true, 'UPDATE');

SELECT setval(pg_get_serial_sequence('"Users"', 'Id'), COALESCE((SELECT MAX("Id") FROM "Users"), 1), true);
SELECT setval(pg_get_serial_sequence('"Projects"', 'Id'), COALESCE((SELECT MAX("Id") FROM "Projects"), 1), true);
SELECT setval(pg_get_serial_sequence('"Acts"', 'Id'), COALESCE((SELECT MAX("Id") FROM "Acts"), 1), true);
SELECT setval(pg_get_serial_sequence('"Locations"', 'Id'), COALESCE((SELECT MAX("Id") FROM "Locations"), 1), true);
SELECT setval(pg_get_serial_sequence('"Characters"', 'Id'), COALESCE((SELECT MAX("Id") FROM "Characters"), 1), true);
SELECT setval(pg_get_serial_sequence('"Scenes"', 'Id'), COALESCE((SELECT MAX("Id") FROM "Scenes"), 1), true);
SELECT setval(pg_get_serial_sequence('"Notifications"', 'Id'), COALESCE((SELECT MAX("Id") FROM "Notifications"), 1), true);
""");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            throw new NotSupportedException("ResetDemoDataForShowcase is destructive and cannot be rolled back automatically.");
        }
    }
}
