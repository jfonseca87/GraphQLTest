using GraphQL;
using GraphQL.Types;
using GraphQLTest.Models;
using GraphQLTest.Services;
using GraphQLTest.Type;

namespace GraphQLTest.Mutation;

public class CategoryMutation : ObjectGraphType
{
    public CategoryMutation(ICategoryRepository categoryRepository)
    {
        Field<CategoryType>("AddCategory")
            .Arguments(new QueryArguments(new QueryArgument<CategoryInputType> { Name = "category" }))
            .Resolve(context => categoryRepository.AddCategory(context.GetArgument<Category>("category")));

        Field<CategoryType>("UpdateCategory")
        .Arguments(new QueryArguments(new QueryArgument<CategoryInputType> { Name = "category" }))
            .Resolve(context => categoryRepository.UpdateCategory(context.GetArgument<Category>("menu")));

        Field<CategoryType>("DeleteCategory")
            .Arguments(new QueryArguments(new QueryArgument<IntGraphType> { Name = "categoryId" }))
        .Resolve(context =>
            {
                categoryRepository.DeleteCategory(context.GetArgument<int>("categoryId"));
                return "Record has been deleted successfully";
            });
    }
}
