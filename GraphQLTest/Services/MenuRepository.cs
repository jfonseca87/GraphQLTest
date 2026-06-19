using GraphQLTest.Models;

namespace GraphQLTest.Services;

public class MenuRepository : IMenuRepository
{
    private static List<Menu> menus = [];

    public MenuRepository()
    {
        menus =
        [
            new() { Id = 1, Name = "Menu 1", Description = "Description 1", Price = 15, CategoryId = 1},
            new() { Id = 2, Name = "Menu 2", Description = "Description 2", Price = 21.5, CategoryId = 1},
            new() { Id = 3, Name = "Menu 3", Description = "Description 3", Price = 18, CategoryId = 1},
            new() { Id = 4, Name = "Menu 4", Description = "Description 4", Price = 20, CategoryId = 2},
            new() { Id = 5, Name = "Menu 5", Description = "Description 5", Price = 30, CategoryId = 2},
            new() { Id = 6, Name = "Menu 6", Description = "Description 6", Price = 45, CategoryId = 2}
        ];
    }

    public IEnumerable<Menu> GetAllMenu() => menus;

    public IEnumerable<Menu> GetMenuByCategoryId(int id) => menus.Where(x => x.CategoryId == id).ToList();

    public Menu GetMenuById(int id) => menus.Find(x => x.Id == id)!;

    public Menu AddMenu(Menu newMenu)
    {
        int nextId = menus.Max(m => m.Id) + 1;
        newMenu.Id = nextId;
        menus.Add(newMenu);

        return newMenu;
    }

    public Menu UpdateMenu(Menu menu)
    {
        int index = menus.IndexOf(menu);
        if (index == -1)
            menus[index] = menu;

        return menu;
    }

    public void DeleteMenu(int id)
    {
        Menu menu = GetMenuById(id);
        menus.Remove(menu);
    }
}
