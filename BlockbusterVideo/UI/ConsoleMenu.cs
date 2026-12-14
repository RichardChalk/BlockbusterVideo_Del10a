using BlockbusterVideo.Models;
using BlockbusterVideo.Services;

namespace BlockbusterVideo.UI;

public class ConsoleMenu
{
    private readonly MovieService _service;

    public ConsoleMenu(MovieService service)
    {
        _service = service;
    }

    public void Run()
    {
        while (true)
        {
            Console.WriteLine("\nBlockbuster Video");
            Console.WriteLine("1. Visa alla filmer");
            Console.WriteLine("2. Visa en film");
            Console.WriteLine("3. Lägg till film");
            Console.WriteLine("4. Ändra film");
            Console.WriteLine("5. Ta bort film");
            Console.WriteLine("0. Avsluta");
            Console.Write("Välj ett alternativ: ");

            switch (Console.ReadLine())
            {
                case "1":
                    foreach (Movie movie in _service.GetAllMovies())
                        Console.WriteLine($"{movie.MovieId}. {movie.Title}");
                    break;
                case "2":
                    ShowMovie();
                    break;
                case "3":
                    CreateMovie();
                    break;
                case "4":
                    EditMovie();
                    break;
                case "5":
                    RemoveMovie();
                    break;
                case "0":
                case null:
                    return;
                default:
                    Console.WriteLine("Ogiltigt val. Försök igen.");
                    break;
            }
        }
    }
    private int ReadId(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (input == null) return 0;
            if (int.TryParse(input, out int id) && id > 0)
                return id;

            Console.WriteLine("Skriv ett heltal större än noll.");
        }
    }

    private void ShowMovie()
    {
        int id = ReadId("Ange filmens id: ");
        Movie? movie = _service.GetMovieById(id);
        if (movie == null)
        {
            Console.WriteLine("Filmen hittades inte.");
            return;
        }
        Console.WriteLine($"{movie.Title} – {movie.Category.CategoryName}");
        Console.WriteLine(movie.Category.PropertyDescription);
    }
    private int ReadCategoryId()
    {
        foreach (Category category in _service.GetCategories())
            Console.WriteLine($"{category.CategoryId}. {category.CategoryName}");

        return ReadId("Välj kategori-id: ");
    }

    private void CreateMovie()
    {
        Console.Write("Ange titel: ");
        string title = Console.ReadLine() ?? "";
        int categoryId = ReadCategoryId();
        Movie? movie = _service.AddMovie(title, categoryId);

        if (movie == null)
            Console.WriteLine("Kontrollera titel, kategori och ledigt utrymme.");
        else
            Console.WriteLine($"Filmen lades till med id {movie.MovieId}.");
    }
    private void EditMovie()
    {
        int id = ReadId("Vilken film vill du ändra? Ange id: ");
        Movie? movie = _service.GetMovieById(id);
        if (movie == null)
        {
            Console.WriteLine("Filmen hittades inte.");
            return;
        }

        Console.Write($"Ny titel (Enter behåller {movie.Title}): ");
        string title = Console.ReadLine() ?? "";
        if (string.IsNullOrWhiteSpace(title))
            title = movie.Title;

        int categoryId = ReadCategoryId();
        if (_service.UpdateMovie(id, title, categoryId))
            Console.WriteLine("Filmen har uppdaterats.");
        else
            Console.WriteLine("Ingen ändring gjordes. Kontrollera kategorin.");
    }

    private void RemoveMovie()
    {
        int id = ReadId("Vilken film vill du ta bort? Ange id: ");
        Movie? movie = _service.GetMovieById(id);
        if (movie == null)
        {
            Console.WriteLine("Filmen hittades inte.");
            return;
        }

        Console.Write($"Ta bort {movie.Title}? (j/n): ");
        string answer = Console.ReadLine() ?? "";
        if (answer.Trim().ToLower() == "j" && _service.DeleteMovie(id))
            Console.WriteLine("Filmen togs bort.");
        else
            Console.WriteLine("Filmen finns kvar.");
    }

}
