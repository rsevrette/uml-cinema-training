namespace uml_cinema_training;

class Program
{
    static void Main(string[] args)
    {
                ///Creation d un realisateur
        Director director1 = new Director();
        director1.FirstName = "Justin";
        director1.LastName = "Lin";
        director1.Country = "USA";
        director1.Display();

        ///creation d un studio
        Studio studio1 = new Studio();
        studio1.Name = "studio";
        studio1.City = "Paris";

        ///Creation d un film
        Movie movie1 = new Movie();
        movie1.Title = "Fast and Furious";
        movie1.Duration = 2.5;
        movie1.Director = director1;
        movie1.Studio = studio1;
        movie1.Display();

        Movie movie2 = new Movie();
        movie2.Title = "Fast and Furious 2";
        movie2.Duration = 2.0;
        movie2.Director = director1;
        movie1.Studio = studio1;
        movie2.Display();

        ///Creation d une playlist
        Playlist playlist1 = new Playlist();
        playlist1.Name = "Action Movies";
        playlist1.AddMovie(movie1);
        playlist1.AddMovie(movie2);
        playlist1.DisplayMovies();

        ///creation d une serie
        Serie serie1 = new Serie();
        serie1.SeasonCount = 3;
        serie1.Title = "serie1";
        serie1.Duration = 5;

        /// afficher le titre du film et le nom du réalisateur
        Console.WriteLine($"Film : {movie1.Title}");
        Console.WriteLine($"Réalisateur : {movie1.Director.FirstName} {movie1.Director.LastName}");
        Console.WriteLine($"Studio: {movie1.Studio.Name}");
        Console.WriteLine($"Studio: {movie2.Studio.Name}");
        Console.WriteLine($"Titre: {serie1.Title}, Duree: {serie1.Duration}, nbr de saison {serie1.SeasonCount}");

        ///exo7
        Viewer viewer1 = new Viewer();
        viewer1.FirstName = "Antoine";
        viewer1.LastName = "Dast";
        viewer1.Email = "Antoine@gmail.com";

        Studio studio2 = new Studio();
        studio2.Name = "studio2";
        studio2.City = "Paris";

        Movie movie3 = new Movie();
        movie3.Title = "Fast and Furious 3";
        movie3.Duration = 2.5;
        movie3.Director = director1;
        movie3.Studio = studio2;

        Movie movie4 = new Movie();
        movie4.Title = "Fast and Furious 4";
        movie4.Duration = 2.0;
        movie4.Director = director1;
        movie4.Studio = studio2;

        WatchList Watchlist1 = new WatchList();
        Watchlist1.Name = "list1";
        Watchlist1.Viewer = viewer1;
        Watchlist1.AddMovie(movie3);
        Watchlist1.AddMovie(movie4);

        Console.WriteLine();
        Console.WriteLine("EXERCICE 7");
        Console.WriteLine("=== Viewer ===");
        Console.WriteLine($"Nom : {viewer1.FirstName} {viewer1.LastName}");
        Console.WriteLine($"Email : {viewer1.Email}");

        Console.WriteLine("\n=== Studio ===");
        Console.WriteLine($"Nom : {studio2.Name}");
        Console.WriteLine($"Ville : {studio2.City}");

        Console.WriteLine("\n=== Films ===");
        Console.WriteLine($"Titre : {movie3.Title} | Durée : {movie3.Duration}h | Réalisateur : {movie3.Director.firstName} {movie3.Director.lastName} | Studio : {movie3.Studio.Name}");
        Console.WriteLine($"Titre : {movie4.Title} | Durée : {movie4.Duration}h | Réalisateur : {movie4.Director.firstName} {movie4.Director.lastName} | Studio : {movie4.Studio.Name}");

        Console.WriteLine("\n=== Watchlist ===");
        Console.WriteLine($"Nom : {Watchlist1.Name}");
        Console.WriteLine($"Viewer : {Watchlist1.Viewer.FirstName} {Watchlist1.Viewer.LastName}");

        Console.WriteLine("\nFilms dans la watchlist :");
        Watchlist1.DisplayMovies();

    }
}
