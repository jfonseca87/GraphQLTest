using GraphQL;
using GraphQL.Types;
using GraphQLTest.Services;
using GraphQLTest.Type;

namespace GraphQLTest.Query;

public class MenuQuery : ObjectGraphType
{
    public MenuQuery(IMenuRepository menuRepository)
    {
        Field<ListGraphType<MenuType>>("menus")
            .Resolve(context => menuRepository.GetAllMenu());

        Field<MenuType>("Menu")
            .Arguments(new QueryArguments(new QueryArgument<IntGraphType> { Name = "menuId" }))
            .Resolve(context => menuRepository.GetMenuById(context.GetArgument<int>("menuId")));
    }
}
