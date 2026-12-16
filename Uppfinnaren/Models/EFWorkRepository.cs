namespace Uppfinnaren.Models;

public class EFWorkRepository : IWorkRepository
{   
    private readonly AppDbContext _appDbContext;

    public EFWorkRepository(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public IEnumerable<WorkList> AllWorkLists => _appDbContext.WorkLists;
    public WorkList? GetWorkListById(int workListId) => AllWorkLists.FirstOrDefault(w => w.WorkListId == workListId);
    public IEnumerable<Work> AllWork => _appDbContext.Works;
    public Work? GetWorkById(int workId) => AllWork.FirstOrDefault(w => w.WorkId == workId);
}
