namespace Uppfinnaren.Models;

public class WorkCategory
{
    // Object structure for WorkCategory //
    public int WorkCategoryId { get; set; }
    public string WorkCategoryName { get; set; } = string.Empty;
    public string WorkCategoryImage {  get; set; } = string.Empty;
    // Slug takes the category name, makes it lowercase and replaces spaces with dashes if they exist //
    public string Slug => WorkCategoryName.ToLowerInvariant().Replace(" ", "-");
}
