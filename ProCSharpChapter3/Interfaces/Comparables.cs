using System;
using System.Collections;

namespace Comparables;

//IComparable (sorting)

public class ComparableCar : IComparable
{
    public int CarID {get; set;}
    public int CurrentSpeed {get; set;}
    public string Name {get; set;}

    // Consider exposing the custom comparer as a static attribute.
    public static IComparer SortByName => new CarComparer();
    public ComparableCar(string name, int currSpeed, int id) {
        CurrentSpeed = currSpeed;
        Name = name;
        CarID = id;
    }

    public int CompareTo(object? obj)
    {
        if (obj is ComparableCar second) {
            return this.CarID.CompareTo(second.CarID);
        }
        throw new ArgumentException("Not a ComparableCar, bro");
    }
}

// You can also use a dedicated comparer class tha implements IComparer (Compare between 2 objects)
public class CarComparer : IComparer
{
    public int Compare(object? x, object? y)
    {
        if (x is ComparableCar carOne && y is ComparableCar carTwo) {
            return string.Compare(carOne.Name, carTwo.Name);
        }
        throw new ArgumentException("A Parameter is not a ComparableCar");
    }
}
