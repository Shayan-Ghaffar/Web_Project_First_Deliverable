using KhoyaPaya.Models;

namespace KhoyaPaya.Interfaces
{
    public interface IUserRepository
    {
        List<ItemModel> GetItemsByUser(string email);
        int GetTotalRegisteredUsers();
    }
}
