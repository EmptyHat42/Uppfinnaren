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
        return View(_workRepository.AllWorkLists);
    }
    // Get data from both work and work lists and show view depending on Id //
    public IActionResult Category(int id)
    {
        // //
        var workList = _workRepository.GetWorkListById(id);

        // Check if id exists in worklist otherwise go to not found page //
        if (workList == null)
        {
            return NotFound("Nice try but this category does not exist");
        }


        var works = _workRepository.AllWork.Where(w => w.WorkListId == id);
        var viewModel = new CategoryViewModel
        {
            WorkList = workList,
            Works = works
        };

        return View(viewModel);
    }
}
