using Microsoft.AspNetCore.Mvc;
using ASPNETCORE.Data;
using ASPNETCORE.Models;

namespace ASPNETCORE.Controllers;

public class CustomersController : Controller
{
    private readonly ApplicationDbContext _context;

    public CustomersController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Customer customer)
    {
        if (ModelState.IsValid)
        {
            customer.Registration = DateTime.Now; // Tự động lấy giờ hiện tại khi đăng ký
            _context.Add(customer);
            await _context.SaveChangesAsync();
            return RedirectToAction("Create", "Rentals"); // Đăng ký xong chuyển thẳng qua trang tạo đơn thuê
        }
        return View(customer);
    }
}