namespace GraphQLTest.Models;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public IEnumerable<Menu> Menus { get; set; } = [];
}
