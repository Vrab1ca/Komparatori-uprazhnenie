namespace Komparatori_uprazhnenie.Exercises.BookSorting;

public class BookTitleThenNewestYearComparer : IComparer<Book>
{
    public int Compare(Book? firstBook, Book? secondBook)
    {
        if (ReferenceEquals(firstBook, secondBook))
        {
            return 0;
        }

        if (firstBook is null)
        {
            return -1;
        }

        if (secondBook is null)
        {
            return 1;
        }

        var titleComparison = string.Compare(firstBook.Title, secondBook.Title, StringComparison.Ordinal);
        if (titleComparison != 0)
        {
            return titleComparison;
        }

        return secondBook.PublicationYear.CompareTo(firstBook.PublicationYear);
    }
}
