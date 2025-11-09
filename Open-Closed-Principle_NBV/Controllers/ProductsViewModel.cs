using Open_Closed_Principle_NBV.Models;

namespace Open_Closed_Principle_NBV.Controllers
{
    public class ProductsViewModel
    {
        // This will hold the list of products displayed in the table
        public List<Product> Products { get; set; } = new List<Product>();

        // This will be bound to the "Add Product" form
        public Product NewProduct { get; set; } // You can remove the nullable '?' now

        // Add a constructor to initialize NewProduct
        public ProductsViewModel()
        {
            NewProduct = new Product();
        }
    }
}
