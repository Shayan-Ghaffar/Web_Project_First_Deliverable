using KhoyaPaya.Interfaces;
using KhoyaPaya.Models;
using KhoyaPaya.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KhoyaPaya.Controllers
{
    public class HomeController : Controller
    {
        private readonly IItemRepository _itemRepo;
        private readonly IUserRepository _userRepo;
        private readonly IStatsRepository _statsRepo;
        private readonly IWebHostEnvironment _env;
        public HomeController(
            IItemRepository itemRepo,
            IUserRepository userRepo,
            IStatsRepository statsRepo,
            IWebHostEnvironment env)
        {
            _itemRepo = itemRepo;
            _userRepo = userRepo;
            _statsRepo = statsRepo;
            _env = env;
        }
        public IActionResult Index()
        {
            var items = _itemRepo.GetAllItems();
            ViewBag.LostCount = _statsRepo.GetLostItemsCount();
            ViewBag.FoundCount = _statsRepo.GetFoundItemsCount();
            ViewBag.TotalUsers = _userRepo.GetTotalRegisteredUsers();
            return View(items);
        }
        [HttpGet]
        public IActionResult SearchItems(string searchText, string category)
        {
            var items = _itemRepo.SearchItems(searchText, category);
            return Json(items);
        }
        [HttpPost]
        [Authorize]
        public IActionResult PostItem(string title, string description, string category, IFormFile imageFile)
        {
            string imagePath = "/images/logo.png";
            if (imageFile != null && imageFile.Length > 0)
            {
                string uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }
                string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(imageFile.FileName);
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                using (FileStream fileStream = new FileStream(filePath, FileMode.Create))
                {
                    imageFile.CopyTo(fileStream);
                }
                imagePath = "/uploads/" + uniqueFileName;
            }
            var newItem = new ItemModel
            {
                Title = title,
                Description = description,
                Category = string.IsNullOrEmpty(category) ? "LOST" : category,
                ImagePath = imagePath,
                PostedBy = User.Identity?.Name ?? "Anonymous",
                CreatedAt = DateTime.Now
            };
            _itemRepo.AddItem(newItem);
            return RedirectToAction("Index");
        }
    }
}