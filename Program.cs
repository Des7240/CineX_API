using CineX_API.Data;
using CineX_API.Models;
using CineX_API.Services;
using DotNetEnv;
using Microsoft.AspNetCore.OData;
using Microsoft.EntityFrameworkCore;
using Microsoft.OData.ModelBuilder;
using Scalar.AspNetCore;

// Kích hoạt tính năng hỗ trợ DateTime (Local/Unspecified) trên PostgreSQL
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

// 1. Load biến môi trường từ file .env
Env.Load();

// 2. Cấu hình DbContext (PostgreSQL Neon)
var connectionString = Environment.GetEnvironmentVariable("DATABASE_URL") ?? builder.Configuration.GetConnectionString("DefaultConnection");

// Xử lý chuỗi kết nối dạng URI (postgres://...) để tương thích hoàn hảo với EF Core / Npgsql
if (!string.IsNullOrEmpty(connectionString) && connectionString.StartsWith("postgres://"))
{
    var uri = new Uri(connectionString);
    var userInfo = uri.UserInfo.Split(':');
    connectionString = $"Host={uri.Host};Port={(uri.Port > 0 ? uri.Port : 5432)};Database={uri.LocalPath.TrimStart('/')};Username={userInfo[0]};Password={userInfo[1]};SslMode=Require;Trust Server Certificate=true;";
}

builder.Services.AddDbContext<CineXDbContext>(options =>
    options.UseNpgsql(connectionString, npgsqlOptions =>
        npgsqlOptions.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(10),
            errorCodesToAdd: null)));

// 3. Đăng ký Services
// AmazonS3Client is thread-safe; reuse its HTTP connection pool across requests.
builder.Services.AddSingleton<IR2StorageService, R2StorageService>();

// 3.5. Cấu hình JWT Authentication
var secretKey = Environment.GetEnvironmentVariable("JWT_SECRET_KEY") ?? "SuperSecretKeyForCineXProjectNeedToBeLongEnough2026!";
var key = System.Text.Encoding.UTF8.GetBytes(secretKey);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = Environment.GetEnvironmentVariable("JWT_ISSUER") ?? "CineX_Issuer",
        ValidAudience = Environment.GetEnvironmentVariable("JWT_AUDIENCE") ?? "CineX_Audience",
        IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(key)
    };
});

// 4. Cấu hình OData
var modelBuilder = new ODataConventionModelBuilder();
modelBuilder.EntitySet<Project>("Projects");
modelBuilder.EntitySet<Act>("Acts");
modelBuilder.EntitySet<Location>("Locations");
modelBuilder.EntitySet<Character>("Characters");
modelBuilder.EntitySet<Scene>("Scenes");
modelBuilder.EntitySet<Notification>("Notifications");
var sceneCharacterBuilder = modelBuilder.EntitySet<SceneCharacter>("SceneCharacters");
sceneCharacterBuilder.EntityType.HasKey(sc => sc.SceneId);
sceneCharacterBuilder.EntityType.HasKey(sc => sc.CharacterId);
builder.Services.AddControllers()
    .AddOData(options => options
        .Select()
        .Filter()
        .OrderBy()
        .Expand()
        .Count()
        .SetMaxTop(100)
        .AddRouteComponents("odata", modelBuilder.GetEdmModel()));

// Cấu hình OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

// Thêm CORS để cho phép client gọi API
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        corsBuilder =>
        {
            corsBuilder.AllowAnyOrigin()
                       .AllowAnyMethod()
                       .AllowAnyHeader();
        });
});

var app = builder.Build();

// --- TỰ ĐỘNG APPLY MIGRATIONS KHI KHỞI ĐỘNG (Quan trọng khi deploy Render) ---
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<CineXDbContext>();
        context.Database.Migrate();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Migration Error: {ex.Message}");
        throw;
    }
}

// Configure the HTTP request pipeline.
// Đã tắt if (app.Environment.IsDevelopment()) để cho phép xem tài liệu API trên Render (Production)
app.MapOpenApi();
app.MapScalarApiReference(options => {
    options.WithTitle("CineX API Documentation");
});

// app.UseHttpsRedirection(); // Tắt chuyển hướng HTTPS ở local để tránh lỗi chứng chỉ SSL tự ký (Self-signed certificate) trên trình duyệt Web

// Kích hoạt CORS
app.UseCors("AllowAll");

// Kích hoạt Authentication & Authorization
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
