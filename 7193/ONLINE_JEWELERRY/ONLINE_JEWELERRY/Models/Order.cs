using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ONLINE_JEWELERRY.Models
{
    public class Order
    {
        public int OrderID { get; set; }
        public int UserID { get; set; }
        public DateTime OrderDate { get; set; }
        
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Total amount must be greater than 0")]
        public decimal TotalAmount { get; set; }
        
        [StringLength(50)]
        public string Status { get; set; }
        
        [StringLength(500)]
        public string ShippingAddress { get; set; }
        
        [StringLength(50)]
        public string PaymentMethod { get; set; }
        
        [StringLength(50)]
        public string PaymentStatus { get; set; }
        
        // Navigation properties
        public User User { get; set; }
        public List<OrderDetail> OrderDetails { get; set; }
    }
}
