using GraphQL.Types;
using GraphQLTest.Models;
using GraphQLTest.Services;

namespace GraphQLTest.Type;

public class CategoryType : ObjectGraphType<Category>
{
    public CategoryType(IMenuRepository menuRepository)
    {
        Name = "Category";
        Description = "Categories of menus";
        Field(x => x.Id);
        Field(x => x.Name);
        Field<ListGraphType<MenuType>>("menus")
            .Resolve(context => menuRepository.GetMenuByCategoryId(context.Source.Id));
    }
}
