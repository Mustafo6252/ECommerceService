
using ECommerceService.Models;
using ECommerceService.Services;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController: ControllerBase
    {
        private readonly ProductService productService;

        public ProductController(ProductService productService)
        {
            this.productService = productService;
        }

        [HttpPost]
        public async Task<ActionResult<Product>> PostProductAsync(Product product)
        {
            try
            {
                await productService.AddProductAsync(product);
                return Ok(product);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [HttpGet]
        public async Task<ActionResult<Product>> GetProductAsync()
        {
            try
            {
                return Ok(await productService.GetProductsAsync());
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [HttpPut]
        public async Task<ActionResult<Product>> PutProductAsync(Product product)
        {
            try
            {
                await productService.UpdateProductAsync(product);
                return Ok(product);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [HttpDelete]
        public async Task<ActionResult<Product>> DeleteProductAsync(Guid Id)
        {
            try
            {
                var product = await this.productService.GetProductsByIdAsync(Id);
                await this.productService.DeleteProductAsync(product);
                return Ok(product);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }
    }
}