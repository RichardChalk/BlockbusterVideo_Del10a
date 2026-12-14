namespace BlockbusterVideo.Models;

public class Movie
{
    public int MovieId { get; set; }
    public string Title { get; set; } = "";
    public required Category Category { get; set; }
}
