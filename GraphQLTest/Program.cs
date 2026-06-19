
using GraphiQl;
using GraphQL;
using GraphQL.Types;
using GraphQLTest.Mutation;
using GraphQLTest.Query;
using GraphQLTest.Schema;
using GraphQLTest.Services;
using GraphQLTest.Type;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace GraphQLTest
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddSingleton<ICategoryRepository, CategoryRepository>();
            builder.Services.AddSingleton<IMenuRepository, MenuRepository>();

            builder.Services.AddSingleton<CategoryType>();
            builder.Services.AddSingleton<CategoryInputType>();
            builder.Services.AddSingleton<MenuType>();
            builder.Services.AddSingleton<MenuInputType>();
            builder.Services.AddSingleton<CategoryQuery>();
            builder.Services.AddSingleton<MenuQuery>();
            builder.Services.AddSingleton<RootQuery>();
            builder.Services.AddSingleton<CategoryMutation>();
            builder.Services.AddSingleton<MenuMutation>();
            builder.Services.AddSingleton<RootMutation>();
            builder.Services.AddSingleton<ISchema, RootSchema>();

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = "Bearer";
                options.DefaultChallengeScheme = "Bearer";
            }).AddJwtBearer(conf =>
            {
                conf.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = false,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("f633fcb0-4d35-42e7-ae0a-fefe9f623cd2-7812a489-65df-408e-81c3-79e4cc9bf499"))
                };
            });

            builder.Services.AddAuthorization();

            builder.Services.AddGraphQL(builder => 
                builder.AddAutoSchema<ISchema>()
                       .AddSystemTextJson()
            );

            var app = builder.Build();

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseGraphiQl("/graphql");
            app.UseGraphQL<ISchema>();

            app.Run();
        }
    }
}
