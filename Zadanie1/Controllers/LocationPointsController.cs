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
    public class LocationPointsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public LocationPointsController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: LocationPoints/Create/5
        public async Task<IActionResult> Create(int? roomId)
        {
            if (roomId == null)
            {
                return NotFound();
            }

            var currentUser = await _userManager.GetUserAsync(User);
            var room = await _context.Rooms
                .FirstOrDefaultAsync(m => m.Id == roomId && m.UserId == currentUser.Id);

            if (room == null)
            {
                return NotFound();
            }

            ViewBag.Room = room;
            return View();
        }

        // POST: LocationPoints/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Latitude,Longitude,MeasurementDate")] LocationPoint locationPoint, int roomId)
        {
            Console.WriteLine($"LocationPoints Create POST: roomId={roomId}, lat={locationPoint.Latitude}, lng={locationPoint.Longitude}");
            var currentUser = await _userManager.GetUserAsync(User);
            var room = await _context.Rooms
                .FirstOrDefaultAsync(m => m.Id == roomId && m.UserId == currentUser.Id);

            if (room == null)
            {
                return NotFound();
            }

            Console.WriteLine($"ModelState.IsValid: {ModelState.IsValid}");
            if (ModelState.IsValid)
            {
                locationPoint.RoomId = roomId;
                locationPoint.CreatedAt = DateTime.Now;
                locationPoint.UpdatedAt = DateTime.Now;
                
                Console.WriteLine($"Adding LocationPoint: RoomId={locationPoint.RoomId}, Lat={locationPoint.Latitude}, Lng={locationPoint.Longitude}");
                _context.Add(locationPoint);
                var changes = await _context.SaveChangesAsync();
                Console.WriteLine($"SaveChanges result: {changes} rows affected");
                
                TempData["Message"] = "Punkt lokacji został dodany pomyślnie.";
                return RedirectToAction("Details", "Rooms", new { id = roomId });
            }
            else
            {
                var errors = string.Join(" | ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                Console.WriteLine($"ModelState errors: {errors}");
                TempData["ErrorMessage"] = $"Nie udało się dodać punktu. {errors}";
            }
            ViewBag.Room = room;
            return View(locationPoint);
        }

        // GET: LocationPoints/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var currentUser = await _userManager.GetUserAsync(User);
            var locationPoint = await _context.LocationPoints
                .Include(l => l.Room)
                .FirstOrDefaultAsync(m => m.Id == id && m.Room.UserId == currentUser.Id);

            if (locationPoint == null)
            {
                return NotFound();
            }

            return View(locationPoint);
        }

        // POST: LocationPoints/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            var locationPoint = await _context.LocationPoints
                .Include(l => l.Room)
                .FirstOrDefaultAsync(m => m.Id == id && m.Room.UserId == currentUser.Id);

            if (locationPoint == null)
            {
                return NotFound();
            }

            int roomId = locationPoint.RoomId;
            
            _context.LocationPoints.Remove(locationPoint);
            await _context.SaveChangesAsync();
            
            TempData["Message"] = "Punkt lokacji został usunięty pomyślnie.";
            return RedirectToAction("Details", "Rooms", new { id = roomId });
        }

        // GET: LocationPoints/List/5
        public async Task<IActionResult> List(int? roomId)
        {
            if (roomId == null)
            {
                return NotFound();
            }

            var currentUser = await _userManager.GetUserAsync(User);
            var room = await _context.Rooms
                .FirstOrDefaultAsync(m => m.Id == roomId && m.UserId == currentUser.Id);

            if (room == null)
            {
                return NotFound();
            }

            var locationPoints = await _context.LocationPoints
                .Where(l => l.RoomId == roomId)
                .ToListAsync();

            ViewBag.Room = room;
            return View(locationPoints);
        }

        // GET: LocationPoints/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var currentUser = await _userManager.GetUserAsync(User);
            var locationPoint = await _context.LocationPoints
                .Include(l => l.Room)
                .FirstOrDefaultAsync(m => m.Id == id && m.Room.UserId == currentUser.Id);

            if (locationPoint == null)
            {
                return NotFound();
            }

            ViewBag.Room = locationPoint.Room;
            return View(locationPoint);
        }

        // POST: LocationPoints/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Latitude,Longitude,MeasurementDate,RoomId")] LocationPoint locationPoint)
        {
            if (id != locationPoint.Id)
            {
                return NotFound();
            }

            var currentUser = await _userManager.GetUserAsync(User);
            var existing = await _context.LocationPoints
                .Include(l => l.Room)
                .FirstOrDefaultAsync(m => m.Id == id && m.Room.UserId == currentUser.Id);

            if (existing == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                existing.Latitude = locationPoint.Latitude;
                existing.Longitude = locationPoint.Longitude;
                existing.MeasurementDate = locationPoint.MeasurementDate;
                existing.UpdatedAt = DateTime.Now;

                _context.Update(existing);
                await _context.SaveChangesAsync();

                TempData["Message"] = "Punkt lokacji został zaktualizowany.";
                return RedirectToAction("Details", "Rooms", new { id = existing.RoomId });
            }

            ViewBag.Room = existing.Room;
            return View(locationPoint);
        }

        // GET: LocationPoints/ClearForRoom/5
        public async Task<IActionResult> ClearForRoom(int? roomId)
        {
            if (roomId == null)
            {
                return NotFound();
            }

            var currentUser = await _userManager.GetUserAsync(User);
            var room = await _context.Rooms
                .FirstOrDefaultAsync(m => m.Id == roomId && m.UserId == currentUser.Id);

            if (room == null)
            {
                return NotFound();
            }

            var count = await _context.LocationPoints.CountAsync(lp => lp.RoomId == room.Id);
            ViewBag.PointsCount = count;
            ViewBag.Room = room;
            return View();
        }

        // POST: LocationPoints/ClearForRoom/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ClearForRoomConfirmed(int roomId)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            var room = await _context.Rooms
                .FirstOrDefaultAsync(m => m.Id == roomId && m.UserId == currentUser.Id);

            if (room == null)
            {
                return NotFound();
            }

            var points = _context.LocationPoints.Where(lp => lp.RoomId == roomId);
            _context.LocationPoints.RemoveRange(points);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Wszystkie punkty lokacji dla tego pokoju zostały usunięte.";
            return RedirectToAction("Delete", "Rooms", new { id = roomId });
        }
    }
}