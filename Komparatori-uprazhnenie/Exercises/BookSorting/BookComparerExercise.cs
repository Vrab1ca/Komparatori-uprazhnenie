using Komparatori_uprazhnenie.Exercises;

namespace Komparatori_uprazhnenie.Exercises.BookSorting;

public class BookComparerExercise : IConsoleExercise
{
    public void Run()
    {
        var library = new Library(CreateSampleBooks(), new BookTitleThenNewestYearComparer());

        foreach (var book in library.GetBooksInOrder())
        {
            Console.WriteLine(book);
        }
    }

    private static List<Book> CreateSampleBooks()
    {
        return
        [
            new Book("Animal Farm", 2003, "George Orwell"),
            new Book("The Documents in the Case", 2002, "Dorothy Sayers", "Robert Eustace"),
            new Book("The Documents in the Case", 1930)
        ];
    }
}
