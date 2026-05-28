using Microsoft.AspNetCore.Mvc;
using SupermarketDebtAPI.DTOs;
using SupermarketDebtAPI.ViewModels;
using SupermarketDebtAPI.Service;

namespace SupermarketDebtAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {
        private readonly CustomerService _customerService;

        public CustomerController(CustomerService customerService)
        {
            _customerService = customerService;
        }

        // GET: api/customer
        [HttpGet]
        public ActionResult<IEnumerable<CustomerViewModel>> GetAll()
        {
            var customers = _customerService.GetAllCustomers();
            return Ok(customers);
        }

        // GET: api/customer/{id}
        [HttpGet("{id}")]
        public ActionResult<CustomerViewModel> GetById(int id)
        {
            var customer = _customerService.GetCustomerById(id);
            if (customer == null) return NotFound();
            return Ok(customer);
        }

        // POST: api/customer
        [HttpPost]
        public ActionResult<CustomerViewModel> Create(CustomerDto dto)
        {
            var customer = _customerService.AddCustomer(dto);
            return CreatedAtAction(nameof(GetById), new { id = customer.Id }, customer);
        }

        // GET: api/customer/debt/{amount}
        [HttpGet("debt/{amount}")]
        public ActionResult<IEnumerable<CustomerViewModel>> GetCustomersWithHighDebt(decimal amount)
        {
            var result = _customerService.GetCustomersWithHighDebt(amount);
            return Ok(result);
        }
    }
}
