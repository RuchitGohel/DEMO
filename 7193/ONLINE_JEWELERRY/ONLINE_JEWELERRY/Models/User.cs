using System;
using System.ComponentModel.DataAnnotations;

namespace ONLINE_JEWELERRY.Models
{
    public class User
    {
        public int UserID { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Username { get; set; }
        
        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; }
        
        [Required]
        [StringLength(255)]
        public string Password { get; set; }
        
        [StringLength(50)]
        public string FirstName { get; set; }
        
        [StringLength(50)]
        public string LastName { get; set; }
        
        [StringLength(20)]
        public string Phone { get; set; }
        
        [StringLength(500)]
        public string Address { get; set; }
        
        [StringLength(100)]
        public string City { get; set; }
        
        [StringLength(100)]
        public string State { get; set; }
        
        [StringLength(20)]
        public string ZipCode { get; set; }
        
        [StringLength(100)]
        public string Country { get; set; }
        
        public bool IsAdmin { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
