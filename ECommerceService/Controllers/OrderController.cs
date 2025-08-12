using ECommerceService.Models;
using ECommerceService.Services;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class OrderController : ControllerBase
    {
        private readonly OrderService orderService;

        public OrderController(OrderService orderService)
        {
            this.orderService = orderService;
        }

        [HttpPost]
        public async Task<ActionResult<Order>> PostOrderAsync(Order order)
        {
            try
            {
                await this.orderService.PlaceOrderAsync(order);
                return Ok(order);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        [HttpGet]
        public async Task<ActionResult<List<Order>>> GetOrdersAsync()
        {
            try
            {
                return Ok(await this.orderService.GetOrdersAsync());
            }
            
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        [HttpPut]
        public async Task<ActionResult<Order>> PutOrderAsync(Order order)
        {
            try
            {
                await this.orderService.UpdateOrderAsync(order);
                return Ok(order);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        [HttpDelete]
        public async Task<ActionResult<Order>> DeleteOrderAsync(Guid orderId)
        {
            try
            {
                var order = await this.orderService.GetOrderByIdAsync(orderId);
                await this.orderService.CancelOrderAsync(order);
                return Ok(order);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
