namespace Komparatori_uprazhnenie.Exercises.StrategyPattern;

public class PersonNameComparer : IComparer<Person>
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

        var nameLengthComparison = firstPerson.Name.Length.CompareTo(secondPerson.Name.Length);
        if (nameLengthComparison != 0)
        {
            return nameLengthComparison;
        }

        var firstLetterComparison = char.ToUpperInvariant(firstPerson.Name[0])
            .CompareTo(char.ToUpperInvariant(secondPerson.Name[0]));
        if (firstLetterComparison != 0)
        {
            return firstLetterComparison;
        }

        // Extra tie-breakers keep different people from being treated as duplicates in SortedSet.
        var fullNameComparison = string.Compare(firstPerson.Name, secondPerson.Name, StringComparison.Ordinal);
        if (fullNameComparison != 0)
        {
            return fullNameComparison;
        }

        return firstPerson.Age.CompareTo(secondPerson.Age);
    }
}
