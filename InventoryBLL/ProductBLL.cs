using AutoMapper;
using InventoryBLL.Interface;
using InventoryDAL.Entities;
using InventoryDAL.Interface;
using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryBLL
{
    public class ProductBLL : IProductBLL
    {
        private readonly IProductDAL _productDAL;
        private readonly IMapper _mapper;

        public ProductBLL(IProductDAL productDAL, IMapper mapper)
        {
            _productDAL = productDAL;
            _mapper = mapper;
        }

        public async Task<ProductReadDto> CreateAsync(ProductCreateDto dto)
        {
            var product = _mapper.Map<Product>(dto);
            _productDAL.AddAsync(product);
            await _productDAL.SaveAllChanges();
            return _mapper.Map<ProductReadDto>(product);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _productDAL.GetByIdAsync(id);
            //if (existing == null) return false;
            _productDAL.DeleteAsync(existing);
            return await _productDAL.SaveAllChanges();
        }

        public async Task<IEnumerable<ProductReadDto>> GetAllAsync()
        {
            var products = await _productDAL.GetAllAsync();
            return _mapper.Map<IEnumerable<ProductReadDto>>(products);
        }

        public async Task<ProductReadDto?> GetByIdAsync(int id)
        {
            var product = await _productDAL.GetByIdAsync(id);
            return product == null ? null : _mapper.Map<ProductReadDto>(product);
        }

        public async Task<bool> UpdateAsync(int id, ProductUpdateDto dto)
        {
            var existing = await _productDAL.GetByIdAsync(id);
            if (existing == null) return false;

            _mapper.Map(dto, existing);
            _productDAL.UpdateAsync(existing);
            return await _productDAL.SaveAllChanges();
        }
    }
}
