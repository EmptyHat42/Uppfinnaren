namespace Uppfinnaren.Models;

public class CategoryViewModel
{
    public WorkList WorkList { get; set; } = null!;
    public IEnumerable<Work> Works { get; set; } = [];
}
