using Microsoft.AspNetCore.Mvc.Rendering;

namespace ASPNETCORE.Models;

public class RentalViewModel
{
    public int SelectedCustomerID { get; set; }
    public int SelectedComicBookID { get; set; }
    public int Quantity { get; set; }
    public DateTime ReturnDate { get; set; } = DateTime.Now.AddDays(3); // Mặc định hẹn trả sau 3 ngày
    
    public SelectList? Customers { get; set; }
    public SelectList? ComicBooks { get; set; }
}