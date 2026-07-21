using CineX_API.Data;
using CineX_API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Deltas;
using Microsoft.AspNetCore.OData.Formatter;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace CineX_API.Controllers;

[Authorize]
public class NotificationsController : ODataController
{
    private readonly CineXDbContext _context;

    public NotificationsController(CineXDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Lấy userId từ JWT token đang đăng nhập
    /// </summary>
    private int GetCurrentUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier);
        return claim != null ? int.Parse(claim.Value) : 0;
    }

    /// <summary>
    /// Lấy danh sách thông báo CHỈ của người dùng đang đăng nhập
    /// </summary>
    [EnableQuery]
    public IActionResult Get()
    {
        var userId = GetCurrentUserId();
        return Ok(_context.Notifications.Where(n => n.UserId == userId));
    }

    [EnableQuery]
    public IActionResult Get([FromODataUri] int key)
    {
        var userId = GetCurrentUserId();
        var notification = _context.Notifications.FirstOrDefault(n => n.Id == key && n.UserId == userId);
        if (notification == null) return NotFound();
        return Ok(notification);
    }

    /// <summary>
    /// Tạo thông báo mới — tự động fan-out (nhân bản) cho TẤT CẢ người dùng trong hệ thống
    /// </summary>
    public async Task<IActionResult> Post([FromBody] Notification notification)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        // Ensure Timestamp is set correctly
        if (notification.Timestamp == default)
        {
            notification.Timestamp = DateTime.UtcNow;
        }

        // Fan-out: tạo bản sao thông báo cho mỗi user trong hệ thống
        var allUsers = await _context.Users.Select(u => u.Id).ToListAsync();

        var notifications = new List<Notification>();
        foreach (var uid in allUsers)
        {
            notifications.Add(new Notification
            {
                UserId = uid,
                ProjectId = notification.ProjectId,
                ProjectTitle = notification.ProjectTitle,
                ActId = notification.ActId,
                SceneId = notification.SceneId,
                Title = notification.Title,
                Body = notification.Body,
                Timestamp = notification.Timestamp,
                IsRead = false,
                ActionType = notification.ActionType,
            });
        }

        _context.Notifications.AddRange(notifications);
        await _context.SaveChangesAsync();

        // Trả về bản ghi thuộc về user đang gọi API
        var currentUserId = GetCurrentUserId();
        var mine = notifications.FirstOrDefault(n => n.UserId == currentUserId) ?? notifications.First();
        return Created(mine);
    }

    /// <summary>
    /// Đánh dấu đã đọc 1 thông báo — chỉ cho phép thao tác trên thông báo của chính mình
    /// </summary>
    public async Task<IActionResult> Patch([FromODataUri] int key, [FromBody] Delta<Notification> delta)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var userId = GetCurrentUserId();
        var notification = await _context.Notifications.FirstOrDefaultAsync(n => n.Id == key && n.UserId == userId);
        if (notification == null) return NotFound();

        delta.Patch(notification);
        await _context.SaveChangesAsync();

        return Updated(notification);
    }

    public async Task<IActionResult> Delete([FromODataUri] int key)
    {
        var userId = GetCurrentUserId();
        var notification = await _context.Notifications.FirstOrDefaultAsync(n => n.Id == key && n.UserId == userId);
        if (notification == null) return NotFound();

        _context.Notifications.Remove(notification);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Đánh dấu đọc TẤT CẢ thông báo — chỉ của user đang đăng nhập
    /// </summary>
    [HttpPost("api/Notifications/MarkAllAsRead")]
    public async Task<IActionResult> MarkAllAsRead()
    {
        var userId = GetCurrentUserId();
        var unread = await _context.Notifications.Where(n => n.UserId == userId && !n.IsRead).ToListAsync();
        foreach (var item in unread)
        {
            item.IsRead = true;
        }
        await _context.SaveChangesAsync();
        return Ok(new { Message = "Đã đánh dấu đọc tất cả thông báo" });
    }

    /// <summary>
    /// Đánh dấu đọc thông báo theo dự án — chỉ của user đang đăng nhập
    /// </summary>
    [HttpPost("api/Notifications/MarkProjectAsRead/{projectId}")]
    public async Task<IActionResult> MarkProjectAsRead(int projectId)
    {
        var userId = GetCurrentUserId();
        var unread = await _context.Notifications.Where(n => n.UserId == userId && n.ProjectId == projectId && !n.IsRead).ToListAsync();
        foreach (var item in unread)
        {
            item.IsRead = true;
        }
        await _context.SaveChangesAsync();
        return Ok(new { Message = $"Đã đánh dấu đọc toàn bộ thông báo của dự án #{projectId}" });
    }
}
