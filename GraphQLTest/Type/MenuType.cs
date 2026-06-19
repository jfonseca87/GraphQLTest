using GraphQL.Types;
using GraphQLTest.Models;

namespace GraphQLTest.Type;

public class MenuType : ObjectGraphType<Menu>
{
    public MenuType()
    {
        Field(x => x.Id);
        Field(x => x.Name);
        Field(x => x.Description);
        Field(x => x.Price);
    }
}
