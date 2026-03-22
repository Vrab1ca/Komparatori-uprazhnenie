using Komparatori_uprazhnenie.Exercises;

namespace Komparatori_uprazhnenie.Exercises.PeopleComparison;

public class PersonComparisonExercise : IConsoleExercise
{
    public void Run()
    {
        var people = ReadPeople();
        var selectedPersonIndex = int.Parse(Console.ReadLine()!) - 1;
        var selectedPerson = people[selectedPersonIndex];

        var matchingPeopleCount = people.Count(person => person.CompareTo(selectedPerson) == 0);
        if (matchingPeopleCount == 1)
        {
            Console.WriteLine("No matches");
            return;
        }

        var differentPeopleCount = people.Count - matchingPeopleCount;
        Console.WriteLine($"{matchingPeopleCount} {differentPeopleCount} {people.Count}");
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

            var personData = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var name = personData[0];
            var age = int.Parse(personData[1]);
            var city = personData[2];

            people.Add(new Person(name, age, city));
        }

        return people;
    }
}
