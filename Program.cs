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

        ///Creation d un film
        Movie movie1 = new Movie();
        movie1.Title = "Fast and Furious";
        movie1.Duration = 2.5;
        movie1.Director = director1;
        movie1.Display();

        /// afficher le titre du film et le nom du réalisateur
        Console.WriteLine($"Film : {movie1.Title}");
        Console.WriteLine($"Réalisateur : {movie1.Director.FirstName} {movie1.Director.LastName}");
    }
}
