using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NoticePlatform.Data;
using NoticePlatform.Models;

namespace NoticePlatform.Controllers;

public class AccountController : Controller
{
    private readonly AppDbContext _db;
    public AccountController(AppDbContext db) => _db = db;

    static string Hash(string p) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(p)));

    [HttpGet] public IActionResult Login() => View();

    [HttpPost]
    public async Task<IActionResult> Login(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            ViewBag.Error = "Please enter email and password.";
            return View();
        }

        var h = Hash(password);
        var u = await _db.Users.Include(x => x.Role)
            .FirstOrDefaultAsync(x => x.Email == email && x.PasswordHash == h && x.IsActive);

        if (u == null)
        {
            ViewBag.Error = "Invalid email or password.";
            return View();
        }

        await SignInUser(u);

        // Redirect based on user role
        if (u.Role?.RoleName == "Employee")
            return RedirectToAction("Index", "Notices");
        else
            return RedirectToAction("Index", "Reviews");
    }

    [HttpGet] public IActionResult Register() => View();

    [HttpPost]
    public async Task<IActionResult> Register(string fullName, string email, string password, string? company)
    {
        if (await _db.Users.AnyAsync(x => x.Email == email))
        { ViewBag.Error = "Email already registered."; return View(); }
        var role = await _db.Roles.FirstAsync(r => r.RoleName == "Customer");
        _db.Users.Add(new User
        {
            FullName = fullName,
            Email = email,
            PasswordHash = Hash(password),
            CompanyName = company,
            RoleId = role.RoleId
        });
        await _db.SaveChangesAsync();
        return RedirectToAction("Login");
    }

    [Authorize, HttpGet]
    public async Task<IActionResult> Profile()
    {
        var uid = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var u = await _db.Users.Include(x => x.Role).FirstAsync(x => x.UserId == uid);
        return View(u);
    }

    [Authorize, HttpPost]
    public async Task<IActionResult> Profile(string fullName, string? company, string? newPassword)
    {
        var uid = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var u = await _db.Users.Include(x => x.Role).FirstAsync(x => x.UserId == uid);

        u.FullName = fullName;
        u.CompanyName = company;
        if (!string.IsNullOrWhiteSpace(newPassword)) u.PasswordHash = Hash(newPassword);
        await _db.SaveChangesAsync();

        // refresh the login cookie so the new name shows in the navbar
        await SignInUser(u);

        TempData["ProfileMsg"] = "Profile updated.";
        return RedirectToAction("Profile");
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    }

    public IActionResult AccessDenied() => View();

    // Shared helper: builds the login cookie (used by Login and Profile)
    private async Task SignInUser(User u)
    {
        var claims = new List<Claim> {
            new(ClaimTypes.NameIdentifier, u.UserId.ToString()),
            new(ClaimTypes.Name, u.FullName),
            new(ClaimTypes.Role, u.Role!.RoleName) };
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)));
    }
}