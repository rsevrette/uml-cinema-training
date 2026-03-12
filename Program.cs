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
    }
}
