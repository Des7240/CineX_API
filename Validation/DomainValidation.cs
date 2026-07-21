using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using CineX_API.Models;

namespace CineX_API.Validation;

/// <summary>
/// Validation rules shared by the OData endpoints.  Client validation is only
/// a convenience; these rules are the server-side source of truth.
/// </summary>
public static class DomainValidation
{
    public static readonly IReadOnlySet<string> ProjectStatuses =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        { "PLANNING", "SHOOTING", "POST_PRODUCTION", "COMPLETED" };

    public static readonly IReadOnlySet<string> ActStatuses =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        { "WAITING", "IN_PROGRESS", "DONE" };

    public static readonly IReadOnlySet<string> SceneStatuses =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        { "TODO", "IN_PROGRESS", "DONE" };

    public static readonly IReadOnlySet<string> Roles =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        { "MAIN", "SUPPORT", "CROWD" };

    public static readonly IReadOnlySet<string> CastingStatuses =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        { "PENDING", "APPROVED" };

    public static readonly IReadOnlySet<string> Settings =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "INT", "EXT" };

    public static readonly IReadOnlySet<string> Times =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DAY", "NIGHT" };

    private static readonly Regex SceneNumberPattern =
        new("^[0-9]{1,4}[A-Z]?$", RegexOptions.CultureInvariant);

    public static string? Normalize(string? value)
    {
        if (value is null) return null;
        var normalized = value.Normalize(NormalizationForm.FormC)
            .Replace("\r\n", "\n", StringComparison.Ordinal)
            .Replace('\r', '\n');
        return string.Join(' ', normalized.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)).Trim();
    }

    public static string? Required(string? value, string field, int maxLength, bool required = true)
    {
        var normalized = Normalize(value);
        if (required && string.IsNullOrWhiteSpace(normalized)) return $"{field} không được để trống.";
        if (normalized is not null && normalized.Length > maxLength) return $"{field} không được vượt quá {maxLength} ký tự.";
        if (normalized is not null && normalized.Any(char.IsControl)) return $"{field} chứa ký tự không hợp lệ.";
        return null;
    }

    public static List<string> Project(Project p)
    {
        var errors = new List<string>();
        Add(errors, Required(p.Title, "Tên dự án", 200));
        Add(errors, Required(p.Director, "Đạo diễn", 200));
        Add(errors, Required(p.Description, "Mô tả dự án", 5000));
        Add(errors, Required(p.Genre, "Thể loại", 100));
        Enum(errors, p.Status, ProjectStatuses, "Trạng thái dự án");
        if (p.StartDate is null) errors.Add("Ngày bắt đầu không được để trống.");
        if (p.EndDate is null) errors.Add("Ngày kết thúc không được để trống.");
        if (p.StartDate is not null && p.EndDate is not null && p.EndDate < p.StartDate)
            errors.Add("Ngày kết thúc phải sau hoặc bằng ngày bắt đầu.");
        if (p.Progress is < 0 or > 1 || double.IsNaN(p.Progress) || double.IsInfinity(p.Progress))
            errors.Add("Tiến độ phải nằm trong khoảng từ 0 đến 1.");
        if (p.CrewCount is < 0 or > 100000) errors.Add("Số thành viên phải nằm trong khoảng 0 đến 100000.");
        Add(errors, WebUrl(p.PosterUrl, "URL poster"));
        return errors;
    }

    public static List<string> Act(Act a)
    {
        var errors = new List<string>();
        if (a.ProjectId <= 0) errors.Add("ProjectId không hợp lệ.");
        if (a.SequenceOrder <= 0) errors.Add("Thứ tự hồi phải là số nguyên dương.");
        Add(errors, Required(a.Title, "Tên hồi", 200));
        Add(errors, Required(a.Summary, "Tóm tắt hồi", 5000, required: false));
        Enum(errors, a.Status, ActStatuses, "Trạng thái hồi");
        return errors;
    }

    public static List<string> Scene(Scene s)
    {
        var errors = new List<string>();
        if (s.ActId <= 0) errors.Add("ActId không hợp lệ.");
        if (s.LocationId is not > 0) errors.Add("LocationId là bắt buộc.");
        if (string.IsNullOrWhiteSpace(s.SceneNumber) || !SceneNumberPattern.IsMatch(s.SceneNumber.Trim().ToUpperInvariant()))
            errors.Add("Số cảnh phải có dạng 1, 12 hoặc 12A.");
        Add(errors, Required(s.Title, "Tiêu đề cảnh", 200));
        Add(errors, Required(s.Summary, "Tóm tắt hành động", 5000));
        Enum(errors, s.Setting, Settings, "Setting");
        Enum(errors, s.Time, Times, "Thời gian");
        Enum(errors, s.Status, SceneStatuses, "Trạng thái cảnh");
        return errors;
    }

    public static List<string> Character(Character c, bool requireProject = true)
    {
        var errors = new List<string>();
        if (requireProject && c.ProjectId is not > 0) errors.Add("ProjectId là bắt buộc.");
        Add(errors, Required(c.Name, "Tên nhân vật", 200));
        Add(errors, Required(c.ActorName, "Diễn viên", 200));
        Add(errors, Required(c.Description, "Mô tả nhân vật", 5000));
        Enum(errors, c.Role, Roles, "Vai trò");
        Enum(errors, c.CastingStatus, CastingStatuses, "Trạng thái casting", required: false);
        Add(errors, WebUrl(c.ImageUrl, "URL ảnh nhân vật"));
        return errors;
    }

    public static List<string> Location(Location l, bool requireProject = true)
    {
        var errors = new List<string>();
        if (requireProject && l.ProjectId is not > 0) errors.Add("ProjectId là bắt buộc.");
        Add(errors, Required(l.Name, "Tên bối cảnh", 200));
        Add(errors, Required(l.Notes, "Ghi chú bối cảnh", 5000));
        Enum(errors, l.Setting, Settings, "Setting");
        Enum(errors, l.Time, Times, "Thời gian");
        return errors;
    }

    private static string? WebUrl(string? value, string field)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        if (value.Length > 2048) return $"{field} quá dài.";
        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            return $"{field} phải là URL HTTP/HTTPS hợp lệ.";
        }
        return null;
    }
    private static void Enum(List<string> errors, string? value, IReadOnlySet<string> allowed, string field, bool required = true)
    {
        var normalized = Normalize(value)?.ToUpperInvariant();
        if (string.IsNullOrEmpty(normalized))
        {
            if (required) errors.Add($"{field} không được để trống.");
            return;
        }
        if (!allowed.Contains(normalized)) errors.Add($"{field} có giá trị không hợp lệ.");
    }

    private static void Add(List<string> errors, string? error)
    {
        if (error is not null) errors.Add(error);
    }
}
