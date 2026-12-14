using BlockbusterVideo.Services;
using BlockbusterVideo.UI;

MovieService service = new MovieService();
ConsoleMenu menu = new ConsoleMenu(service);
menu.Run();
