using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using NoticePlatform.Data;
using NoticePlatform.Models;

namespace NoticePlatform.Controllers;

[Authorize(Roles = "Employee")]
public class NoticesController : Controller
{
    private readonly AppDbContext _db;
    public NoticesController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? q, string? type, string? risk, string? country)
    {
        var query = _db.Notices.AsQueryable();
        if (!string.IsNullOrWhiteSpace(type)) query = query.Where(n => n.NoticeType == type);
        if (!string.IsNullOrWhiteSpace(risk)) query = query.Where(n => n.RiskLevel == risk);
        if (!string.IsNullOrWhiteSpace(country)) query = query.Where(n => n.Country != null && n.Country.Contains(country));
        var list = await query.ToListAsync();

        // Smarter search: multi-word, ranked by relevance (title/device/ref weigh more)
        var terms = (q ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        List<Notice> results = terms.Length == 0
            ? list.OrderByDescending(n => n.DateIssued).Take(100).ToList()
            : list.Select(n => new { n, s = Score(n, terms) }).Where(x => x.s > 0)
                  .OrderByDescending(x => x.s).Take(100).Select(x => x.n).ToList();

        var uid = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        ViewBag.Reviews = await _db.RiskReviews.Where(r => r.CreatedBy == uid).OrderByDescending(r => r.UpdatedDate).ToListAsync();
        ViewBag.Types = await _db.Notices.Where(n => n.NoticeType != null).Select(n => n.NoticeType!).Distinct().ToListAsync();
        ViewBag.Risks = await _db.Notices.Where(n => n.RiskLevel != null).Select(n => n.RiskLevel!).Distinct().ToListAsync();
        ViewBag.Q = q; ViewBag.Type = type; ViewBag.Risk = risk; ViewBag.Country = country;
        return View(results);
    }

    public async Task<IActionResult> Details(int id)
    {
        var n = await _db.Notices.FindAsync(id);
        return n == null ? NotFound() : View(n);
    }

    static int Score(Notice n, string[] terms)
    {
        int s = 0;
        foreach (var t in terms)
        {
            if (Has(n.Title, t)) s += 3;
            if (Has(n.DeviceName, t)) s += 3;
            if (Has(n.ReferenceNumber, t)) s += 3;
            if (Has(n.Manufacturer, t)) s += 2;
            if (Has(n.Description, t)) s += 1;
            if (Has(n.ActionRequired, t)) s += 1;
        }
        return s;
    }
    static bool Has(string? a, string t) => a != null && a.Contains(t, StringComparison.OrdinalIgnoreCase);
}