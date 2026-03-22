namespace Exercise02.BookComparator;

public class Book
{
    public Book(string title, int publicationYear, params string[] authors)
    {
        Title = title;
        PublicationYear = publicationYear;
        Authors = authors.ToList().AsReadOnly();
    }

    public string Title { get; }

    public int PublicationYear { get; }

    public IReadOnlyList<string> Authors { get; }

    public override string ToString()
    {
        return $"{Title} -{PublicationYear}";
    }
}
