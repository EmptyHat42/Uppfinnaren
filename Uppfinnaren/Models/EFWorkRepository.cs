namespace Uppfinnaren.Models;

public class EFWorkRepository : IWorkRepository
{   
    private readonly AppDbContext _appDbContext;

    public EFWorkRepository(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public IEnumerable<WorkCategory> AllWorkCategories => _appDbContext.WorkCategories;
    public WorkCategory? GetWorkCategoryById(int workCategoryId) => AllWorkCategories.FirstOrDefault(w => w.WorkCategoryId == workCategoryId);
    public IEnumerable<Work> AllWork => _appDbContext.Works;
    public Work? GetWorkById(int workId) => AllWork.FirstOrDefault(w => w.WorkId == workId);
}
