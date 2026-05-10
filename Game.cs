namespace GameStore.Api.Models;

public class Game
{
    public int Id { get; set; }
    public required string Name { get; set; }

    //public string Name { get; set; }
    // To fix the warning above under Name
    //Option 1//public string Name { get; set; } = string.Empty;
    //Option 2//public string? Name { get; set; } // ? means nullable
    //Option 3//public required string Name { get; set; }
    
    public Genre? Genre { get; set; }
    // composite property 
    // ? means nullable

    public int GenreId{ get; set; }

    public decimal Price { get; set; }
    public DateOnly ReleaseDate { get; set; }

    //The Data Model is Complete.
}
