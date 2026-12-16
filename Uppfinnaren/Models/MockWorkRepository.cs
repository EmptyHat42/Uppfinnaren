

namespace Uppfinnaren.Models;

public class MockWorkRepository : IWorkRepository
{
    public IEnumerable<WorkList> AllWorkLists =>
        new List<WorkList>
        {
            new WorkList {WorkListId = 1, WorkListName = "MockList"}
        };
    public WorkList? GetWorkListById(int workListId) => AllWorkLists.FirstOrDefault(w => w.WorkListId == workListId);

    public IEnumerable<Work> AllWork =>
        new List<Work>
    {
        new Work { WorkId = 1, WorkName = "Robot", WorkImage = "img/Player_front_idle.gif" },
        new Work { WorkId = 2, WorkName = "Slime", WorkImage = "img/Blue_Slime_Idle.gif" },
        new Work { WorkId = 3, WorkName = "Bee", WorkImage = "img/Pixel_Bee_Resize.png" }
    };

    public Work? GetWorkById(int workId) => AllWork.FirstOrDefault(w => w.WorkId == workId);

}
