using GraphQL;
using GraphQL.Types;
using GraphQLTest.Models;
using GraphQLTest.Services;
using GraphQLTest.Type;

namespace GraphQLTest.Mutation;

public class MenuMutation : ObjectGraphType
{
    public MenuMutation(IMenuRepository menuRepository)
    {
        Field<MenuType>("AddMenu")
            .Arguments(new QueryArguments(new QueryArgument<MenuInputType> { Name = "menu" }))
            .Resolve(context => menuRepository.AddMenu(context.GetArgument<Menu>("menu")));

        Field<MenuType>("UpdateMenu")
            .Arguments(new QueryArguments(new QueryArgument<MenuInputType> { Name = "menu" }))
            .Resolve(context => menuRepository.UpdateMenu(context.GetArgument<Menu>("menu")));

        Field<MenuType>("DeleteMenu")
            .Arguments(new QueryArguments(new QueryArgument<IntGraphType> { Name = "menuId" }))
            .Resolve(context => 
            {
                menuRepository.DeleteMenu(context.GetArgument<int>("menuId"));
                return "Record has been deleted successfully";
            });
    }
}
