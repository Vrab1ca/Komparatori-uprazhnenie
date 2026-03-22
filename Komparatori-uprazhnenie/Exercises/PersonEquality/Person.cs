namespace Komparatori_uprazhnenie.Exercises.PersonEquality;

public class Person : IComparable<Person>, IEquatable<Person>
{
    public Person(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public string Name { get; }

    public int Age { get; }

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

        return Age.CompareTo(other.Age);
    }

    public bool Equals(Person? other)
    {
        if (other is null)
        {
            return false;
        }

        return Name == other.Name && Age == other.Age;
    }

    public override bool Equals(object? obj)
    {
        return Equals(obj as Person);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Name, Age);
    }
}
