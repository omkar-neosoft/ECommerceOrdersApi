using ECommerceOrdersApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceOrdersApi.Controllers {
    [ApiController]
    [Route("order")]
    public class OrdersController : ControllerBase {
        [HttpPost]
        public IActionResult CreateOrder([FromBody] OrderRequestDto request) {
            var errors = new List<string>();

            // Basic validations
            if (request.OrderDate == default)
                errors.Add("OrderDate is required.");

            if (request.Products == null || !request.Products.Any())
                errors.Add("At least one product is required.");

            if (request.Products != null) {
                foreach (var (product, index) in request.Products.Select((p, i) => (p, i))) {
                    if (string.IsNullOrWhiteSpace(product.ProductCode))
                        errors.Add($"Product[{index}]: ProductCode is required.");

                    if (product.PricePerUnit <= 0)
                        errors.Add($"Product[{index}]: PricePerUnit must be greater than zero.");

                    if (product.Quantity <= 0)
                        errors.Add($"Product[{index}]: Quantity must be greater than zero.");
                }
            }

            // Calculate total
            decimal calculatedTotal = request.Products?
                .Sum(p => p.PricePerUnit * p.Quantity) ?? 0;

            if (request.InvoicePrice <= 0)
                errors.Add("InvoicePrice must be greater than zero.");
            else if (calculatedTotal != request.InvoicePrice)
                errors.Add($"InvoicePrice mismatch. Expected: {calculatedTotal}");

            // If validation failed
            if (errors.Any())
                return BadRequest(new {
                    Errors = errors
                });

            // Generate random order number
            var random = new Random();
            int orderNumber = random.Next(1, 100000);

            return Ok(new {
                OrderNumber = orderNumber,
                Message = "Order created successfully"
            });
        }
    }
}
