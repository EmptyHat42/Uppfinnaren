namespace Uppfinnaren.Models;

public class CategoryViewModel
{
    // View Model so we're able to get data from both work and WorkCategory on the same page //
    public WorkCategory WorkCategory { get; set; } = null!;
    public IEnumerable<Work> Works { get; set; } = [];
}
