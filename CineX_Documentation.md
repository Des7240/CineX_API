# TÀI LIỆU HƯỚNG DẪN SỬ DỤNG VÀ TÍCH HỢP CINEX API

## 1. TỔNG QUAN CÔNG NGHỆ (TECH STACK)
- **Framework**: .NET 9.0 (ASP.NET Core Web API)
- **Database**: PostgreSQL (Được host trên Neon.tech)
- **ORM**: Entity Framework Core 9
- **Kiến trúc API**: RESTful API kết hợp OData v4 (Cho phép linh hoạt $filter, $select, $expand)
- **Lưu trữ file**: Cloudflare R2 (S3-Compatible) thông qua AWSSDK.S3
- **Tài liệu API (UI)**: Scalar (Phiên bản mới thay thế Swagger trên .NET 9)
- **Môi trường**: Quản lý bằng biến môi trường (File `.env` trên local, Environment Variables trên server Render).

---

## 2. DANH SÁCH ENDPOINT API (ENDPOINT LIST)
*Base URL trên môi trường Production:* `https://cinex-api.onrender.com`

### 2.1. Quản lý Dự án (Projects)
- `GET /odata/Projects`: Lấy danh sách dự án.
- `POST /odata/Projects`: Tạo mới một dự án.
- `GET /odata/Projects?$expand=Acts`: Lấy dự án kèm theo danh sách các hồi (Acts).

### 2.2. Quản lý Hồi (Acts)
- `GET /odata/Acts`: Lấy danh sách hồi.
- `POST /odata/Acts`: Thêm mới hồi vào kịch bản.

### 2.3. Quản lý Phân cảnh (Scenes)
- `GET /odata/Scenes`: Lấy tất cả phân cảnh.
- `POST /odata/Scenes`: Tạo phân cảnh mới.
- `GET /odata/Scenes?$expand=Location,SceneCharacters($expand=Character)`: Lấy dữ liệu đầy đủ của phân cảnh (Bao gồm chi tiết bối cảnh và danh sách nhân vật). Rất thích hợp để hiển thị trên màn hình Dashboard.

### 2.4. Quản lý Nhân vật (Characters)
- `GET /odata/Characters`: Lấy danh sách nhân vật.
- `POST /odata/Characters`: Tạo mới nhân vật.

### 2.5. Quản lý Bối cảnh (Locations)
- `GET /odata/Locations`: Lấy danh sách bối cảnh.
- `POST /odata/Locations`: Tạo mới bối cảnh.

### 2.6. Upload File (Hình ảnh Poster/Avatar)

Tất cả endpoint upload yêu cầu `Authorization: Bearer <token>`. Chỉ nhận JPEG, PNG hoặc WebP, tối đa **5 MB**.

Luồng khuyến nghị (frontend upload trực tiếp tới R2):

1. `POST /api/FileUpload/presign` với JSON:

   ```json
   {
     "fileName": "poster.jpg",
     "contentType": "image/jpeg",
     "fileSize": 245760,
     "prefix": "poster"
   }
   ```

2. API trả `uploadUrl`, `publicUrl`, `objectKey`, `expiresAt`. `uploadUrl` hết hạn sau 10 phút.
3. Frontend `PUT` binary stream trực tiếp tới `uploadUrl`, với `Content-Type` đúng bằng giá trị đã presign.
4. Khi PUT thành công, lưu `publicUrl` vào `PosterUrl` hoặc `ImagePath` của entity.

Endpoint fallback `POST /api/FileUpload/upload` vẫn được giữ cho client cũ:

- Body `multipart/form-data`: `file` và `prefix`.
- Backend stream `IFormFile` lên R2, không copy toàn bộ sang `MemoryStream`.
- Timeout backend: presign 15 giây, upload fallback 60 giây.

### 2.6.1. CORS bắt buộc trên Cloudflare R2 (đối với Flutter Web)

Trong R2 Bucket → Settings → CORS policy, cấu hình origin frontend thực tế:

```json
[
  {
    "AllowedOrigins": ["http://localhost:3000", "https://your-frontend.example"],
    "AllowedMethods": ["PUT"],
    "AllowedHeaders": ["Content-Type"],
    "ExposeHeaders": ["ETag"],
    "MaxAgeSeconds": 3600
  }
]
```

Không dùng `*` cho production nếu đã biết domain frontend. Native Android/iOS không bị browser CORS, nhưng vẫn phải gửi đúng `Content-Type` để chữ ký hợp lệ.

Các biến môi trường bắt buộc: `R2_ACCESS_KEY`, `R2_SECRET_KEY`, `R2_ENDPOINT_URL`, `R2_BUCKET_NAME`, `R2_PUBLIC_URL`. `R2_PUBLIC_URL` phải là public/custom domain dùng để hiển thị ảnh; không được đặt bằng S3 API endpoint.

### 2.7. Production Plan (giai đoạn 1)

Production Planner dùng một aggregate `ProductionPlan` cho mỗi Project. PostgreSQL
là nguồn dữ liệu chuẩn; FE lưu bản sao trong SQLite để đọc offline.

- `GET /api/projects/{projectId}/production-plan`: user đã xác thực được đọc.
- `PUT /api/projects/{projectId}/production-plan`: chỉ role `PRODUCER` được ghi.
- Payload gồm `locationDates` (LocationId → `yyyy-MM-dd`), `sceneStatuses`
  (SceneId → `TODO`/`IN_PROGRESS`/`DONE`) và `version`.
- Backend kiểm tra quan hệ cùng Project, ngày, status và trả HTTP 409 nếu version
  của thiết bị đã cũ.
- FE chỉ cập nhật SQLite sau khi PUT thành công. `SharedPreferences` chỉ được
  dùng một lần để nhập dữ liệu production cũ trên thiết bị Producer.

Ví dụ payload cập nhật:

```json
{
  "locationDates": { "12": "2026-08-01" },
  "sceneStatuses": { "101": "DONE" },
  "version": 2
}
```
### 2.7. Cập nhật và Xóa dữ liệu (Update & Delete)
Hệ thống **đã hỗ trợ đầy đủ** việc cập nhật và xóa cho tất cả các bảng (Projects, Acts, Scenes, Characters, Locations) thông qua các method tiêu chuẩn của OData. Cấu trúc dùng chung cho mọi bảng như sau:
- **Cập nhật (PATCH)**: `PATCH /odata/TênBảng(ID)`
  - *Ví dụ*: `PATCH /odata/Projects(1)`
  - *Cách dùng*: Gửi JSON body chứa **chỉ những trường bạn muốn thay đổi**. Hệ thống sẽ tự động map và update. (VD: `{"Title": "Tên phim mới"}`).
- **Xoá (DELETE)**: `DELETE /odata/TênBảng(ID)`
  - *Ví dụ*: `DELETE /odata/Projects(1)`
  - *Lưu ý*: Hệ thống đã cài đặt cơ chế **Cascade Delete**. Nghĩa là nếu bạn xoá 1 Project, tất cả các Act và Scene thuộc Project đó sẽ tự động bị xoá sạch sẽ khỏi database!

---

## 3. CÁCH KIỂM TRA (HOW TO TEST)

### Cách 1: Sử dụng giao diện tài liệu trực quan (Scalar)
- Mở trình duyệt và truy cập: `https://cinex-api.onrender.com/scalar/v1`
- Giao diện này cung cấp danh sách toàn bộ Endpoints. Bạn có thể bấm vào từng endpoint và chọn "Test Request" để điền body và gửi lệnh trực tiếp trên trình duyệt.

### Cách 2: Sử dụng Postman (Khuyên dùng)
Tôi đã cung cấp sẵn file `CineX_Postman_Collection.json`.
1. Mở ứng dụng Postman.
2. Bấm nút **Import** góc trên bên trái, kéo file JSON trên thả vào.
3. Một thư mục "CineX API (Production)" sẽ xuất hiện chứa sẵn toàn bộ các mẫu Request.
4. Bạn chỉ cần mở Request, chỉnh sửa tham số trong thẻ **Body** (nếu cần) và bấm **Send**. (Đối với API Upload File, hãy qua thẻ Body -> form-data -> chọn file từ máy tính).

---

## 4. HƯỚNG DẪN CHO FRONTEND
Các endpoint nghiệp vụ và upload yêu cầu JWT qua header `Authorization: Bearer <token>`; chỉ endpoint đăng nhập/đăng ký là public.
- Khi lấy danh sách bảng, dùng HTTP GET.
- Để gửi dữ liệu JSON (Tạo mới), dùng HTTP POST kèm Header `Content-Type: application/json`.
- Khi cần lấy thông tin chi tiết nối bảng (Ví dụ lấy Scene kèm Location), hãy tận dụng sức mạnh của OData bằng cách thêm parameter `?$expand=TênBảng` vào cuối URL. Điều này giúp bạn giảm thiểu số lần phải gọi API xuống chỉ còn 1 lần duy nhất!
