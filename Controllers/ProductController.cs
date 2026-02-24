using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MyMvcApp.Interfaces;
using MyMvcApp.Models;

namespace MyMvcApp.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductRepository _productRepo;
        private readonly ICategoryRepository _categoryRepo;

        public ProductController(IProductRepository productRepo, ICategoryRepository categoryRepo)
        {
            _productRepo  = productRepo;
            _categoryRepo = categoryRepo;
        }

        // ─────────────────────────────────────────────────────────────────
        // ENDPOINT 1 ─ GET /Product  →  List all products
        // ─────────────────────────────────────────────────────────────────
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var products = await _productRepo.GetAllAsync();
            return View(products);
        }

        // ─────────────────────────────────────────────────────────────────
        // ENDPOINT 2 ─ GET /Product/Details/{id}  →  View single product
        // ─────────────────────────────────────────────────────────────────
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var product = await _productRepo.GetByIdAsync(id);
            if (product is null)
                return NotFound();

            return View(product);
        }

        // ─────────────────────────────────────────────────────────────────
        // ENDPOINT 3a ─ GET /Product/Create  →  Show create form
        // ─────────────────────────────────────────────────────────────────
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await PopulateCategoriesDropdown();
            return View(new Product());
        }

        // ─────────────────────────────────────────────────────────────────
        // ENDPOINT 3b ─ POST /Product/Create  →  Submit create form
        // ─────────────────────────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Description,Price,Stock,CategoryId")] Product product)
        {
            if (!ModelState.IsValid)
            {
                await PopulateCategoriesDropdown(product.CategoryId);
                return View(product);
            }

            await _productRepo.CreateAsync(product);
            TempData["Success"] = $"Product '{product.Name}' created successfully.";
            return RedirectToAction(nameof(Index));
        }

        // ─────────────────────────────────────────────────────────────────
        // ENDPOINT 4a ─ GET /Product/Edit/{id}  →  Show edit form
        // ─────────────────────────────────────────────────────────────────
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _productRepo.GetByIdAsync(id);
            if (product is null)
                return NotFound();

            await PopulateCategoriesDropdown(product.CategoryId);
            return View(product);
        }

        // ─────────────────────────────────────────────────────────────────
        // ENDPOINT 4b ─ POST /Product/Edit/{id}  →  Submit edit form
        // ─────────────────────────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,Price,Stock,CategoryId")] Product product)
        {
            if (id != product.Id) return BadRequest();

            if (!ModelState.IsValid)
            {
                await PopulateCategoriesDropdown(product.CategoryId);
                return View(product);
            }

            var updated = await _productRepo.UpdateAsync(id, product);
            if (updated is null) return NotFound();

            TempData["Success"] = $"Product '{product.Name}' updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // ─────────────────────────────────────────────────────────────────
        // ENDPOINT 5 ─ POST /Product/Delete/{id}  →  Delete a product
        // ─────────────────────────────────────────────────────────────────
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var deleted = await _productRepo.DeleteAsync(id);
            TempData[deleted ? "Success" : "Error"] = deleted
                ? "Product deleted."
                : "Product not found.";

            return RedirectToAction(nameof(Index));
        }

        // ─── Private helper ───────────────────────────────────────────────
        private async Task PopulateCategoriesDropdown(int selectedId = 0)
        {
            var categories = await _categoryRepo.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", selectedId);
        }
    }
}
