namespace Exercise04.StrategyPattern;

internal static class Program
{
    private static void Main()
    {
        var peopleCount = int.Parse(Console.ReadLine()!);
        var peopleSortedByName = new SortedSet<Person>(new PersonNameComparer());
        var peopleSortedByAge = new SortedSet<Person>(new PersonAgeComparer());

        for (var index = 0; index < peopleCount; index++)
        {
            var tokens = Console.ReadLine()!
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);

            var person = new Person(tokens[0], int.Parse(tokens[1]));
            peopleSortedByName.Add(person);
            peopleSortedByAge.Add(person);
        }

        PrintPeople(peopleSortedByName);
        PrintPeople(peopleSortedByAge);
    }

    private static void PrintPeople(IEnumerable<Person> people)
    {
        foreach (var person in people)
        {
            Console.WriteLine(person);
        }
    }
}
