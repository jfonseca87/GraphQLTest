using GraphQL.Types;

namespace GraphQLTest.Query;

public class RootQuery : ObjectGraphType
{
    public RootQuery()
    {
        Field<CategoryQuery>("categoryQuery").Resolve(context => new { });
        Field<MenuQuery>("menuQuery").Resolve(context => new { });
    }
}
