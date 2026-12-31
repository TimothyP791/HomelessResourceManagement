using Microsoft.AspNetCore.Mvc;
using HomelessResourceManagement.Data;
using HomelessResourceManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace HomelessResourceManagement.Controllers
{
    [Authorize(Roles = "Administrator, CaseWorker")]
    public class ClientsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClientsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Display all optional clients with optional search
        public async Task<IActionResult> Index(string? searchTerm , bool ShowInactive = false)
        {
            var query = _context.Clients.AsNoTracking();

            if (!ShowInactive) // If ShowInactive is false, filter out inactive clients
            {
                query = query.Where(c => c.IsActive);
            }

            if (!string.IsNullOrWhiteSpace(searchTerm)) // If searchTerm is not null or whitespace, filter clients based on searchTerm
            {
                query = query.Where(c =>
                    c.FirstName.Contains(searchTerm) ||
                    c.LastName.Contains(searchTerm) ||
                    (c.Email != null && c.Email.Contains(searchTerm)) ||
                    (c.PhoneNumber != null && c.PhoneNumber.Contains(searchTerm)));
            }

            var clients = await query
                .OrderBy(c => c.LastName)
                .ThenBy(c => c.FirstName)
                .ToListAsync();
            // ViewBag is a dynamic object that allows passing data from the controller to the view during a single HTTP request
            ViewBag.SearchTerm = searchTerm; 
            ViewBag.ShowInactive = ShowInactive;

            return View(clients);
        }

        // Diplay an individual clients profile
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var client = await _context.Clients
                .AsNoTracking()
                .Include(c => c.CaseRecords)
                .FirstOrDefaultAsync(c => c.ClientId == id); // returns first client that matches given id or null if no match is found

            if (client == null)
            {
                return NotFound();
            }
            return View(client);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateClientViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var client = new Client // Create a new Client object and populate its properties with the values from the CreateClientViewModel
            {
                FirstName = model.FirstName.Trim(),
                LastName = model.LastName.Trim(),
                PhoneNumber = model.PhoneNumber?.Trim(),
                Email = model.Email?.Trim(),
                DateCreated = DateTime.UtcNow,
                IsActive = true
            };
            _context.Clients.Add(client);

            await _context.SaveChangesAsync();

            TempData["successMessage"] = "Client successfully created.";

            return RedirectToAction(nameof(Index));
        }
    }
}
