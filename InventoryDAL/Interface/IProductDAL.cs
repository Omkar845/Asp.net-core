using InventoryDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryDAL.Interface
{
    public interface IProductDAL
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task<Product?> GetBySKUAsync(string sku);
        void AddAsync(Product product);
        void UpdateAsync(Product product);
        void DeleteAsync(Product product);
        Task<bool> SaveAllChanges();
    }
}
