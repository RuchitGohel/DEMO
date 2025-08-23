using System;

namespace ONLINE_JEWELERRY.Models
{
    public class CartItem
    {
        public int CartID { get; set; }
        public int UserID { get; set; }
        public int ProductID { get; set; }
        public int Quantity { get; set; }
        public DateTime AddedDate { get; set; }
        
        // Navigation properties
        public Product Product { get; set; }
        public User User { get; set; }
    }
}
