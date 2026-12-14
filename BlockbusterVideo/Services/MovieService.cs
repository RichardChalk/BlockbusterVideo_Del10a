using BlockbusterVideo.Models;

namespace BlockbusterVideo.Services;

public class MovieService
{
    private readonly Movie?[] _movies = new Movie?[100];
    private int _nextId = 1;

    private readonly Category[] _categories =
    {
        new Category { CategoryId = 1, CategoryName = "Drama",
            PropertyDescription = "Berättelser om människor och relationer." },
        new Category { CategoryId = 2, CategoryName = "Komedi",
            PropertyDescription = "Filmer som vill få dig att skratta." },
        new Category { CategoryId = 3, CategoryName = "Action",
            PropertyDescription = "Filmer med högt tempo och spänning." }
    };

    public MovieService()
    {
        // Samma metod används för startfilmer och nya filmer.
        AddMovie("Titanic", 1);
        AddMovie("Forrest Gump", 1);
        AddMovie("Gladiator", 3);
        AddMovie("The Mask", 2);
        AddMovie("Speed", 3);
        AddMovie("Notting Hill", 2);
        AddMovie("Rocky", 1);
        AddMovie("Die Hard", 3);
        AddMovie("Groundhog Day", 2);
        AddMovie("The Matrix", 3);
    }
    public IEnumerable<Category> GetCategories()
    {
        return _categories;
    }

    private Category? FindCategory(int categoryId)
    {
        foreach (Category category in _categories)
        {
            if (category.CategoryId == categoryId)
                return category;
        }
        return null;
    }

    public Movie? AddMovie(string title, int categoryId)
    {
        Category? category = FindCategory(categoryId);
        if (category == null || string.IsNullOrWhiteSpace(title))
            return null;

        for (int i = 0; i < _movies.Length; i++)
        {
            if (_movies[i] == null)
            {
                Movie movie = new Movie
                {
                    MovieId = _nextId++,
                    Title = title.Trim(),
                    Category = category
                };
                _movies[i] = movie;
                return movie;
            }
        }
        return null; // Alla platser är upptagna.
    }
    public IEnumerable<Movie> GetAllMovies()
    {
        // Returnerar alla filmer som inte är null.
        return _movies.OfType<Movie>();
    }

    public Movie? GetMovieById(int id)
    {
        foreach (Movie? movie in _movies)
        {
            if (movie != null && movie.MovieId == id)
                return movie;
        }
        return null; // Ingen film har detta id.
    }
    public bool UpdateMovie(int id, string title, int categoryId)
    {
        Movie? movie = GetMovieById(id);
        Category? category = FindCategory(categoryId);

        if (movie == null || category == null ||
            string.IsNullOrWhiteSpace(title))
            return false;

        movie.Title = title.Trim();
        movie.Category = category;
        return true;
    }

    public bool DeleteMovie(int id)
    {
        for (int i = 0; i < _movies.Length; i++)
        {
            if (_movies[i]?.MovieId == id)
            {
                _movies[i] = null; // Platsen kan användas igen.
                return true;
            }
        }
        return false;
    }

}
