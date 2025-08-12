
using ECommerceService.Models;
using ECommerceService.Services;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController: ControllerBase
    {
        private readonly CustomerService customerService;

        public CustomerController(CustomerService customerService)
        {
            this.customerService = customerService;
        }

        [HttpPost]
        public async Task<ActionResult<Customer>> PostCustomerAsync(Customer customer)
        {
            try
            {
                await this.customerService.AddCustomerAsync(customer);
                return Ok(customer);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [HttpGet]
        public async Task<ActionResult<Customer>> GetCustomersAsync()
        {
            try
            {
                return Ok(await this.customerService.GetCustomersAsync());
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [HttpPut]
        public async Task<ActionResult<Customer>> PutCustomerAsync(Customer customer)
        {
            try
            {
                await this.customerService.UpdateCustomerAsync(customer);
                return Ok(customer);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [HttpDelete]
        public async Task<ActionResult<Customer>> DeleteCustomerAsync(Guid customerId)
        {
            try
            {
                var customer = await this.customerService.GetCustomerByIdAsync(customerId);
                await this.customerService.DeleteCustomerAsync(customer);
                return Ok(customer);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }
    }
}

