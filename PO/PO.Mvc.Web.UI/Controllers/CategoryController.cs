using Microsoft.AspNetCore.Mvc;
using PO.Application.Contracts;
using PO.Entities;

namespace PO.Mvc.Web.UI.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICommonRepository<Category> _repository;

        public CategoryController(
            ICommonRepository<Category> repository)
        {
            _repository = repository;
        }

        // Display all categories
        public async Task<IActionResult> Index()
        {
            var categories = await _repository.GetAllAsync();

            return View(categories);
        }

        // Display Create page
        public IActionResult Create()
        {
            return View();
        }

        // Insert category
        [HttpPost]
        public async Task<IActionResult> Create(Category category)
        {
            if (ModelState.IsValid)
            {
                await _repository.InsertAsync(category);
                await _repository.SaveChangesAsync();

                return RedirectToAction("Index");
            }

            return View(category);
        }

        // Display Edit page
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _repository.GetDetailsAsync(id);

            if (category == null)
                return NotFound();

            return View(category);
        }

        // Update category
        [HttpPost]
        public async Task<IActionResult> Edit(Category category)
        {
            if (ModelState.IsValid)
            {
                await _repository.UpdateAsync(category);
                await _repository.SaveChangesAsync();

                return RedirectToAction("Index");
            }

            return View(category);
        }

        // Delete category
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _repository.GetDetailsAsync(id);

            if (category == null)
                return NotFound();

            await _repository.DeleteAsync(category);
            await _repository.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}
