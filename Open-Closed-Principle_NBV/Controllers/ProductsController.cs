using Microsoft.AspNetCore.Mvc;
using Open_Closed_Principle_NBV.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using static Open_Closed_Principle_NBV.Filtering.ProductFilters;

namespace Open_Closed_Principle_NBV.Controllers
{
    public class ProductsController : Controller
    {
        // Use a static list to persist data across requests for this demo.
        // In a real application, you would use a database.
        private static readonly List<Product> _products = new List<Product>
        {
            new Product("Apple", Color.Green, Size.Small),
            new Product("Tree", Color.Green, Size.Large),
            new Product("House", Color.Blue, Size.Large),
            new Product("Car", Color.Red, Size.Medium),
            new Product("Shirt", Color.Blue, Size.Medium)
        };

        private readonly IFilter<Product> _betterFilter = new BetterFilter();

        // GET: /Products/
        // This action handles displaying the page and filtering the product list.
        public IActionResult Index(string? filterColor, string? filterSize)
        {
            IEnumerable<Product> filteredProducts = _products;

            // Apply filters based on query parameters
            bool hasColorFilter = !string.IsNullOrEmpty(filterColor);
            bool hasSizeFilter = !string.IsNullOrEmpty(filterSize);

            if (hasColorFilter && hasSizeFilter)
            {
                var colorSpec = new ColorSpecification((Color)Enum.Parse(typeof(Color), filterColor!, true));
                var sizeSpec = new SizeSpecification((Size)Enum.Parse(typeof(Size), filterSize!, true));
                var andSpec = new AndSpecification<Product>(colorSpec, sizeSpec);
                filteredProducts = _betterFilter.Filter(_products, andSpec);
            }
            else if (hasColorFilter)
            {
                var colorSpec = new ColorSpecification((Color)Enum.Parse(typeof(Color), filterColor!, true));
                filteredProducts = _betterFilter.Filter(_products, colorSpec);
            }
            else if (hasSizeFilter)
            {
                var sizeSpec = new SizeSpecification((Size)Enum.Parse(typeof(Size), filterSize!, true));
                filteredProducts = _betterFilter.Filter(_products, sizeSpec);
            }

            // Create the ViewModel and pass it to the View
            var viewModel = new ProductsViewModel
            {
                Products = filteredProducts.ToList()
            };

            return View(viewModel);
        }

        // POST: /Products/Add
        // This action handles the form submission for adding a new product.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(ProductsViewModel viewModel)
        {
            if (ModelState.IsValid && viewModel.NewProduct != null)
            {
                // In a real app, you would validate the NewProduct model here.
                _products.Add(viewModel.NewProduct);
            }

            // Redirect back to the Index page to show the updated list.
            // This follows the Post-Redirect-Get (PRG) pattern.
            return RedirectToAction(nameof(Index));
        }
    }
}
