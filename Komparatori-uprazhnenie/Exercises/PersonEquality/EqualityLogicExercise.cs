using Komparatori_uprazhnenie.Exercises;

namespace Komparatori_uprazhnenie.Exercises.PersonEquality;

public class EqualityLogicExercise : IConsoleExercise
{
    public void Run()
    {
        var peopleCount = int.Parse(Console.ReadLine()!);
        var sortedPeople = new SortedSet<Person>();
        var hashedPeople = new HashSet<Person>();

        for (var index = 0; index < peopleCount; index++)
        {
            var personData = Console.ReadLine()!
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);

            var person = new Person(personData[0], int.Parse(personData[1]));
            sortedPeople.Add(person);
            hashedPeople.Add(person);
        }

        Console.WriteLine(sortedPeople.Count);
        Console.WriteLine(hashedPeople.Count);
    }
}
