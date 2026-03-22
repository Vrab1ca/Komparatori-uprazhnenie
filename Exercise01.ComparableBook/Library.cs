namespace Exercise01.ComparableBook;

public class Library
{
    private readonly List<Book> books;

    public Library(IEnumerable<Book> initialBooks)
    {
        books = initialBooks.ToList();
    }

    public void AddBook(Book book)
    {
        books.Add(book);
    }

    public IReadOnlyList<Book> GetSortedBooks()
    {
        return books
            .OrderBy(book => book)
            .ToList()
            .AsReadOnly();
    }
}
