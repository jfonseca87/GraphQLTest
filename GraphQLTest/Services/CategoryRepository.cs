using GraphQLTest.Models;

namespace GraphQLTest.Services;

public class CategoryRepository : ICategoryRepository
{
    private static List<Category> categories = [];

    public CategoryRepository()
    {
        categories =
        [
            new() { Id = 1, Name = "Category 1" },
            new() { Id = 2, Name = "Category 1" }
        ];
    }

    public IEnumerable<Category> GetCategoryAll() => categories;

    public Category GetCategoryById(int id) => categories.Find(x => x.Id == id)!;

    public Category AddCategory(Category category)
    {
        int nextId = categories.Max(x => x.Id) + 1;
        category.Id = nextId;
        categories.Add(category);
        return category;
    }

    public Category UpdateCategory(Category category)
    {
        int index = categories.IndexOf(category);
        if (index == -1)
            categories[index] = category;

        return category;
    }

    public void DeleteCategory(int id)
    {
        Category menu = GetCategoryById(id);
        categories.Remove(menu);
    }
}
