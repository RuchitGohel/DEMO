using System;
using System.ComponentModel.DataAnnotations;

namespace ONLINE_JEWELERRY.Models
{
    public class Product
    {
        public int ProductID { get; set; }
        
        [Required]
        [StringLength(200)]
        public string ProductName { get; set; }
        
        [StringLength(1000)]
        public string Description { get; set; }
        
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }
        
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
        
        [Range(0, int.MaxValue, ErrorMessage = "Stock quantity cannot be negative")]
        public int StockQuantity { get; set; }
        
        public string ImageURL { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
