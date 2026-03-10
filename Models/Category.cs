using System.ComponentModel.DataAnnotations;

namespace ProductCategoryCRUD.Models
{
    public class Category
    {
        [Key]
        public int CategoryID { get; set; }
        [Required(ErrorMessage = "Phai nhap ten danh muc san pham")]
        public string? CategoryName { get; set; }
        //Thuoc tinh dieu huong (1 Category co nhieu Product)
        public List<Product>? Products { get; set; }
    }
}