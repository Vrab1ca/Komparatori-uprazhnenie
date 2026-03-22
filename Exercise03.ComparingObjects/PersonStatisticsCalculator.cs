namespace Exercise03.ComparingObjects;

public static class PersonStatisticsCalculator
{
    public static PersonMatchStatistics Calculate(IReadOnlyCollection<Person> people, Person selectedPerson)
    {
        var equalPeopleCount = people.Count(person => person.CompareTo(selectedPerson) == 0);
        var differentPeopleCount = people.Count - equalPeopleCount;

        return new PersonMatchStatistics(equalPeopleCount, differentPeopleCount, people.Count);
    }
}
