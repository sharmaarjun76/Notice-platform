using System.ComponentModel.DataAnnotations.Schema;

namespace NoticePlatform.Models;

public class Role { public int RoleId { get; set; } public string RoleName { get; set; } = ""; }

public class User
{
    public int UserId { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string? CompanyName { get; set; }
    public int RoleId { get; set; }
    public Role? Role { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedDate { get; set; } = DateTime.Now;
}

public class Notice
{
    public int NoticeId { get; set; }
    public string ReferenceNumber { get; set; } = "";
    public string Title { get; set; } = "";
    public string? DeviceName { get; set; }
    public string? Manufacturer { get; set; }
    public string? NoticeType { get; set; }
    public string? RiskLevel { get; set; }
    public string? Description { get; set; }
    public string? ActionRequired { get; set; }
    public string? Country { get; set; }
    [Column(TypeName = "date")] public DateTime? DateIssued { get; set; }
    public string? SourceUrl { get; set; }
}

public class RiskReview
{
    public int ReviewId { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public int CreatedBy { get; set; }
    public User? Creator { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public DateTime UpdatedDate { get; set; } = DateTime.Now;
    public List<ReviewNotice> ReviewNotices { get; set; } = new();
    public List<ReviewShare> Shares { get; set; } = new();
}

public class ReviewNotice
{
    public int ReviewId { get; set; }
    public int NoticeId { get; set; }
    public DateTime AddedDate { get; set; } = DateTime.Now;
    public string? Relevance { get; set; }
    public string? Finding { get; set; }
    public RiskReview? RiskReview { get; set; }
    public Notice? Notice { get; set; }
    public List<Comment> Comments { get; set; } = new();
}

public class ReviewShare
{
    public int ShareId { get; set; }
    public int ReviewId { get; set; }
    public int CustomerUserId { get; set; }
    public int SharedBy { get; set; }
    public DateTime SharedDate { get; set; } = DateTime.Now;
    public RiskReview? RiskReview { get; set; }
    public User? Customer { get; set; }
}

public class Comment
{
    public int CommentId { get; set; }
    public int ReviewId { get; set; }
    public int NoticeId { get; set; }
    public int UserId { get; set; }
    public string CommentText { get; set; } = "";
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public User? User { get; set; }
    public ReviewNotice? ReviewNotice { get; set; }
}