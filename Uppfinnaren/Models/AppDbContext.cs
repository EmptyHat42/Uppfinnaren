using Microsoft.EntityFrameworkCore;

namespace Uppfinnaren.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base (options)
    {
        this.Database.EnsureCreated();
    }

    public DbSet<WorkList> WorkLists { get; set; } = null!;
    public DbSet<Work> Works { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<WorkList>().HasData(
            new WorkList { WorkListId = 1, WorkListName = "Pixel Art", WorkListImage = "~/img/pixelart/pixelartlistimg.png" },
            new WorkList { WorkListId = 2, WorkListName = "Knitting", WorkListImage = "~/img/knitting/knittinglistimg.jpg" },
            new WorkList { WorkListId = 3, WorkListName = "Blacksmithing", WorkListImage = "~/img/blacksmithing/blacksmithlistimg.jpg" },
            new WorkList { WorkListId = 4, WorkListName = "Leatherworking", WorkListImage = "~/img/leatherworking/leatherworkinglistimg.jpg" },
            new WorkList { WorkListId = 5, WorkListName = "Breadmaking", WorkListImage = "~/img/breadmaking/breadmakinglistimg.jpg" }
        );
        modelBuilder.Entity<Work>().HasData(
            new Work { WorkId = 1, WorkListId = 1, WorkName = "Pixel Slime", WorkImage = "~/img/pixelart/Blue_Slime_Idle.gif"},
            new Work { WorkId = 2, WorkListId = 1, WorkName = "Pixel Osty", WorkImage = "~/img/pixelart/Osty_STS2_5x.png" },
            new Work { WorkId = 3, WorkListId = 1, WorkName = "Pixel Bee", WorkImage = "~/img/pixelart/Pixel_Bee_Resize.png" },
            new Work { WorkId = 4, WorkListId = 1, WorkName = "Pixel Robot", WorkImage = "~/img/pixelart/Player_front_idle.gif" },
            new Work { WorkId = 5, WorkListId = 2, WorkName = "White Shawl", WorkImage = "~/img/knitting/whiteshawl.jpg" },
            new Work { WorkId = 6, WorkListId = 2, WorkName = "Yellow Shawl", WorkImage = "~/img/knitting/yellowshawl.jpg" },
            new Work { WorkId = 7, WorkListId = 2, WorkName = "Tanktop", WorkImage = "~/img/knitting/tanktop.jpg" },
            new Work { WorkId = 8, WorkListId = 2, WorkName = "Fingerless Gloves", WorkImage = "~/img/knitting/fingerlessgloves.jpg" },
            new Work { WorkId = 9, WorkListId = 3, WorkName = "Tomas Knife", WorkImage = "~/img/blacksmithing/tomasknife.jpg" },
            new Work { WorkId = 10, WorkListId = 3, WorkName = "Gabriel Knife", WorkImage = "~/img/blacksmithing/gabrielknife.jpg" },
            new Work { WorkId = 11, WorkListId = 3, WorkName = "Dagger", WorkImage = "~/img/blacksmithing/dagger.jpg" },
            new Work { WorkId = 12, WorkListId = 3, WorkName = "Saber", WorkImage = "~/img/blacksmithing/saber.jpg" },
            new Work { WorkId = 13, WorkListId = 4, WorkName = "Baby Shoes", WorkImage = "~/img/leatherworking/babyshoes.jpg" },
            new Work { WorkId = 14, WorkListId = 4, WorkName = "Black Shoes", WorkImage = "~/img/leatherworking/blackshoes.jpg" },
            new Work { WorkId = 15, WorkListId = 4, WorkName = "Brown Shoes", WorkImage = "~/img/leatherworking/brownshoes.jpg" },
            new Work { WorkId = 16, WorkListId = 4, WorkName = "Satchel", WorkImage = "~/img/leatherworking/satchel.jpg" },
            new Work { WorkId = 17, WorkListId = 5, WorkName = "Bagels", WorkImage = "~/img/breadmaking/bagels.jpg" },
            new Work { WorkId = 18, WorkListId = 5, WorkName = "Two Loaves", WorkImage = "~/img/breadmaking/twoloaves.jpg" },
            new Work { WorkId = 19, WorkListId = 5, WorkName = "Three Loaves", WorkImage = "~/img/breadmaking/threeloaves.jpg" },
            new Work { WorkId = 20, WorkListId = 5, WorkName = "Four Loaves", WorkImage = "~/img/breadmaking/fourloaves.jpg" }
        );
    }
}
