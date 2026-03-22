namespace Exercise02.BookComparator;

public class Library
{
    private readonly List<Book> books;
    private readonly IComparer<Book> comparer;

    public Library(IEnumerable<Book> initialBooks, IComparer<Book> comparer)
    {
        books = initialBooks.ToList();
        this.comparer = comparer;
    }

    public void AddBook(Book book)
    {
        books.Add(book);
    }

    public IReadOnlyList<Book> GetSortedBooks()
    {
        return books
            .OrderBy(book => book, comparer)
            .ToList()
            .AsReadOnly();
    }
}
