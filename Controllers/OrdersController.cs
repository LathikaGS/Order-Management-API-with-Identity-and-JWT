using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderManagementApi.Data;
using OrderManagementApi.Models;

namespace OrderManagementApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public OrdersController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpPost]
        public IActionResult CreateOrder(OrderCreateDto dto)
        {
            var order = new Order
            {
                ProductName = dto.ProductName,
                Quantity = dto.Quantity,
                UnitPrice = dto.UnitPrice,
                TotalAmount = dto.Quantity * dto.UnitPrice,
                UserName = User.Identity.Name
            };

            _db.Orders.Add(order);
            _db.SaveChanges();
            return Ok(order);
        }

        [HttpGet]
        public IActionResult GetMyOrders()
        {
            var userName = User.Identity.Name;
            var orders = _db.Orders.Where(o => o.UserName == userName).ToList();
            return Ok(orders);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var user = User.Identity.Name;
            var order = _db.Orders.FirstOrDefault(o => o.Id == id && o.UserName == user);

            if (order == null) return NotFound();

            return Ok(order);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateOrder(int id, OrderUpdateDto dto)
        {
            var user = User.Identity.Name;
            var order = _db.Orders.FirstOrDefault(o => o.Id == id && o.UserName == user);

            if (order == null) return NotFound();

            order.ProductName = dto.ProductName;
            order.Quantity = dto.Quantity;
            order.UnitPrice = dto.UnitPrice;
            order.TotalAmount = dto.Quantity * dto.UnitPrice;

            _db.SaveChanges();
            return Ok(order);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteOrder(int id)
        {
            var user = User.Identity.Name;
            var order = _db.Orders.FirstOrDefault(o => o.Id == id && o.UserName == user);

            if (order == null) return NotFound();

            _db.Orders.Remove(order);
            _db.SaveChanges();

            return Ok("Order deleted successfully");
        }
    }
}
