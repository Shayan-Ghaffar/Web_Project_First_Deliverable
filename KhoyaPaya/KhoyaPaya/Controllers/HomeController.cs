using KhoyaPaya.Hubs;
using KhoyaPaya.Interfaces;
using KhoyaPaya.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Caching.Memory;

namespace KhoyaPaya.Controllers
{
    public class HomeController : Controller
    {
        private const string SessionLastSearchText = "LastSearchText";
        private const string SessionLastCategory = "LastCategory";
        private const string SessionLastPostedItem = "LastPostedItem";

        private const string CacheAllItemsKey = "KhoyaPaya_AllItems";
        private const string CacheStatsKey = "KhoyaPaya_HomeStats";

        private readonly IItemRepository _itemRepo;
        private readonly IUserRepository _userRepo;
        private readonly IStatsRepository _statsRepo;
        private readonly IWebHostEnvironment _env;
        private readonly IMemoryCache _cache;
        private readonly IHubContext<NotificationHub> _hubContext;

        public HomeController(
            IItemRepository itemRepo,
            IUserRepository userRepo,
            IStatsRepository statsRepo,
            IWebHostEnvironment env,
            IMemoryCache cache,
            IHubContext<NotificationHub> hubContext)
        {
            _itemRepo = itemRepo;
            _userRepo = userRepo;
            _statsRepo = statsRepo;
            _env = env;
            _cache = cache;
            _hubContext = hubContext;
        }

        public IActionResult Index()
        {
            var items = _cache.GetOrCreate(CacheAllItemsKey, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
                return _itemRepo.GetAllItems().ToList();
            }) ?? new List<ItemModel>();

            var stats = _cache.GetOrCreate(CacheStatsKey, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
                return (
                    LostCount: _statsRepo.GetLostItemsCount(),
                    FoundCount: _statsRepo.GetFoundItemsCount(),
                    TotalUsers: _userRepo.GetTotalRegisteredUsers()
                );
            });

            ViewBag.LostCount = stats.LostCount;
            ViewBag.FoundCount = stats.FoundCount;
            ViewBag.TotalUsers = stats.TotalUsers;
            ViewBag.LastSearchText = HttpContext.Session.GetString(SessionLastSearchText) ?? string.Empty;
            ViewBag.LastCategory = HttpContext.Session.GetString(SessionLastCategory) ?? string.Empty;
            ViewBag.LastPostedItem = HttpContext.Session.GetString(SessionLastPostedItem);

            if (ViewBag.LastPostedItem != null)
            {
                HttpContext.Session.Remove(SessionLastPostedItem);
            }

            return View(items);
        }

        [HttpGet]
        public IActionResult SearchItems(string searchText, string category)
        {
            HttpContext.Session.SetString(SessionLastSearchText, searchText ?? string.Empty);
            HttpContext.Session.SetString(SessionLastCategory, category ?? string.Empty);

            var items = _itemRepo.SearchItems(searchText, category);
            return Json(items);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> PostItem(string title, string description, string category, IFormFile imageFile)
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

            var resolvedCategory = string.IsNullOrEmpty(category) ? "LOST" : category;

            var newItem = new ItemModel
            {
                Title = title,
                Description = description,
                Category = resolvedCategory,
                ImagePath = imagePath,
                PostedBy = User.Identity?.Name ?? "Anonymous",
                CreatedAt = DateTime.Now
            };

            _itemRepo.AddItem(newItem);

            _cache.Remove(CacheAllItemsKey);
            _cache.Remove(CacheStatsKey);

            HttpContext.Session.SetString(SessionLastPostedItem, newItem.Title ?? "New Item");

            var notifTitle = resolvedCategory == "FOUND" ? "New Found Item" : "New Lost Item";
            var notifMessage = $"{newItem.Title} posted by {newItem.PostedBy}";
            await _hubContext.Clients.All.SendAsync("ReceiveNotification", notifTitle, notifMessage);

            return RedirectToAction("Index");
        }
    }
}