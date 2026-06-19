using GraphQLTest.Models;

namespace GraphQLTest.Services
{
    public interface ICategoryRepository
    {
        Category AddCategory(Category category);
        void DeleteCategory(int id);
        IEnumerable<Category> GetCategoryAll();
        Category GetCategoryById(int id);
        Category UpdateCategory(Category category);
    }
}