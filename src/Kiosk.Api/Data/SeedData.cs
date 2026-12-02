using Kiosk.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kiosk.Api.Data;

public static class SeedData
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "커피", SortOrder = 1 },
            new Category { Id = 2, Name = "논커피", SortOrder = 2 },
            new Category { Id = 3, Name = "티", SortOrder = 3 },
            new Category { Id = 4, Name = "디저트", SortOrder = 4 });

        modelBuilder.Entity<Menu>().HasData(
            new Menu { Id = 1, CategoryId = 1, Name = "아메리카노", Price = 3000, SortOrder = 1 },
            new Menu { Id = 2, CategoryId = 1, Name = "카페라떼", Price = 3500, SortOrder = 2 },
            new Menu { Id = 3, CategoryId = 1, Name = "바닐라라떼", Price = 4000, SortOrder = 3 },
            new Menu { Id = 4, CategoryId = 1, Name = "카푸치노", Price = 3800, SortOrder = 4 },
            new Menu { Id = 5, CategoryId = 1, Name = "콜드브루", Price = 4000, SortOrder = 5 },
            new Menu { Id = 6, CategoryId = 1, Name = "에스프레소", Price = 2500, SortOrder = 6 },

            new Menu { Id = 7, CategoryId = 2, Name = "초코라떼", Price = 4000, SortOrder = 1 },
            new Menu { Id = 8, CategoryId = 2, Name = "녹차라떼", Price = 4000, SortOrder = 2 },
            new Menu { Id = 9, CategoryId = 2, Name = "딸기라떼", Price = 4500, SortOrder = 3, IsSoldOut = true },

            new Menu { Id = 10, CategoryId = 3, Name = "얼그레이", Price = 3500, SortOrder = 1 },
            new Menu { Id = 11, CategoryId = 3, Name = "캐모마일", Price = 3500, SortOrder = 2 },
            new Menu { Id = 12, CategoryId = 3, Name = "유자차", Price = 4000, SortOrder = 3 },

            new Menu { Id = 13, CategoryId = 4, Name = "치즈케이크", Price = 5500, SortOrder = 1 },
            new Menu { Id = 14, CategoryId = 4, Name = "크루아상", Price = 3500, SortOrder = 2, IsSoldOut = true },
            new Menu { Id = 15, CategoryId = 4, Name = "쿠키", Price = 2500, SortOrder = 3 });
    }
}
