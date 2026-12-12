using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NoticePlatform.Data;
using NoticePlatform.Models;

namespace NoticePlatform.Controllers;

[Authorize]
public class ReviewsController : Controller
{
    private readonly AppDbContext _db;
    public ReviewsController(AppDbContext db) => _db = db;

    int Uid => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    bool IsEmp => User.IsInRole("Employee");
    bool CanAccess(RiskReview r) => IsEmp ? r.CreatedBy == Uid : r.Shares.Any(s => s.CustomerUserId == Uid);

    IQueryable<RiskReview> FullReview() => _db.RiskReviews
        .Include(x => x.Creator).Include(x => x.Shares).ThenInclude(s => s.Customer)
        .Include(x => x.ReviewNotices).ThenInclude(rn => rn.Notice)
        .Include(x => x.ReviewNotices).ThenInclude(rn => rn.Comments).ThenInclude(c => c.User);

    public async Task<IActionResult> Index()
    {
        var q = _db.RiskReviews.Include(r => r.Creator).AsQueryable();
        q = IsEmp ? q.Where(r => r.CreatedBy == Uid)
                  : q.Where(r => r.Shares.Any(s => s.CustomerUserId == Uid));
        return View(await q.OrderByDescending(r => r.UpdatedDate).ToListAsync());
    }

    [Authorize(Roles = "Employee")] public IActionResult Create() => View();

    [HttpPost, Authorize(Roles = "Employee")]
    public async Task<IActionResult> Create(string title, string? description)
    {
        var r = new RiskReview
        {
            Title = title,
            Description = description,
            CreatedBy = Uid,
            CreatedDate = DateTime.Now,
            UpdatedDate = DateTime.Now
        };
        _db.RiskReviews.Add(r);
        await _db.SaveChangesAsync();
        return RedirectToAction("Details", new { id = r.ReviewId });
    }

    public async Task<IActionResult> Details(int id)
    {
        var r = await FullReview().FirstOrDefaultAsync(x => x.ReviewId == id);
        if (r == null) return NotFound();
        if (!CanAccess(r)) return Forbid();
        if (IsEmp)
            ViewBag.Customers = await _db.Users.Include(u => u.Role)
                .Where(u => u.Role!.RoleName == "Customer" && u.IsActive).ToListAsync();
        return View(r);
    }

    [Authorize(Roles = "Employee")]
    public async Task<IActionResult> Report(int id)
    {
        var r = await FullReview().FirstOrDefaultAsync(x => x.ReviewId == id && x.CreatedBy == Uid);
        return r == null ? NotFound() : View(r);
    }

    [HttpPost, Authorize(Roles = "Employee")]
    public async Task<IActionResult> AddNotice(int reviewId, int noticeId)
    {
        var r = await _db.RiskReviews.FirstOrDefaultAsync(x => x.ReviewId == reviewId && x.CreatedBy == Uid);
        if (r == null) return Forbid();
        if (!await _db.ReviewNotices.AnyAsync(x => x.ReviewId == reviewId && x.NoticeId == noticeId))
        {
            _db.ReviewNotices.Add(new ReviewNotice { ReviewId = reviewId, NoticeId = noticeId, Relevance = "Medium" });
            r.UpdatedDate = DateTime.Now;
            await _db.SaveChangesAsync();
            TempData["Msg"] = "Notice added to review.";
        }
        else TempData["Msg"] = "Notice is already in that review.";
        var back = Request.Headers.Referer.ToString();
        return string.IsNullOrEmpty(back) ? RedirectToAction("Index", "Notices") : Redirect(back);
    }

    [HttpPost, Authorize(Roles = "Employee")]
    public async Task<IActionResult> UpdateNotice(int reviewId, int noticeId, string relevance, string? finding)
    {
        var rn = await _db.ReviewNotices.Include(x => x.RiskReview)
            .FirstOrDefaultAsync(x => x.ReviewId == reviewId && x.NoticeId == noticeId && x.RiskReview!.CreatedBy == Uid);
        if (rn == null) return Forbid();
        rn.Relevance = relevance; rn.Finding = finding; rn.RiskReview!.UpdatedDate = DateTime.Now;
        await _db.SaveChangesAsync();
        return RedirectToAction("Details", new { id = reviewId });
    }

    [HttpPost, Authorize(Roles = "Employee")]
    public async Task<IActionResult> RemoveNotice(int reviewId, int noticeId)
    {
        var rn = await _db.ReviewNotices.Include(x => x.RiskReview)
            .FirstOrDefaultAsync(x => x.ReviewId == reviewId && x.NoticeId == noticeId && x.RiskReview!.CreatedBy == Uid);
        if (rn == null) return Forbid();
        _db.ReviewNotices.Remove(rn);
        await _db.SaveChangesAsync();
        return RedirectToAction("Details", new { id = reviewId });
    }

    [HttpPost, Authorize(Roles = "Employee")]
    public async Task<IActionResult> Share(int reviewId, int customerId)
    {
        var r = await _db.RiskReviews.FirstOrDefaultAsync(x => x.ReviewId == reviewId && x.CreatedBy == Uid);
        if (r == null) return Forbid();
        var isCustomer = await _db.Users.Include(u => u.Role).AnyAsync(u => u.UserId == customerId && u.Role!.RoleName == "Customer");
        if (isCustomer && !await _db.ReviewShares.AnyAsync(s => s.ReviewId == reviewId && s.CustomerUserId == customerId))
        {
            _db.ReviewShares.Add(new ReviewShare { ReviewId = reviewId, CustomerUserId = customerId, SharedBy = Uid });
            await _db.SaveChangesAsync();
            TempData["Msg"] = "Review shared with customer.";
        }
        return RedirectToAction("Details", new { id = reviewId });
    }

    [HttpPost]
    public async Task<IActionResult> AddComment(int reviewId, int noticeId, string commentText)
    {
        var r = await _db.RiskReviews.Include(x => x.Shares).FirstOrDefaultAsync(x => x.ReviewId == reviewId);
        if (r == null || !CanAccess(r)) return Forbid();
        if (await _db.ReviewNotices.AnyAsync(x => x.ReviewId == reviewId && x.NoticeId == noticeId)
            && !string.IsNullOrWhiteSpace(commentText))
        {
            _db.Comments.Add(new Comment { ReviewId = reviewId, NoticeId = noticeId, UserId = Uid, CommentText = commentText });
            await _db.SaveChangesAsync();
        }
        return RedirectToAction("Details", new { id = reviewId });
    }
}