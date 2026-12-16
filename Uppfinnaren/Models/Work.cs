namespace Uppfinnaren.Models;

public class Work
{
    // Object structure for Work //
    public int WorkId { get; set; }
    public int WorkCategoryId { get; set; }
    public string WorkName { get; set; } = string.Empty;
    public string WorkImage { get; set; } = string.Empty;
}