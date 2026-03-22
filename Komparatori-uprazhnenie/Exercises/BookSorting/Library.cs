namespace Komparatori_uprazhnenie.Exercises.BookSorting;

public class Library
{
    private readonly List<Book> books;
    private readonly IComparer<Book> bookComparer;

    public Library(IEnumerable<Book>? initialBooks = null, IComparer<Book>? bookComparer = null)
    {
        books = new List<Book>();
        this.bookComparer = bookComparer ?? Comparer<Book>.Default;

        if (initialBooks is not null)
        {
            AddBooks(initialBooks);
        }
    }

    public void AddBook(Book book)
    {
        books.Add(book);
    }

    public void AddBooks(IEnumerable<Book> booksToAdd)
    {
        foreach (var book in booksToAdd)
        {
            AddBook(book);
        }
    }

    public IReadOnlyCollection<Book> GetBooksInOrder()
    {
        return books
            .OrderBy(book => book, bookComparer)
            .ToList()
            .AsReadOnly();
    }
}
