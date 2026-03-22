namespace Exercise02.BookComparator;

internal static class Program
{
    private static void Main()
    {
        var library = CreateSampleLibrary();

        foreach (var book in library.GetSortedBooks())
        {
            Console.WriteLine(book);
        }
    }

    private static Library CreateSampleLibrary()
    {
        var books = new List<Book>
        {
            new("Animal Farm", 2003, "George Orwell"),
            new("The Documents in the Case", 2002, "Dorothy Sayers", "Robert Eustace"),
            new("The Documents in the Case", 1930)
        };

        return new Library(books, new BookTitleThenNewestYearComparer());
    }
}
