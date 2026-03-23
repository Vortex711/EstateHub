using EstateHub.Data;
using EstateHub.Models;
using EstateHub.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;

namespace EstateHub.Controllers
{
    [Authorize]
    public class PropertyController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public PropertyController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [Authorize(Roles = "Agent")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Agent")]
        public async Task<IActionResult> Create(PropertyCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please fix the form errors.";
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            var property = new Property
            {
                Title = model.Title,
                Description = model.Description,
                Price = model.Price,
                Location = model.Location,
                PropertyType = model.PropertyType,
                AgentId = user.Id,
                CreatedAt = DateTime.Now
            };

            _context.Properties.Add(property);
            await _context.SaveChangesAsync();

            if (model.ImageFiles != null && model.ImageFiles.Any())
            {
                foreach (var file in model.ImageFiles)
                {
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);

                    var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");

                    if (!Directory.Exists(uploadPath))
                        Directory.CreateDirectory(uploadPath);

                    var filePath = Path.Combine(uploadPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    var propertyImage = new PropertyImage
                    {
                        PropertyId = property.Id,
                        ImageUrl = "/images/" + fileName
                    };

                    _context.PropertyImages.Add(propertyImage);
                }

                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index", "Home");
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int id) 
        {
            var property = await _context.Properties
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (property == null || !property.IsApproved)
                return NotFound();

            var user = await _userManager.GetUserAsync(User);

            bool alreadySaved = false;
            bool alreadyInquired = false;

            if (user != null)
            {
                alreadySaved = await _context.SavedProperties
                    .AnyAsync(sp => sp.PropertyId == id && sp.UserId == user.Id);
                alreadyInquired = await _context.Inquiries
                    .AnyAsync(i => i.PropertyId == id && i.UserId == user.Id);
            }

            ViewBag.AlreadySaved = alreadySaved;
            ViewBag.AlreadyInquired = alreadyInquired;

            return View(property);
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index(
            string location, 
            decimal? minPrice, 
            decimal? maxPrice, 
            PropertyType? type, 
            string sortOrder,
            int page = 1)
        {
            int pageSize = 6;

            var query = _context.Properties
                .Include(p => p.Images)
                .AsQueryable();

            query = query.Where(p => p.IsApproved);

            if (!string.IsNullOrWhiteSpace(location))
                query = query.Where(p => p.Location == location);

            if (minPrice.HasValue)
                query = query.Where(p => p.Price > minPrice);

            if (maxPrice.HasValue)
                query = query.Where(p => p.Price < maxPrice);

            if (type.HasValue)
                query = query.Where(p => p.PropertyType == type);

            query = sortOrder switch
            {
                "price_asc" => query.OrderBy(p => p.Price),
                "price_desc" => query.OrderByDescending(p => p.Price),
                _ => query.OrderByDescending(p => p.CreatedAt)
            };

            var totalItems = await query.CountAsync();

            var properties = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalItems / pageSize);
            ViewBag.SortOrder = sortOrder;

            return View(properties);
        }

        public async Task<IActionResult> Save(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            var alreadySaved = await _context.SavedProperties
                .AnyAsync(sp => sp.PropertyId == id && sp.UserId == user.Id);

            if (!alreadySaved)
            {
                _context.SavedProperties.Add(new SavedProperty
                {
                    UserId = user.Id,
                    PropertyId = id
                });

                await _context.SaveChangesAsync();
                TempData["Success"] = "Property saved successfully.";
            }
            else
            {
                TempData["Info"] = "You already saved this property.";
            }

            return RedirectToAction("Details", new { id });
        }

        public async Task<IActionResult> Saved()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            var savedProperties = await _context.SavedProperties
                .Where(sp => sp.UserId == user.Id)
                .Include(sp => sp.Property)
                .Select(sp => sp.Property)
                .ToListAsync();

            return View(savedProperties);
        }

        [HttpPost]
        public async Task<IActionResult> SendInquiry(int propertyId, string message)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            if (string.IsNullOrWhiteSpace(message))
            {
                TempData["Error"] = "Message cannot be empty.";
                return RedirectToAction("Details", new { id = propertyId });
            }

            var alreadyInquired = await _context.Inquiries
                .AnyAsync(i => i.PropertyId == propertyId && i.UserId == user.Id);

            if (alreadyInquired)
            {
                TempData["Info"] = "You already contacted the agent.";
            }
            else
            {
                _context.Inquiries.Add(new Inquiry
                {
                    Message = message,
                    CreatedAt = DateTime.Now,
                    UserId = user.Id,
                    PropertyId = propertyId
                });

                await _context.SaveChangesAsync();
                TempData["Success"] = "Inquiry sent successfully.";
            }

            return RedirectToAction("Details", new { id = propertyId });
        }

        public async Task<IActionResult> MyInquiries()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            var inquiries = await _context.Inquiries
                .Include(i => i.Property)
                .Include(i => i.User)
                .Where(i => i.Property.AgentId == user.Id)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();

            return View(inquiries);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Approvals()
        {
            var pending = await _context.Properties
                .Where(p => !p.IsApproved)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return View(pending);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Approve(int id)
        {
            var property = await _context.Properties.FindAsync(id);

            if (property == null)
                return NotFound();

            property.IsApproved = true;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Property approved successfully.";
            return RedirectToAction("Approvals");
        }

    }
}
