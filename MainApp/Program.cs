using Domain.Models;
using Infrastructure.Interfaces;
using Infrastructure.Services;


IMovieService movieService = new MovieService();

while (true)
{
    Console.Clear();
    Console.WriteLine("===  Менюи филмҳо ===");
    Console.WriteLine("1. Дидани рӯйхати филмҳо");
    Console.WriteLine("2. Ёфтани филм бо ID");
    Console.WriteLine("3. Иловаи филми нав");
    Console.WriteLine("4. Навсозии филм");
    Console.WriteLine("5. Нест кардани филм");
    Console.WriteLine("6. Баромад");
    Console.Write("\nИнтихоб кунед: ");

    string choice = Console.ReadLine() ?? "";

    try
    {
        switch (choice)
        {
            case "1": ShowAllMovies(movieService); break;
            case "2": FindMovieById(movieService); break;
            case "3": AddNewMovie(movieService); break;
            case "4": UpdateMovie(movieService); break;
            case "5": DeleteMovie(movieService); break;
            case "6": Console.WriteLine("Хайр! "); return;
            default: Console.WriteLine(" Интихоби нодуруст!"); break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($" Хатогӣ: {ex.Message}");
    }

    Console.WriteLine("\nПахш кунед Enter барои идома...");
    Console.ReadLine();
}


void ShowAllMovies(IMovieService service)
{
    var movies = service.GetAllMovies();
    if (movies.Count == 0) { Console.WriteLine("📭 Рӯйхат холӣ аст."); return; }
    Console.WriteLine("\n===  Рӯйхати филмҳо ===");
    Console.WriteLine("| Id | Title | Year | Director |");
    foreach (var movie in movies) Console.WriteLine($"{movie.Id} |{movie.Title} |{movie.Year}|{movie.Director}|");
}

void FindMovieById(IMovieService service)
{
    Console.Write("ID-и филмро ворид кунед: ");
    if (!int.TryParse(Console.ReadLine(), out int id)) { Console.WriteLine(" ID бояд рақам бошад!"); return; }
    var movie = service.GetMovieById(id);
    if (movie == null) { Console.WriteLine(" Филм ёфт нашуд!"); return; }
    Console.WriteLine("\n===  Филми ёфтшуда ===");
    Console.WriteLine("| Id | Title | Year | Director |");
    Console.WriteLine($"{movie.Id} |{movie.Title} |{movie.Year}|{movie.Director}|");
}

void AddNewMovie(IMovieService service)
{
    Console.WriteLine("\n===  Иловаи филми нав ===");
    Console.Write("Номи филм: ");
    string title = Console.ReadLine() ?? "";
    Console.Write("Режиссёр: ");
    string director = Console.ReadLine() ?? "";
    Console.Write("Соли барориш: ");
    if (!int.TryParse(Console.ReadLine(), out int year)) { Console.WriteLine(" Сол бояд рақам бошад!"); return; }
    service.AddMovie(new Movie { Title = title, Director = director, Year = year });
    Console.WriteLine(" Филм бо муваффақият илова шуд!");
}

void UpdateMovie(IMovieService service)
{
    Console.Write("ID-и филми навсозишавандаро ворид кунед: ");
    if (!int.TryParse(Console.ReadLine(), out int id)) { Console.WriteLine(" ID бояд рақам бошад!"); return; }
    var existing = service.GetMovieById(id);
    if (existing == null) { Console.WriteLine(" Филм ёфт нашуд!"); return; }
    Console.WriteLine($"\nФилми ҷорӣ: {existing}");
    Console.WriteLine("\nМаълумоти навро ворид кунед (холӣ = тағйир надодан):");
    Console.Write($"Ном [{existing.Title}]: "); string t = Console.ReadLine() ?? ""; if (!string.IsNullOrWhiteSpace(t)) existing.Title = t;
    Console.Write($"Режиссёр [{existing.Director}]: "); string d = Console.ReadLine() ?? ""; if (!string.IsNullOrWhiteSpace(d)) existing.Director = d;
    Console.Write($"Сол [{existing.Year}]: "); string y = Console.ReadLine() ?? ""; if (!string.IsNullOrWhiteSpace(y) && int.TryParse(y, out int ny)) existing.Year = ny;
    service.UpdateMovie(existing);
    Console.WriteLine(" Филм бо муваффақият навсозӣ шуд!");
}

void DeleteMovie(IMovieService service)
{
    Console.Write("ID-и филми несткунандаро ворид кунед: ");
    if (!int.TryParse(Console.ReadLine(), out int id)) { Console.WriteLine(" ID бояд рақам бошад!"); return; }
    var movie = service.GetMovieById(id);
    if (movie == null) { Console.WriteLine(" Филм ёфт нашуд!"); return; }
    Console.Write($"Шумо мутмаин ҳастед, ки '{movie.Title}'-ро нест кунед? (ҳа/не): ");
    string c = Console.ReadLine()?.ToLower() ?? "";
    if (c == "ҳа" || c == "ha" || c == "yes" || c == "y") { service.DeleteMovie(id); Console.WriteLine(" Филм нест шуд!"); }
    else Console.WriteLine(" Амалиёт бекор карда шуд.");
}
