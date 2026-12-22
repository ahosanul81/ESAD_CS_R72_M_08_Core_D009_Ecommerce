using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ESAD_CS_R72_M_08_Core_D009_Ecommerce.Models
{
    public class AppUser
    {
        public int Id { get; set; }
        [Required,StringLength(50),Display(Name = "User Name")]
        public string UserName { get; set; } = string.Empty;
        [Required,StringLength(50)]
        public string Password { get; set; } = string.Empty;
        public int Role { get; set; }
        public bool IsActive { get; set; }
    }
    public class Product
    {
        public int Id { get; set; }
        [Required, StringLength(50), Display(Name = "Name")]
        public string Name { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public double Price { get; set; }
        public double Quantity { get; set; }
        public List<SalesItem> SalesItems { get; set; } = new List<SalesItem>();

    }
    public class Customer
    {
        public int Id { get; set; }
        [Required, StringLength(50), Display(Name = "Name")]
        public string Name { get; set; } = string.Empty;
        [StringLength(50), Display(Name = "Mobile No")]
        public string Mobile { get; set; } = string.Empty;
        [StringLength(150), Display(Name = "Address")]
        public string Address { get; set; } = string.Empty;
        public List<SalesOrder> SalesOrders { get; set; } = new List<SalesOrder>();

    }
    public class SalesOrder
    {
        public int Id { get; set; }
        public string OrderNo { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        [ForeignKey("Customer")]
        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }
        public List<SalesItem> SalesItems { get; set; } = new List<SalesItem>();

    }
    public class SalesItem
    {
        public int Id { get; set; }
        [ForeignKey("SalesOrder")]
        public int SalesOrderId { get; set; }
        public SalesOrder? SalesOrder { get; set; }

        public double UnitPrice { get; set; }
        public double Quantity { get; set; }
        [ForeignKey("Product")]
        public int ProductId { get; set; }
        public Product? Product { get; set; }

    }
    public class ShopDbContext:DbContext
    {
        public ShopDbContext(DbContextOptions<ShopDbContext> options):base(options)
        {
            
        }
        public DbSet<AppUser> AppUsers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<SalesOrder> SalesOrders { get; set; }
        public DbSet<SalesItem> SalesItems { get; set; }
    }
}
