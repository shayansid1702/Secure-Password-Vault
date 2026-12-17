
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using SecurePasswordVault.Data;
using SecurePasswordVault.Models;
using SecurePasswordVault.Services;
using System.Security.Claims;

namespace SecurePasswordVault.Controllers
{
    [Authorize]
    public class VaultController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordProtectionService _passwordService;

        public VaultController(
            ApplicationDbContext context,
            PasswordProtectionService passwordService)
        {
            _context = context;
            _passwordService = passwordService;
        }

        // GET: /Vault
        public IActionResult Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var credentials = _context.VaultCredentials
                .Where(x => x.UserId == userId)
                .ToList();

            return View(credentials);
        }

        // GET: /Vault/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Vault/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(VaultCredential credential)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            credential.UserId = userId!;

            if (ModelState.IsValid)
            {
                credential.EncryptedPassword =
                    _passwordService.Encrypt(credential.EncryptedPassword);

                _context.VaultCredentials.Add(credential);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(credential);
        }

        // GET: /Vault/Edit/1
        public IActionResult Edit(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var credential = _context.VaultCredentials
                .FirstOrDefault(x => x.Id == id && x.UserId == userId);

            if (credential == null)
                return NotFound();

            return View(credential);
        }

        // POST: /Vault/Edit/1
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, VaultCredential credential)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (id != credential.Id)
                return NotFound();

            var existingCredential = _context.VaultCredentials
                .FirstOrDefault(x => x.Id == id && x.UserId == userId);

            if (existingCredential == null)
                return NotFound();

            credential.UserId = userId!;

            if (ModelState.IsValid)
            {
                existingCredential.WebsiteName = credential.WebsiteName;
                existingCredential.WebsiteUrl = credential.WebsiteUrl;
                existingCredential.Username = credential.Username;

                existingCredential.EncryptedPassword =
                    _passwordService.Encrypt(credential.EncryptedPassword);

                existingCredential.Notes = credential.Notes;

                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(credential);
        }

        // POST: /Vault/Delete/1
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var credential = _context.VaultCredentials
                .FirstOrDefault(x => x.Id == id && x.UserId == userId);

            if (credential == null)
                return NotFound();

            _context.VaultCredentials.Remove(credential);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult RevealPassword(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var credential = _context.VaultCredentials
                .FirstOrDefault(x => x.Id == id && x.UserId == userId);

            if (credential == null)
            {
                return NotFound();
            }

            try
            {
                var decryptedPassword =
                    _passwordService.Decrypt(credential.EncryptedPassword);

                return Json(new { password = decryptedPassword });
            }
            catch
            {
                return BadRequest(new { message = "Unable to decrypt password." });
            }
        }
    }
}
