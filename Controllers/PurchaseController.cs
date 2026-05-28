using Microsoft.AspNetCore.Mvc;
using SupermarketDebtAPI.DTOs;
using SupermarketDebtAPI.Service;
using SupermarketDebtAPI.ViewModels;

namespace SupermarketDebtAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PurchaseController : ControllerBase
    {
        private readonly PurchaseService _purchaseService;

        public PurchaseController(PurchaseService purchaseService)
        {
            _purchaseService = purchaseService;
        }

        //// POST: api/purchase
        //[HttpPost]
        //public ActionResult<PurchaseViewModel> Create(PurchaseDto dto)
        //{
        //    var result = _purchaseService.CreatePurchase(dto);
        //    if (result == null) return BadRequest("Product not found or invalid data.");
        //    return CreatedAtAction(nameof(GetByCustomer), new { customerId = dto.CustomerId }, result);
        //}

        // GET: api/purchase/customer/{customerId}
        [HttpGet("customer/{customerId}")]
        public ActionResult<IEnumerable<PurchaseViewModel>> GetByCustomer(int customerId)
        {
            var purchases = _purchaseService.GetPurchasesByCustomer(customerId);
            if (!purchases.Any()) return NotFound("No purchases found for this customer.");
            return Ok(purchases);
        }

        // GET: api/purchase/customer/{customerId}
        [HttpGet("customerWithPurchases/{customerId}")]
        public ActionResult<CustomerPurchasesViewModel> GetCustomerWithPurchases(int customerId)
        {
            var result = _purchaseService.GetCustomerWithPurchases(customerId);
            if (result == null) return NotFound("Customer not found.");
            return Ok(result);
        }

        // POST: api/purchase/bulk
        [HttpPost("bulk")]
        public ActionResult<CustomerPurchasesViewModel> CreateBulk([FromBody] BulkPurchaseDto dto)
        {
            var result = _purchaseService.CreateBulkPurchases(dto);
            if (result == null) return BadRequest("Customer not found or invalid data.");
            return Ok(result);
        }
      
   
    
    
    }

}
