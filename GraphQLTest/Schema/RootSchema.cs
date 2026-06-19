using GraphQLTest.Mutation;
using GraphQLTest.Query;

namespace GraphQLTest.Schema;

public class RootSchema: GraphQL.Types.Schema
{
    public RootSchema(IServiceProvider serviceProvider) : base(serviceProvider)
        {
            Query = serviceProvider.GetRequiredService<RootQuery>();
            Mutation = serviceProvider.GetRequiredService<RootMutation>();
        }
}
