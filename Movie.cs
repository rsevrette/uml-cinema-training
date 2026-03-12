using System.ComponentModel.DataAnnotations;

class Movie
{
    private string title;
    private double duration;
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

    public void Display()
    {
        Console.WriteLine($"Title: {Title}, Duration: {Duration} hours");
    }
}