using GameStore.Api.Models;
using Microsoft.EntityFrameworkCore;
namespace GameStore.Api.Data;

// The purpose of this GameStoreContext class is to act as the DB context.
// In Entity Framework Core the DB context will represent a session between your API and the database 
//  and can be used to both query and save instances of the entities into the database.
// To turn the game store context class into a DB context, we need to make it inherit from the DB Context class 
//  that comes with the Entity Framework Core.
//
//This is how we define the DB Context

public class GameStoreContext(DbContextOptions<GameStoreContext> options) 
    : DbContext(options)

{
    public DbSet<Game> Games => Set<Game>();
    public DbSet<Genre> Genres => Set<Genre>();
    //This is how we define the DB Context
}
