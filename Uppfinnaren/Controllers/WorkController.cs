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

    public IActionResult Work()
    {
        // Get data from list of work categories and show view //
        return View(_workRepository.AllWorkCategories);
    }
    // Get data from both work and work lists and show view depending on Id //
    public IActionResult Category(int id)
    {
        // Get the category //
        var workCategory = _workRepository.GetWorkCategoryById(id);

        // Check if id exists in WorkCategory otherwise go to not found page //
        if (workCategory == null)
        {
            return NotFound("Nice try but this category does not exist");
        }


        var works = _workRepository.AllWork.Where(w => w.WorkCategoryId == id);
        var viewModel = new CategoryViewModel
        {
            WorkCategory = workCategory,
            Works = works
        };

        return View(viewModel);
    }
}
