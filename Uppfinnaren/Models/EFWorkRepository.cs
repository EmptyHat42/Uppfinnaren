namespace Uppfinnaren.Models;

public class EFWorkRepository : IWorkRepository
{   
    // Constructor to get the database context through DI in program.cs //
    private readonly AppDbContext _appDbContext;
    public EFWorkRepository(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    // Making sure it matches everything needed through our interface //
    // Gets predefined Work and WorkCategories from InMemory Database //
    // Implements functionality to find Work and Work Categories //
    public IEnumerable<WorkCategory> AllWorkCategories => _appDbContext.WorkCategories;
    public WorkCategory? GetWorkCategoryById(int workCategoryId) => AllWorkCategories.FirstOrDefault(w => w.WorkCategoryId == workCategoryId);
    public IEnumerable<Work> AllWork => _appDbContext.Works;
    public Work? GetWorkById(int workId) => AllWork.FirstOrDefault(w => w.WorkId == workId);
}
