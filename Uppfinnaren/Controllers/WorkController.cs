using Microsoft.AspNetCore.Mvc;
using Uppfinnaren.Models;

namespace Uppfinnaren.Controllers;

public class WorkController : Controller
{
    private readonly IWorkRepository _workRepository;

    public WorkController(IWorkRepository workRepository)
    {
        _workRepository = workRepository;
    }
    // Changes the URL to say URL/Work instead of URL/Work/Work //
    [HttpGet("/Work")]
    public IActionResult Work()
    {
        // Get data from list of work categories and show view //
        return View(_workRepository.AllWorkCategories);
    }
    // Get data from both work and work categories and show view depending on Id //
    // Takes Slug from WorkCategory.cs adds it to the URL //
    [HttpGet("/Work/{id:int}/{Slug}")]
    public IActionResult Category(int id)
    {
        // Get the category //
        var workCategory = _workRepository.GetWorkCategoryById(id);

        // Check if category exists, if not, return 404 //
        if (workCategory == null)
        {
            return NotFound("Nice try but this category does not exist");
        }

        // Get all work belonging to the selected category and populate CategoryViewModel //
        var works = _workRepository.AllWork.Where(w => w.WorkCategoryId == id);
        var viewModel = new CategoryViewModel
        {
            WorkCategory = workCategory,
            Works = works
        };

        return View(viewModel);
    }
}
