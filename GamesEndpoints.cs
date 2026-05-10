
using GameStore.Api.Dtos;

namespace GameStore.Api.Endpoints;

public static class GamesEndpoints
{
    const string GetGameEndpointName = "GetName";
    private static readonly List<GameDto> games = [
        new (
            1, 
            "Street Fighter II", 
            "Fighting", 
            19.99M, 
            new DateOnly(1992, 7, 15)),
        new (
            2, 
            "Final Fantasty VII Rebirth", 
            "RPG", 
            69.99M, 
            new DateOnly(2024, 2, 29)),
        new (
            3, 
            "Astro Bot", 
            "Platformer", 
            59.99M, 
            new DateOnly(2024, 9, 6))                
    ];

    //Extension Method
    public static void MapGameEndpoints(this WebApplication app)
    {
        // Route Group
        var group = app.MapGroup("/games");

        //app.MapGet("/", () => "Hello World!"); //This is the defualt starter code

        //GET /games
        //app.MapGet("/games", () => games);
        group.MapGet("/", () => games);

        //GET /games/1
        //app.MapGet("/games/{id}", (int id) => games.Find(game => game.Id == id)); //What it was

        //Fix the code to handle not found, code below will retrun 200 OK and null value for not found
        //app.MapGet("/games/{id}", (int id) => games.Find(game => game.Id == id)).WithName(GetGameEndpointName);

        //app.MapGet("/games/{id}", (int id) => 
        group.MapGet("/{id}", (int id) => 
        {
            var game = games.Find(game => game.Id == id);
            
            return game is null ? Results.NotFound() : Results.Ok(game);
        })
        .WithName(GetGameEndpointName);

        //POST /games
        //app.MapPost("/games", (CreateGameDto newGame) =>
        group.MapPost("/", (CreateGameDto newGame) =>
        {

            //Example of Validation
            /*
            if (string.IsNullOrEmpty(newGame.Name))
            {
                return Results.BadRequest("UFH8N - Name is required!");
            }
            */

            GameDto game = new(
                games.Count + 1,
                newGame.Name,
                newGame.Genre,
                newGame.Price,
                newGame.ReleaseDate
            );

            games.Add(game);

            //return Results.CreatedAtRoute("GetGame", new {id = game.Id}, game);
            return Results.CreatedAtRoute(GetGameEndpointName, new {id = game.Id}, game);
        });

        // PUT /games/1
        //app.MapPut("/games/{id}", ( int id, UpdateGameDto updatedGame) =>
        group.MapPut("/{id}", ( int id, UpdateGameDto updatedGame) =>
        {
            var index = games.FindIndex(game => game.Id == id);

            if (index == -1)
            {
                return Results.NotFound();
            }

            games[index] = new GameDto(
                id,
                updatedGame.Name,
                updatedGame.Genre,
                updatedGame.Price,
                updatedGame.ReleaseDate
            );

            return Results.NoContent();
        });

        // DELETE /games/1
        //app.MapDelete("/games/{id}", (int id) =>
        group.MapDelete("/{id}", (int id) =>
        {
            games.RemoveAll(game => game.Id == id);
            return Results.NoContent();
        });       
    }
}
