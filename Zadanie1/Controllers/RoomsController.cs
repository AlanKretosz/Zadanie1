using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using Zadanie1.Data;
using Zadanie1.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.IO;

namespace Zadanie1.Controllers
{
    [Authorize]
    public class RoomsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IWebHostEnvironment _env;

        public RoomsController(ApplicationDbContext context, UserManager<IdentityUser> userManager, IWebHostEnvironment env)
        {
            _context = context;
            _userManager = userManager;
            _env = env;
        }

        // GET: Rooms
        public async Task<IActionResult> Index()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return RedirectToAction("Login", "Account", new { area = "Identity" });
            }
            var rooms = await _context.Rooms
                .Where(r => r.UserId == currentUser.Id)
                .ToListAsync();
            return View(rooms);
        }

        // GET: Rooms/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return RedirectToAction("Login", "Account", new { area = "Identity" });
            }
            var room = await _context.Rooms
                .Include(r => r.RoomFiles)
                .FirstOrDefaultAsync(m => m.Id == id && m.UserId == currentUser.Id);
            
            if (room == null)
            {
                return NotFound();
            }

            return View(room);
        }

        // GET: Rooms/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Rooms/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Size,Description")] Room room, IFormFile? file)
        {
            ModelState.Remove("UserId");
            ModelState.Remove("User");
            
            if (ModelState.IsValid)
            {
                try
                {
                    var currentUser = await _userManager.GetUserAsync(User);
                    if (currentUser == null)
                    {
                        return RedirectToAction("Login", "Account", new { area = "Identity" });
                    }
                    
                    room.UserId = currentUser.Id;
                    room.CreatedAt = DateTime.Now;
                    if (!room.MeasurementDate.HasValue)
                    {
                        room.MeasurementDate = DateTime.Now;
                    }
                    
                    _context.Add(room);
                    await _context.SaveChangesAsync();

                    // Handle single file upload after we have Room Id
                    if (file != null && file.Length > 0)
                    {
                        string uploadsRoot = Path.Combine(_env.WebRootPath, "uploads", "rooms", room.Id.ToString());
                        Directory.CreateDirectory(uploadsRoot);

                        var safeFileName = Path.GetFileName(file.FileName);
                        var uniqueName = $"{Guid.NewGuid()}_{safeFileName}";
                        var physicalPath = Path.Combine(uploadsRoot, uniqueName);
                        using (var stream = new FileStream(physicalPath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }
                        var webPath = $"/uploads/rooms/{room.Id}/{uniqueName}".Replace("\\", "/");
                        var roomFile = new RoomFile
                        {
                            RoomId = room.Id,
                            FileName = safeFileName,
                            FilePath = webPath,
                            ContentType = file.ContentType,
                            Size = file.Length,
                            CreatedAt = DateTime.Now
                        };
                        _context.RoomFiles.Add(roomFile);
                        room.ThumbnailUrl = webPath;
                        _context.Update(room);
                        await _context.SaveChangesAsync();
                    }
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    var baseMsg = ex.GetBaseException()?.Message ?? ex.Message;
                    Console.WriteLine($"Błąd podczas tworzenia pokoju: {ex}");
                    ModelState.AddModelError(string.Empty, $"Wystąpił błąd podczas zapisywania: {baseMsg}");
                    return View(room);
                }
            }
            
            foreach (var modelState in ModelState.Values)
            {
                foreach (var error in modelState.Errors)
                {
                    Console.WriteLine($"Błąd walidacji: {error.ErrorMessage}");
                }
            }

            return View(room);
        }

        // GET: Rooms/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return RedirectToAction("Login", "Account", new { area = "Identity" });
            }
            var room = await _context.Rooms
                .Include(r => r.LocationPoints)
                .FirstOrDefaultAsync(m => m.Id == id && m.UserId == currentUser.Id);
            
            if (room == null)
            {
                return NotFound();
            }
            
            return View(room);
        }

        // POST: Rooms/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Size,Description,ThumbnailUrl")] Room room)
        {
            if (id != room.Id)
            {
                return NotFound();
            }

            ModelState.Remove("UserId");
            ModelState.Remove("User");

            if (ModelState.IsValid)
            {
                try
                {
                    var currentUser = await _userManager.GetUserAsync(User);
                    if (currentUser == null)
                    {
                        return RedirectToAction("Login", "Account", new { area = "Identity" });
                    }
                    var existingRoom = await _context.Rooms
                        .FirstOrDefaultAsync(r => r.Id == id && r.UserId == currentUser.Id);
                    
                    if (existingRoom == null)
                    {
                        return NotFound();
                    }

                    existingRoom.Name = room.Name;
                    existingRoom.Size = room.Size;
                    existingRoom.Description = room.Description;
                    existingRoom.ThumbnailUrl = room.ThumbnailUrl;
                    existingRoom.UpdatedAt = DateTime.Now;

                    _context.Update(existingRoom);
                    await _context.SaveChangesAsync();
                    TempData["Message"] = "Pokój został zaktualizowany.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Rooms.Any(e => e.Id == room.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            TempData["ErrorMessage"] = "Nie udało się zaktualizować pokoju.";
            return View(room);
        }

        // GET: Rooms/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var currentUser = await _userManager.GetUserAsync(User);
            var room = await _context.Rooms
                .FirstOrDefaultAsync(m => m.Id == id && m.UserId == currentUser.Id);
            
            if (room == null)
            {
                return NotFound();
            }

            return View(room);
        }

        // POST: Rooms/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return RedirectToAction("Login", "Account", new { area = "Identity" });
            }
            var room = await _context.Rooms
                .Include(r => r.RoomFiles)
                .FirstOrDefaultAsync(m => m.Id == id && m.UserId == currentUser.Id);
            
            if (room == null)
            {
                return NotFound();
            }
            var pointsCount = await _context.LocationPoints.CountAsync(lp => lp.RoomId == room.Id);
            if (pointsCount > 0)
            {
                TempData["ErrorMessage"] = $"Nie można usunąć pokoju, ponieważ ma {pointsCount} przypisanych punktów lokacji. Usuń je najpierw lub użyj opcji wyczyszczenia punktów.";
                return RedirectToAction(nameof(Delete), new { id = room.Id });
            }

            foreach (var file in room.RoomFiles)
            {
                try
                {
                    var physical = Path.Combine(_env.WebRootPath, file.FilePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                    if (System.IO.File.Exists(physical))
                    {
                        System.IO.File.Delete(physical);
                    }
                }
                catch { }
            }

            try
            {
                _context.Rooms.Remove(room);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                TempData["ErrorMessage"] = $"Nie udało się usunąć pokoju: {ex.GetBaseException().Message}";
                return RedirectToAction(nameof(Delete), new { id = room.Id });
            }
        }

        // POST: Rooms/UploadFiles/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadFiles(int id, List<IFormFile> files)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return RedirectToAction("Login", "Account", new { area = "Identity" });
            }
            var room = await _context.Rooms.FirstOrDefaultAsync(r => r.Id == id && r.UserId == currentUser.Id);
            if (room == null)
            {
                return NotFound();
            }

            if (files != null && files.Count > 0)
            {
                string uploadsRoot = Path.Combine(_env.WebRootPath, "uploads", "rooms", room.Id.ToString());
                Directory.CreateDirectory(uploadsRoot);

                var roomFiles = new List<RoomFile>();
                foreach (var file in files)
                {
                    if (file?.Length > 0)
                    {
                        var safeFileName = Path.GetFileName(file.FileName);
                        var uniqueName = $"{Guid.NewGuid()}_{safeFileName}";
                        var physicalPath = Path.Combine(uploadsRoot, uniqueName);
                        using (var stream = new FileStream(physicalPath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }
                        var webPath = $"/uploads/rooms/{room.Id}/{uniqueName}".Replace("\\", "/");
                        roomFiles.Add(new RoomFile
                        {
                            RoomId = room.Id,
                            FileName = safeFileName,
                            FilePath = webPath,
                            ContentType = file.ContentType,
                            Size = file.Length
                        });
                        if (string.IsNullOrEmpty(room.ThumbnailUrl))
                        {
                            room.ThumbnailUrl = webPath;
                        }
                    }
                }
                if (roomFiles.Count > 0)
                {
                    _context.RoomFiles.AddRange(roomFiles);
                    _context.Update(room);
                    await _context.SaveChangesAsync();
                    TempData["Message"] = $"Dodano pliki: {roomFiles.Count}.";
                }
            }

            return RedirectToAction(nameof(Details), new { id = room.Id });
        }

        // POST: Rooms/DeleteFile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteFile(int id, int fileId)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return RedirectToAction("Login", "Account", new { area = "Identity" });
            }
            var room = await _context.Rooms.FirstOrDefaultAsync(r => r.Id == id && r.UserId == currentUser.Id);
            if (room == null)
            {
                return NotFound();
            }

            var file = await _context.RoomFiles.FirstOrDefaultAsync(f => f.Id == fileId && f.RoomId == room.Id);
            if (file == null)
            {
                return NotFound();
            }

            try
            {
                var physical = Path.Combine(_env.WebRootPath, file.FilePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                if (System.IO.File.Exists(physical))
                {
                    System.IO.File.Delete(physical);
                }
            }
            catch { }

            _context.RoomFiles.Remove(file);
            await _context.SaveChangesAsync();

            if (room.ThumbnailUrl == file.FilePath)
            {
                room.ThumbnailUrl = null;
                _context.Update(room);
                await _context.SaveChangesAsync();
            }

            TempData["Message"] = "Plik został usunięty.";
            return RedirectToAction(nameof(Details), new { id = room.Id });
        }

        // POST: Rooms/SetThumbnail
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetThumbnail(int id, int fileId)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return RedirectToAction("Login", "Account", new { area = "Identity" });
            }

            var room = await _context.Rooms.FirstOrDefaultAsync(r => r.Id == id && r.UserId == currentUser.Id);
            if (room == null)
            {
                return NotFound();
            }

            var file = await _context.RoomFiles.FirstOrDefaultAsync(f => f.Id == fileId && f.RoomId == room.Id);
            if (file == null)
            {
                return NotFound();
            }

            room.ThumbnailUrl = file.FilePath;
            room.UpdatedAt = DateTime.Now;
            _context.Update(room);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Ustawiono miniaturę pokoju.";
            return RedirectToAction(nameof(Details), new { id = room.Id });
        }
    }
}