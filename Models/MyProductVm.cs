namespace LocalBazar.Models;

public class MyProductViewModel
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string ImageUrl { get; set; }
    public decimal Price { get; set; }
    public int AvailableQuantity { get; set; }
    public string CategoryName { get; set; }
    public bool IsActive { get; set; }
    public string  Description { get; set; }
}
