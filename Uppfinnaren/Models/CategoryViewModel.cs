namespace Uppfinnaren.Models;

public class CategoryViewModel
{
    public WorkCategory WorkCategory { get; set; } = null!;
    public IEnumerable<Work> Works { get; set; } = [];
}
