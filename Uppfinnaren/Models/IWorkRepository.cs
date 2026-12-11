namespace Uppfinnaren.Models
{
    public interface IWorkRepository
    {
        IEnumerable<Work> AllWork { get; }
        Work? GetWorkById(int workId);
    }
}
