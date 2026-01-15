using System;

namespace InterfaceHeirarchies;

public interface IDrawable
{
    void Draw();
    int TimeToDraw() => 5;
}

// heirarchy
public interface IAdvancedDrawable: IDrawable {
    void DrawInBoundingBox(int top, int left, int bottom, int right);
    void DrawUpsideDown();


    // interfaces downstream can also choose to carry default implementations or create a new one
    // redefine default implementation from upstream like this:
    new int TimeToDraw () => 19;
} // implementing class would need to implement draw, and the two new ones here:

public class BitmapImage : IAdvancedDrawable
{
    public void Draw()
    {
        Console.WriteLine("Drawing...");
    }

    public void DrawInBoundingBox(int top, int left, int bottom, int right)
    {
        Console.WriteLine("Drawing in box {0} {1} {2} {3}", top, left, bottom, right);
    }

    public void DrawUpsideDown()
    {
        Console.WriteLine("Upside Down: ɐqɐqɐ");
    }
}

// Multi-inheritance.
public interface IPrintable {
    void Print();
    void Draw(); // and a little name clash chaos for added measure...
}

interface IShape: IDrawable, IPrintable {
    int GetNumSides();
}

// implementer
class Square : IShape
{
    void IDrawable.Draw()
    {
        throw new NotImplementedException();
    }

    void IPrintable.Draw() {
        throw new NotImplementedException();
    }

    public int GetNumSides()
    {
        throw new NotImplementedException();
    }

    public void Print()
    {
        throw new NotImplementedException();
    }
}
