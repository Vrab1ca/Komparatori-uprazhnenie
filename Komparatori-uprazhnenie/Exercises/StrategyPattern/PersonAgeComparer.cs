namespace Komparatori_uprazhnenie.Exercises.StrategyPattern;

public class PersonAgeComparer : IComparer<Person>
{
    public int Compare(Person? firstPerson, Person? secondPerson)
    {
        if (ReferenceEquals(firstPerson, secondPerson))
        {
            return 0;
        }

        if (firstPerson is null)
        {
            return -1;
        }

        if (secondPerson is null)
        {
            return 1;
        }

        var ageComparison = firstPerson.Age.CompareTo(secondPerson.Age);
        if (ageComparison != 0)
        {
            return ageComparison;
        }

        // Extra tie-breakers keep different people from being treated as duplicates in SortedSet.
        var nameComparison = string.Compare(firstPerson.Name, secondPerson.Name, StringComparison.OrdinalIgnoreCase);
        if (nameComparison != 0)
        {
            return nameComparison;
        }

        return string.Compare(firstPerson.Name, secondPerson.Name, StringComparison.Ordinal);
    }
}
