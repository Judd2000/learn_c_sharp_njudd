using System;
using Interfaces;

namespace InterfacesTwo;

public interface ICustomInterface
{
    void PerformTask(); 
}

public class ImplementingClass: ICustomInterface {
    public void PerformTask() {
        Console.WriteLine("Task performed.");
    }
}

// VSCode will help you get started with implementing an interface:
public class PointyTestClass : IRegularPointy
{
    public int SideLength { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    public int NumSides { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

    public byte Points => throw new NotImplementedException();
}

public interface IAnotherInterface {
    void PerformTask();
}

class ImplementerOfMany : ICustomInterface, IAnotherInterface
{
    // Specify WHICH you are implementing
    void ICustomInterface.PerformTask() // consider this strategy when you want to hide advanced interface implementation (auto private) and users must cast to use it.
    {
        Console.WriteLine("Custom interface implementation");
    }

    void IAnotherInterface.PerformTask()
    {
        Console.WriteLine("Another interface implementation");
    }

    // then specify on the calling code which task you want to perform
    // instance.IAnotherInterface.PerformTask() or instance.ICustomInterface.PerformTask();
}
