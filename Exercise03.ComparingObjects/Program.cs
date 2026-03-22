namespace Exercise03.ComparingObjects;

internal static class Program
{
    private static void Main()
    {
        var people = ReadPeople();
        var selectedPersonIndex = int.Parse(Console.ReadLine()!) - 1;
        var selectedPerson = people[selectedPersonIndex];
        var statistics = PersonStatisticsCalculator.Calculate(people, selectedPerson);

        if (statistics.EqualPeopleCount == 1)
        {
            Console.WriteLine("No matches");
            return;
        }

        Console.WriteLine($"{statistics.EqualPeopleCount} {statistics.DifferentPeopleCount} {statistics.TotalPeopleCount}");
    }

    private static List<Person> ReadPeople()
    {
        var people = new List<Person>();

        while (true)
        {
            var input = Console.ReadLine();
            if (input == "END")
            {
                break;
            }

            if (string.IsNullOrWhiteSpace(input))
            {
                continue;
            }

            var tokens = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            people.Add(new Person(tokens[0], int.Parse(tokens[1]), tokens[2]));
        }

        return people;
    }
}
