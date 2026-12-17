using Microsoft.EntityFrameworkCore;

namespace Uppfinnaren.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base (options)
    {
        this.Database.EnsureCreated();
    }
    // One DbSet for categories and one for work //
    public DbSet<WorkCategory> WorkCategories { get; set; } = null!;
    public DbSet<Work> Works { get; set; } = null!;

    // Create the InMemory Database with predefined work and categories //
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<WorkCategory>().HasData(
            new WorkCategory { WorkCategoryId = 1, WorkCategoryName = "Pixel Art", WorkCategoryImage = "~/img/pixelart/pixelartlistimg.png" },
            new WorkCategory { WorkCategoryId = 2, WorkCategoryName = "Knitting", WorkCategoryImage = "~/img/knitting/knittinglistimg.jpg" },
            new WorkCategory { WorkCategoryId = 3, WorkCategoryName = "Blacksmithing", WorkCategoryImage = "~/img/blacksmithing/blacksmithlistimg.jpg" },
            new WorkCategory { WorkCategoryId = 4, WorkCategoryName = "Leatherworking", WorkCategoryImage = "~/img/leatherworking/leatherworkinglistimg.jpg" },
            new WorkCategory { WorkCategoryId = 5, WorkCategoryName = "Breadmaking", WorkCategoryImage = "~/img/breadmaking/breadmakinglistimg.jpg" }
        );
        modelBuilder.Entity<Work>().HasData(
            new Work { WorkId = 1, WorkCategoryId = 1, WorkName = "Pixel Slime", WorkImage = "~/img/pixelart/Blue_Slime_Idle_x10.gif"},
            new Work { WorkId = 2, WorkCategoryId = 1, WorkName = "Pixel Osty", WorkImage = "~/img/pixelart/Osty_STS2_5x.png" },
            new Work { WorkId = 3, WorkCategoryId = 1, WorkName = "Pixel Bee", WorkImage = "~/img/pixelart/Pixel_Bee_Resize.png" },
            new Work { WorkId = 4, WorkCategoryId = 1, WorkName = "Pixel Robot", WorkImage = "~/img/pixelart/Player_front_idle.gif" },
            new Work { WorkId = 5, WorkCategoryId = 2, WorkName = "White Shawl", WorkImage = "~/img/knitting/whiteshawl.jpg" },
            new Work { WorkId = 6, WorkCategoryId = 2, WorkName = "Yellow Shawl", WorkImage = "~/img/knitting/yellowshawl.jpg" },
            new Work { WorkId = 7, WorkCategoryId = 2, WorkName = "Tanktop", WorkImage = "~/img/knitting/tanktop.jpg" },
            new Work { WorkId = 8, WorkCategoryId = 2, WorkName = "Fingerless Gloves", WorkImage = "~/img/knitting/fingerlessgloves.jpg" },
            new Work { WorkId = 9, WorkCategoryId = 3, WorkName = "Tomas Knife", WorkImage = "~/img/blacksmithing/tomasknife.jpg" },
            new Work { WorkId = 10, WorkCategoryId = 3, WorkName = "Gabriel Knife", WorkImage = "~/img/blacksmithing/gabrielknife.jpg" },
            new Work { WorkId = 11, WorkCategoryId = 3, WorkName = "Dagger", WorkImage = "~/img/blacksmithing/dagger.jpg" },
            new Work { WorkId = 12, WorkCategoryId = 3, WorkName = "Saber", WorkImage = "~/img/blacksmithing/saber.jpg" },
            new Work { WorkId = 13, WorkCategoryId = 4, WorkName = "Baby Shoes", WorkImage = "~/img/leatherworking/babyshoes.jpg" },
            new Work { WorkId = 14, WorkCategoryId = 4, WorkName = "Black Shoes", WorkImage = "~/img/leatherworking/blackshoes.jpg" },
            new Work { WorkId = 15, WorkCategoryId = 4, WorkName = "Brown Shoes", WorkImage = "~/img/leatherworking/brownshoes.jpg" },
            new Work { WorkId = 16, WorkCategoryId = 4, WorkName = "Satchel", WorkImage = "~/img/leatherworking/satchel.jpg" },
            new Work { WorkId = 17, WorkCategoryId = 5, WorkName = "Bagels", WorkImage = "~/img/breadmaking/bagels.jpg" },
            new Work { WorkId = 18, WorkCategoryId = 5, WorkName = "Two Loaves", WorkImage = "~/img/breadmaking/twoloaves.jpg" },
            new Work { WorkId = 19, WorkCategoryId = 5, WorkName = "Three Loaves", WorkImage = "~/img/breadmaking/threeloaves.jpg" },
            new Work { WorkId = 20, WorkCategoryId = 5, WorkName = "Four Loaves", WorkImage = "~/img/breadmaking/fourloaves.jpg" }
        );
    }
}
