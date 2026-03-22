using Komparatori_uprazhnenie.Exercises;
using Komparatori_uprazhnenie.Exercises.BookSorting;
using Komparatori_uprazhnenie.Exercises.PeopleComparison;
using Komparatori_uprazhnenie.Exercises.PersonEquality;
using Komparatori_uprazhnenie.Exercises.StrategyPattern;

namespace Komparatori_uprazhnenie;

internal static class Program
{
    private static readonly Dictionary<string, IConsoleExercise> Exercises = new()
    {
        ["1"] = new ComparableBookExercise(),
        ["2"] = new BookComparerExercise(),
        ["3"] = new PersonComparisonExercise(),
        ["4"] = new StrategyPatternExercise(),
        ["5"] = new EqualityLogicExercise()
    };

    private static void Main(string[] args)
    {
        var selectedExercise = GetSelectedExercise(args);
        selectedExercise?.Run();
    }

    private static IConsoleExercise? GetSelectedExercise(string[] args)
    {
        var exerciseKey = args.Length > 0 ? args[0] : ReadExerciseChoice();

        if (!Exercises.TryGetValue(exerciseKey, out var selectedExercise))
        {
            Console.WriteLine("Invalid exercise number.");
            Console.WriteLine();
            PrintInstructions();
            return null;
        }

        return selectedExercise;
    }

    private static string ReadExerciseChoice()
    {
        PrintInstructions();
        Console.Write("Choose exercise: ");
        return Console.ReadLine()?.Trim() ?? string.Empty;
    }

    private static void PrintInstructions()
    {
        Console.WriteLine("Comparator Exercises Console App");
        Console.WriteLine("1 - Comparable Book");
        Console.WriteLine("2 - Book Comparator");
        Console.WriteLine("3 - Comparing Objects");
        Console.WriteLine("4 - Strategy Pattern");
        Console.WriteLine("5 - Equality Logic");
        Console.WriteLine();
        Console.WriteLine("Tip: You can also run a task directly with:");
        Console.WriteLine("dotnet run --project Komparatori-uprazhnenie -- <exercise-number>");
        Console.WriteLine();
    }
}
