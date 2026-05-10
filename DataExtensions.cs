using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Data;

//Purpose of this class is to allow latest migration when application executes
//No need to run the .NET EF database update command every single time we prepare a new migration. 
//Static Class.
//It will have extension method that we are going to called ‘public static void MigreateDb
//This method is going to extend our Web Application Class App 
//Create a scope. This is needed so that we can get access to an instance of our game store context.
//This is related to the dependency injection feature of ASP.NET Core
public static class DataExtensions
{
    public static void MigrateDb(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<GameStoreContext>();
        dbContext.Database.Migrate();
    }
}
