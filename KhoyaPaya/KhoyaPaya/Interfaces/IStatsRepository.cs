namespace KhoyaPaya.Interfaces
{
    public interface IStatsRepository
    {
        int GetLostItemsCount();
        int GetFoundItemsCount();
    }
}
