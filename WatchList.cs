class WatchList
{
    private string name;
    private Viewer viewer;
    private List<Movie> movies;
    public string Name
    {
        get { return name; }
        set { name = value; }
    }
    public Viewer Viewer
    {
        get { return viewer; }
        set { viewer = value; }
    }
    public List<Movie> Movies
    {
        get { return movies; }
        set { movies = value; }
    }
    public void AddMovie(Movie movie)
    {
        if (Movies == null)
        {
            Movies = new List<Movie>();
        }
        Movies.Add(movie);
    }
    public void DisplayMovies()
    {
        Console.WriteLine($"Playlist: {Name}");
        if (Movies != null)
        {
            foreach (var movie in Movies)
            {
                movie.Display();
            }
        }
    }
}