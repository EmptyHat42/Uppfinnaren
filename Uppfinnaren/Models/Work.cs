namespace Uppfinnaren.Models;

public class Work
{
    public int WorkId { get; set; }
    public int WorkListId { get; set; }
    public string WorkName { get; set; } = string.Empty;
    public string WorkImage { get; set; } = string.Empty;
}