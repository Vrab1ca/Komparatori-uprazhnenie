namespace Komparatori_uprazhnenie.Exercises.PeopleComparison;

public class Person : IComparable<Person>
{
    public Person(string name, int age, string city)
    {
        Name = name;
        Age = age;
        City = city;
    }

    public string Name { get; }

    public int Age { get; }

    public string City { get; }

    public int CompareTo(Person? other)
    {
        if (other is null)
        {
            return 1;
        }

        var nameComparison = string.Compare(Name, other.Name, StringComparison.Ordinal);
        if (nameComparison != 0)
        {
            return nameComparison;
        }

        var ageComparison = Age.CompareTo(other.Age);
        if (ageComparison != 0)
        {
            return ageComparison;
        }

        return string.Compare(City, other.City, StringComparison.Ordinal);
    }
}
