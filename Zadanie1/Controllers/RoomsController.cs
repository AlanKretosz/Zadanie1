using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using Zadanie1.Data;
using Zadanie1.Models;

namespace Zadanie1.Controllers
{
    [Authorize]
    public class RoomsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public RoomsController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Rooms
        public async Task<IActionResult> Index()
        {
            var currentUser = await _userManager.GetUserAsync(User);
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
            var room = await _context.Rooms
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
        public async Task<IActionResult> Create([Bind("Id,Name,Size,Description,ThumbnailUrl,Latitude,Longitude,MeasurementDate")] Room room)
        {
            // Usuwamy walidację dla UserId i User, ponieważ ustawimy je ręcznie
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
                    
                    _context.Add(room);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Błąd podczas tworzenia pokoju: {ex.Message}");
                    ModelState.AddModelError(string.Empty, "Wystąpił błąd podczas zapisywania. Spróbuj ponownie.");
                }
            }
            
            // Dodajemy informacje o błędach walidacji do logów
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
            var room = await _context.Rooms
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
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Size,Description,ThumbnailUrl,Latitude,Longitude,MeasurementDate")] Room room)
        {
            if (id != room.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var currentUser = await _userManager.GetUserAsync(User);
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
                    existingRoom.Latitude = room.Latitude;
                    existingRoom.Longitude = room.Longitude;
                    existingRoom.MeasurementDate = room.MeasurementDate;
                    existingRoom.UpdatedAt = DateTime.Now;

                    _context.Update(existingRoom);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RoomExists(room.Id))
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
            var room = await _context.Rooms
                .FirstOrDefaultAsync(m => m.Id == id && m.UserId == currentUser.Id);
            
            if (room == null)
            {
                return NotFound();
            }
            
            _context.Rooms.Remove(room);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RoomExists(int id)
        {
            return _context.Rooms.Any(e => e.Id == id);
        }
    }
}