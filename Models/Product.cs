using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
namespace ProductCategoryCRUD.Models
{
    public class Product
    {
        [Key]
        public int ProductID { get; set; }
        [Required]
        public string? ProductName { get; set; }
        [Range(0.01, 1000000, ErrorMessage = "Price must be between 0.01 and 1,000,000.")]
        public decimal ProductPrice { get; set; }
        public string? ProductDescription { get; set; }
        //Khoa ngoai
        [ForeignKey("Category")]
        public int CategoryId;

        //Navingation property - thuoc tinh dieu huong
        public Category? Category { get; set; }
    }
}