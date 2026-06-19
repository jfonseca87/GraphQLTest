using GraphQL.Types;

namespace GraphQLTest.Mutation;

public class RootMutation : ObjectGraphType
{
    public RootMutation()
    {
        Field<CategoryMutation>("categoryMutation").Resolve(context => new { });
        Field<MenuMutation>("menuMutation").Resolve(context => new { });
    }
}
