using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ASPNETCORE.Data;
using ASPNETCORE.Models;

namespace ASPNETCORE.Controllers;

public class RentalController : Controller 
{
    private readonly ApplicationDbContext _context;

    public RentalController(ApplicationDbContext context)
    {
        _context = context;
    }

    // ==========================================
    // CÂU 3: TRANG LẬP ĐƠN THUÊ SÁCH
    // ==========================================

    // GET: Rental/Create
    public async Task<IActionResult> Create()
    {
        var model = new RentalViewModel
        {
            Customers = new SelectList(await _context.Customers.ToListAsync(), "CustomerID", "FullName"),
            ComicBooks = new SelectList(await _context.ComicBooks.ToListAsync(), "ComicBookID", "Title")
        };
        
        // Ép buộc chỉ định đường dẫn tuyệt đối để tránh lỗi bộ nhớ cache của .NET 8
        return View("~/Views/Rental/Create.cshtml", model);
    }

    // POST: Rental/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RentalViewModel model)
    {
        if (ModelState.IsValid)
        {
            var book = await _context.ComicBooks.FindAsync(model.SelectedComicBookID);
            if (book != null)
            {
                // 1. Lưu thông tin vào bảng Rentals
                var rental = new Rental
                {
                    CustomerID = model.SelectedCustomerID,
                    RentalDate = DateTime.Now,
                    ReturnDate = model.ReturnDate,
                    Status = "Đang thuê"
                };
                _context.Rentals.Add(rental);
                await _context.SaveChangesAsync(); // Lưu trước để tự sinh và lấy được RentalID

                // 2. Lưu chi tiết vào bảng RentalDetails
                var detail = new RentalDetail
                {
                    RentalID = rental.RentalID,
                    ComicBookID = book.ComicBookID,
                    Quantity = model.Quantity,
                    PricePerDay = book.PricePerDay
                };
                _context.RentalDetails.Add(detail);
                await _context.SaveChangesAsync();

                // Lưu xong chuyển hướng thẳng sang trang Báo cáo để xem kết quả
                return RedirectToAction(nameof(Report));
            }
        }
        
        // Nếu dữ liệu lỗi, nạp lại dữ liệu Dropdown và hiển thị lại trang tạo đơn
        model.Customers = new SelectList(await _context.Customers.ToListAsync(), "CustomerID", "FullName");
        model.ComicBooks = new SelectList(await _context.ComicBooks.ToListAsync(), "ComicBookID", "Title");
        
        // Ép buộc chỉ định đường dẫn tuyệt đối khi hiển thị lại form lỗi
        return View("~/Views/Rental/Create.cshtml", model);
    }

    // ==========================================
    // CÂU 4: TRANG XUẤT BÁO CÁO THỐNG KÊ
    // ==========================================
    
    // GET: Rental/Report
    public async Task<IActionResult> Report(DateTime? startDate, DateTime? endDate)
    {
        var query = _context.RentalDetails
            .Include(d => d.Rental)
                .ThenInclude(r => r!.Customer)
            .Include(d => d.ComicBook)
            .AsQueryable();

        // Lọc theo ngày bắt đầu nếu có nhập
        if (startDate.HasValue)
        {
            query = query.Where(d => d.Rental!.RentalDate >= startDate.Value);
        }

        // Lọc theo ngày kết thúc nếu có nhập
        if (endDate.HasValue)
        {
            query = query.Where(d => d.Rental!.RentalDate <= endDate.Value);
        }

        var reportData = await query.OrderBy(d => d.Rental!.RentalDate).ToListAsync();
        
        // Truyền lại ngày đã chọn sang View để giữ trạng thái trên ô Input Date
        ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
        ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");
        
        // Ép buộc chỉ định đường dẫn tuyệt đối để hiển thị trang báo cáo
        return View("~/Views/Rental/Report.cshtml", reportData);
    }
}