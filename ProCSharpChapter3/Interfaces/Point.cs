using System;

namespace Cloneables;

public class Pointy: ICloneable
{
    public int X { get; set; }
    public int Y { get; set; }

    public PointyDescription description = new PointyDescription();

    public Pointy(int x, int y) {
        X = x;
        Y = y;
    }

    public Pointy() {}

    public override string ToString() {
        return $"({X}, {Y})";
    }

    // public object Clone() => new Pointy(this.X, this.Y);

    // a more rigorous implementation of clone using MemberwiseClone
    // If you have nothing but value types, use MemberwiseClone. Otherwise, if reference types,
    // deep copy.
    public object Clone() {
        Pointy newPointy = (Pointy) this.MemberwiseClone();
        // Shallow copy followed by 'new' attribute
        PointyDescription current = new PointyDescription();
        newPointy.description = current;
        return newPointy;
    }
}

public class PointyDescription {
    public string Name {get; set;}
    public Guid PointID {get; set; }

    public PointyDescription() {
        Name = "None";
        PointID = Guid.NewGuid();
    }
}
