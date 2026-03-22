namespace Exercise05.EqualityLogic;

internal static class Program
{
    private static void Main()
    {
        var peopleCount = int.Parse(Console.ReadLine()!);
        var sortedPeople = new SortedSet<Person>();
        var hashedPeople = new HashSet<Person>();

        for (var index = 0; index < peopleCount; index++)
        {
            var tokens = Console.ReadLine()!
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);

            var person = new Person(tokens[0], int.Parse(tokens[1]));
            sortedPeople.Add(person);
            hashedPeople.Add(person);
        }

        Console.WriteLine(sortedPeople.Count);
        Console.WriteLine(hashedPeople.Count);
    }
}
