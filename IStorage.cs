using WarehouseManagement.Models;

namespace WarehouseManagement.Interfaces
{
    public interface IStorage
    {
        int Capacity { get; }
        void AddItem(Product item);
        void RemoveItem(string itemCode, int quantity);
    }
}