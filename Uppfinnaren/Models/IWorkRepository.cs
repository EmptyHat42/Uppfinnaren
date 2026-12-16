namespace Uppfinnaren.Models;

public interface IWorkRepository
{
    IEnumerable<WorkList> AllWorkLists { get; }
    WorkList? GetWorkListById(int workListId);
    IEnumerable<Work> AllWork { get; }
    Work? GetWorkById(int workId);
}
