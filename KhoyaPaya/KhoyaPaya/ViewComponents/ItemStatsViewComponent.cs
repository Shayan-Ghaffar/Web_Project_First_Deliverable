using KhoyaPaya.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace KhoyaPaya.ViewComponents
{
    public class ItemStatsViewModel
    {
        public int LostCount { get; set; }
        public int FoundCount { get; set; }
        public int TotalUsers { get; set; }
    }

    public class ItemStatsViewComponent : ViewComponent
    {
        private const string CacheStatsKey = "KhoyaPaya_HomeStats";

        private readonly IStatsRepository _statsRepo;
        private readonly IUserRepository _userRepo;
        private readonly IMemoryCache _cache;

        public ItemStatsViewComponent(
            IStatsRepository statsRepo,
            IUserRepository userRepo,
            IMemoryCache cache)
        {
            _statsRepo = statsRepo;
            _userRepo = userRepo;
            _cache = cache;
        }

        public IViewComponentResult Invoke()
        {
            var stats = _cache.GetOrCreate(CacheStatsKey, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
                return (
                    LostCount: _statsRepo.GetLostItemsCount(),
                    FoundCount: _statsRepo.GetFoundItemsCount(),
                    TotalUsers: _userRepo.GetTotalRegisteredUsers()
                );
            });

            var model = new ItemStatsViewModel
            {
                LostCount = stats.LostCount,
                FoundCount = stats.FoundCount,
                TotalUsers = stats.TotalUsers
            };

            return View(model);
        }
    }
}