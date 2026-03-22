using Komparatori_uprazhnenie.Exercises;

namespace Komparatori_uprazhnenie.Exercises.StrategyPattern;

public class StrategyPatternExercise : IConsoleExercise
{
    public void Run()
    {
        var peopleCount = int.Parse(Console.ReadLine()!);
        var peopleByName = new SortedSet<Person>(new PersonNameComparer());
        var peopleByAge = new SortedSet<Person>(new PersonAgeComparer());

        for (var index = 0; index < peopleCount; index++)
        {
            var personData = Console.ReadLine()!
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);

            var person = new Person(personData[0], int.Parse(personData[1]));
            peopleByName.Add(person);
            peopleByAge.Add(person);
        }

        PrintPeople(peopleByName);
        PrintPeople(peopleByAge);
    }

    private static void PrintPeople(IEnumerable<Person> people)
    {
        foreach (var person in people)
        {
            Console.WriteLine(person);
        }
    }
}
