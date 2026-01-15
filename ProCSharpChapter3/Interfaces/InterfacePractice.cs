using System;

namespace Interfaces;
// Interface vs Abstract Base Class?
// only derived types of abstract base class support members defined by parent.

// preface interface name with 'I'. Interfaces can be implemented by any class or struct, anywhere.
// They don't do anything until implemented by class or struct.
public interface IPointy {
    byte Points { get; }
}

// classes implementing IPointy should include their parent classes first in the list of implementations.


// Interface with default implementations
interface IRegularPointy: IPointy {
    int SideLength { get; set; }
    int NumSides {get; set; }
    int Perimeter => SideLength*NumSides;

    static string ExampleProp {get; set;}

// need to be parameter-less and only access static props and methods.
    static IRegularPointy() {
        ExampleProp = "Nothing";
    }
}

//static constructors and methods.

public class ThingClass: IRegularPointy {
    public String Name { get; set;}
    public ThingClass() {}
    public ThingClass(string name) {
        Name=name;
    }

    public byte Points => 4;

    public int SideLength {get; set; }
    public int NumSides {get; set;}

    // uh oh- we get errors since we didn't implement

}


public abstract class CloneableType {
    // Only derived types can support this interface. Others cannot access this:
    public abstract object Clone();
}
