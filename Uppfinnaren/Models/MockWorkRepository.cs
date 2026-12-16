

namespace Uppfinnaren.Models;

public class MockWorkRepository : IWorkRepository
{
    // Mock repository, was only used in v 1.0 //
    public IEnumerable<WorkCategory> AllWorkCategories =>
        new List<WorkCategory>
        {
            new WorkCategory {WorkCategoryId = 1, WorkCategoryName = "MockList"}
        };
    public WorkCategory? GetWorkCategoryById(int workCategoryId) => AllWorkCategories.FirstOrDefault(w => w.WorkCategoryId == workCategoryId);

    public IEnumerable<Work> AllWork =>
        new List<Work>
    {
        new Work { WorkId = 1, WorkName = "Robot", WorkImage = "img/Player_front_idle.gif" },
        new Work { WorkId = 2, WorkName = "Slime", WorkImage = "img/Blue_Slime_Idle.gif" },
        new Work { WorkId = 3, WorkName = "Bee", WorkImage = "img/Pixel_Bee_Resize.png" }
    };

    public Work? GetWorkById(int workId) => AllWork.FirstOrDefault(w => w.WorkId == workId);

}
