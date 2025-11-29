using InventoryBLL.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Dtos;
using System.Reflection.Metadata.Ecma335;

namespace InventoryAPI.Controllers
{


    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly IProductBLL _produdctBLL;


        public ProductsController(IProductBLL productBLL) => _produdctBLL = productBLL;



        [HttpGet]
        public async Task<IActionResult> GetAll()
        {

            var result = await _produdctBLL.GetAllAsync();
            return Ok(result);

        }


        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var p = await _produdctBLL.GetByIdAsync(id);
            return Ok(p);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProductCreateDto dto)
        {
            var created = await _produdctBLL.CreateAsync(dto);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, ProductUpdateDto dto)
        {
            var ok = await _produdctBLL.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _produdctBLL.DeleteAsync(id);
            return NoContent();
        }

    }

}
