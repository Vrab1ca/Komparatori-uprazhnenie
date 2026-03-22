namespace Komparatori_uprazhnenie.Exercises.BookSorting;

public class Book : IComparable<Book>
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

    public int CompareTo(Book? other)
    {
        if (other is null)
        {
            return 1;
        }

        var yearComparison = PublicationYear.CompareTo(other.PublicationYear);
        if (yearComparison != 0)
        {
            return yearComparison;
        }

        return string.Compare(Title, other.Title, StringComparison.Ordinal);
    }

    public override string ToString()
    {
        return $"{Title} -{PublicationYear}";
    }
}
