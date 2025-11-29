using InventoryDAL.Data;
using InventoryDAL.Entities;
using InventoryDAL.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryDAL
{
    public class ProductDAL : IProductDAL
    {
        private readonly InventoryDbContext _db;

        public ProductDAL(InventoryDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _db.Products
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _db.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Product?> GetBySKUAsync(string sku)
        {
            return await _db.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.SKU == sku);
        }

        public void AddAsync(Product product)
        {
            _db.Products.AddAsync(product);

        }

        public void UpdateAsync(Product product)
        {
            _db.Products.Update(product);

        }

        public void DeleteAsync(Product product)
        {
            _db.Products.Remove(product);
        }

        public async Task<bool> SaveAllChanges()
        {
            return await _db.SaveChangesAsync() > 0;
        }

    }
}
