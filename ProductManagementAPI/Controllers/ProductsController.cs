using Microsoft.AspNetCore.Mvc;
using Services.DTOs;
using Services.Interfaces;


namespace ProductManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductsController(IProductService service)
        {
            _service = service;
        }

        /// <summary>
        /// Gets all products.
        /// </summary>
        /// <returns>Returns all products</returns>
        [HttpGet]
        public async Task<IActionResult>GetAll()
        {
            var products = await _service.GetAllAsync();
            return Ok(products);
        }

        /// <summary>
        /// Gets product by id.
        /// </summary>
        /// <returns>Returns one product by id</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _service.GetByIdAsync(id);

            if (product == null)
                return NotFound();

            return Ok(product);
        }

        /// <summary>
        /// Create new product.
        /// </summary>
        /// <returns>Returns created product</returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProductDTO product)
        {
            if (product == null)
                return BadRequest();

            var created = await _service.CreateAsync(product);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        /// <summary>
        /// Update product by id.
        /// </summary>
        /// <returns>Updated product</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ProductDTO updatedProduct)
        {
            if (updatedProduct == null)
                return BadRequest();

            var product = await _service.UpdateAsync(id, updatedProduct);

            if (product == null)
                return NotFound();

            return Ok(product);
        }

        /// <summary>
        /// Deletes product by id.
        /// </summary>
        /// <returns>Status of removing</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted) return NotFound();

            return NoContent();
        }
    }
}
