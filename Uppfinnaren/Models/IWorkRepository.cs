namespace Uppfinnaren.Models;

public interface IWorkRepository
{
    IEnumerable<WorkCategory> AllWorkCategories { get; }
    WorkCategory? GetWorkCategoryById(int workCategoryId);
    IEnumerable<Work> AllWork { get; }
    Work? GetWorkById(int workId);
}
