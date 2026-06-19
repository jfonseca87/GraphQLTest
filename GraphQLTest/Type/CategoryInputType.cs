using GraphQL.Types;

namespace GraphQLTest.Type;

public class CategoryInputType : InputObjectGraphType
{
    public CategoryInputType()
    {
        Name = "CategoryInput";
        Description = "Categories of menus to create";
        Field<IntGraphType>("id");
        Field<StringGraphType>("name");
    }
}
