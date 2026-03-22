namespace Exercise03.ComparingObjects;

public class PersonMatchStatistics
{
    public PersonMatchStatistics(int equalPeopleCount, int differentPeopleCount, int totalPeopleCount)
    {
        EqualPeopleCount = equalPeopleCount;
        DifferentPeopleCount = differentPeopleCount;
        TotalPeopleCount = totalPeopleCount;
    }

    public int EqualPeopleCount { get; }

    public int DifferentPeopleCount { get; }

    public int TotalPeopleCount { get; }
}
