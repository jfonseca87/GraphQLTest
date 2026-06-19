using GraphQLTest.Models;

namespace GraphQLTest.Services
{
    public interface IMenuRepository
    {
        Menu AddMenu(Menu newMenu);
        IEnumerable<Menu> GetMenuByCategoryId(int id);
        IEnumerable<Menu> GetAllMenu();
        Menu GetMenuById(int id);
        Menu UpdateMenu(Menu menu);
        void DeleteMenu(int id);
    }
}