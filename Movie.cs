using System.ComponentModel.DataAnnotations;

class Movie
{
    private string title;
    private double duration;
    private Director director;
    private Studio studio;
    public Studio Studio
    {
        get { return studio; }
        set { studio = value; }
    }
    public string Title
    {
        get { return title; }
        set { title = value; }
    }
    public double Duration
    {
        get { return duration; }
        set { duration = value; }
    }
    public Director Director
    {
        get { return director; }
        set { director = value; }
    }

    public void Display()
    {
        Console.WriteLine($"Title: {Title}, Duration: {Duration} hours");

        if (Director != null)
            Console.WriteLine($"Director: {Director.FirstName} {Director.LastName}");

        if (Studio != null)
            Console.WriteLine($"Studio: {Studio.Name} ({Studio.City})");
    }
}