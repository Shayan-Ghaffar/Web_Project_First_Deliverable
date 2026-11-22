using KhoyaPaya.Models;

namespace KhoyaPaya.Interfaces
{
    public interface IItemRepository
    {
        List<ItemModel> GetAllItems();
        List<ItemModel> SearchItems(string searchText, string category);
        void AddItem(ItemModel item);
    }
}
