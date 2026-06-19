using GraphQL;
using GraphQL.MicrosoftDI;
using GraphQL.Types;
using GraphQLTest.Models;
using GraphQLTest.Services;
using GraphQLTest.Type;
using System.Security.AccessControl;

namespace GraphQLTest.Query;

public class CategoryQuery : ObjectGraphType
{
    public CategoryQuery(ICategoryRepository categoryRepository)
    {
        Field<ListGraphType<CategoryType>>("categories")
            .Resolve(context => categoryRepository.GetCategoryAll());

        Field<CategoryType>("category")
            .Arguments(new QueryArguments(new QueryArgument<IntGraphType> { Name = "categoryId" }))
            .Resolve(context =>
            {
                int categoryId = context.GetArgument<int>("categoryId");
                Category category = categoryRepository.GetCategoryById(categoryId);

                return category;
            });
    }
}
