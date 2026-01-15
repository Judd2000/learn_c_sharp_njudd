using System;

namespace Shapes;

public abstract class Shape { // even if you have an abstract class you can declare it as a type (ie an array of Shapes).

    protected string Name { get; set; }

    public Shape() {}
    public Shape(string name) {
        Name = name;
    }
    public virtual void Draw() {
        Console.WriteLine("In draw");
    } // If this was 'abstract', it must be overriden

    public abstract void PrintName();
}

public class Circle : Shape
{
    public Circle() {}

    public Circle(string name) :base(name) {}

    public override void PrintName() { Console.WriteLine("{0} the circle", Name); }

    // We don't choose to override virtual Draw here, left default implementation
}

public class Hexagon : Shape {
    public Hexagon() {}
    public Hexagon(string name) :base(name) {}
    public override void Draw() {
        base.Draw();
        Console.WriteLine($"Drawing {Name} Hexagon");
    }

    // you can also choose to ignore the inherited method and do your own thing
    // public new void Draw() { do something else }

    // can use it to hide an inherited property
    // public new string Name { get; set;}

    public override void PrintName() { Console.WriteLine("{0} the hexagon", Name); } // must implement since base class declares it as abstract.
}
