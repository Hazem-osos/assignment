using Microsoft.AspNetCore.Mvc;
using MyMvcApp.Interfaces;
using MyMvcApp.Models;

namespace MyMvcApp.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICategoryRepository _categoryRepo;

        public CategoryController(ICategoryRepository categoryRepo)
        {
            _categoryRepo = categoryRepo;
        }

        // ─────────────────────────────────────────────────────────────────
        // ENDPOINT 1 ─ GET /Category  →  List all categories
        // ─────────────────────────────────────────────────────────────────
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var categories = await _categoryRepo.GetAllAsync();
            return View(categories);
        }

        // ─────────────────────────────────────────────────────────────────
        // ENDPOINT 2 ─ GET /Category/Details/{id}  →  View single category
        // ─────────────────────────────────────────────────────────────────
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var category = await _categoryRepo.GetByIdAsync(id);
            if (category is null)
                return NotFound();

            return View(category);
        }

        // ─────────────────────────────────────────────────────────────────
        // ENDPOINT 3a ─ GET /Category/Create  →  Show create form
        // ─────────────────────────────────────────────────────────────────
        [HttpGet]
        public IActionResult Create()
        {
            return View(new Category());
        }

        // ─────────────────────────────────────────────────────────────────
        // ENDPOINT 3b ─ POST /Category/Create  →  Submit create form
        // ─────────────────────────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Description")] Category category)
        {
            if (!ModelState.IsValid)
                return View(category);

            await _categoryRepo.CreateAsync(category);
            TempData["Success"] = $"Category '{category.Name}' created successfully.";
            return RedirectToAction(nameof(Index));
        }

        // ─────────────────────────────────────────────────────────────────
        // ENDPOINT 4a ─ GET /Category/Edit/{id}  →  Show edit form
        // ─────────────────────────────────────────────────────────────────
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _categoryRepo.GetByIdAsync(id);
            if (category is null) return NotFound();
            return View(category);
        }

        // ─────────────────────────────────────────────────────────────────
        // ENDPOINT 4b ─ POST /Category/Edit/{id}  →  Submit edit form
        // ─────────────────────────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description")] Category category)
        {
            if (id != category.Id) return BadRequest();

            if (!ModelState.IsValid)
                return View(category);

            var updated = await _categoryRepo.UpdateAsync(id, category);
            if (updated is null) return NotFound();

            TempData["Success"] = $"Category '{category.Name}' updated.";
            return RedirectToAction(nameof(Index));
        }

        // ─────────────────────────────────────────────────────────────────
        // ENDPOINT 5 ─ POST /Category/Delete/{id}  →  Delete a category
        // ─────────────────────────────────────────────────────────────────
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var deleted = await _categoryRepo.DeleteAsync(id);
            TempData[deleted ? "Success" : "Error"] = deleted
                ? "Category deleted."
                : "Category not found or has linked products.";

            return RedirectToAction(nameof(Index));
        }
    }
}
