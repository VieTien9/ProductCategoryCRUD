using Microsoft.AspNetCore.Mvc;
using ProductCategoryCRUD.Models;  //Nguyễn Việt Tiến K23G

namespace ProductCategoryCRUD.Controllers
{
    public class CategoryController : Controller
    {
        //Gia lap csdl
        private static List<Category> categories = new List<Category>
        {
            new Category { CategoryID = 1, CategoryName = "Electronics" },
            new Category { CategoryID = 2, CategoryName = "Books" },
            new Category { CategoryID = 3, CategoryName = "Clothing" }
        };
        public IActionResult Index(string search)
        {                                                                                   
            var result = categories;

            if (!string.IsNullOrEmpty(search))
            {
                result = categories
                        .Where(c => c.CategoryName.Contains(search))
                        .ToList();
            }

            return View(result);
        }
        //action: create
        public IActionResult Create()
        {
            return View();
        }
        //HttpPost
        [HttpPost]
        public IActionResult Create(Category category)
        {
            if (ModelState.IsValid)
            {
                categories.Add(category);
            }
            return RedirectToAction("Index");
        }
        public IActionResult Edit(int id)
        {
            var category = categories.FirstOrDefault(c => c.CategoryID == id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }
        [HttpPost]
        public IActionResult Edit(Category updatedCategory)
        {
            var category = categories.FirstOrDefault(c => c.CategoryID == updatedCategory.CategoryID);

            if (category != null)
            {
                category.CategoryName = updatedCategory.CategoryName;
            }

            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        {
            var category = categories.FirstOrDefault(c => c.CategoryID == id);

            if (category != null)
            {
                categories.Remove(category);
            }

            return RedirectToAction("Index");
        }
        public IActionResult Details(int id)
        {
            var category = categories.FirstOrDefault(c => c.CategoryID == id);

            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }
    }
}