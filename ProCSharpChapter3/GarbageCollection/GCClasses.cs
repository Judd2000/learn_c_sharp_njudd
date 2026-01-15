using System;

namespace GarbageCollection;

public class GarbageCar
{
    public int CurrentSpeed {get; set;}

    public string Name {get; set;} = "";

    public GarbageCar() {}

    public GarbageCar(string name, int speed) {
        Name = name;
        CurrentSpeed = speed;
    }

    public override string ToString() {
        return $"{Name}, going {CurrentSpeed} MPH";
    }
}

public class MyResourceRapper: IDisposable {
    // Finalizer function. Prefaced with a ~
    ~MyResourceRapper() => Console.Beep();



    // When using finalize - runtime marks your object as Finalizable and adds a pointer to it on the finalization queue, finalization reachable table/
    // and a separate thread is spawned for each object at the NEXT garbage collection. So it will always take at least 2 collections to finalize.

    // Consider using Dispose to free up memory immediately instead of waiting for a garbage collection
    public void Dispose() { // call this yourself when an object falls out of scope. Please call dispose on contained objects.
        Console.WriteLine("DISPOSING...........");
    }
}

// neatly blend finalizable and disposable together (handle cases where user forgets to Dispose, and also suppress Finalize if they do remember).
public class ResourceRapperTwo: IDisposable {
    // Finalizer
    ~ResourceRapperTwo() {
        // Clean up internal unmanaged resources
        // No no to Dispose.
        Console.WriteLine("Finalized.");
    }

    // obj user calls this to clean resources. If called, suppress finalization.
    public void Dispose() {
        Console.WriteLine("Disposed. Suppress Finalize.");
        GC.SuppressFinalize(this);
    }
}

// Microsoft formal disposal pattern (allow multiple dispose calls, no duped code)
public class MicrosoftRecommendedCleanup : IDisposable {

    private bool disposed = false;

    public void Dispose() {
        CleanUp(true);

        // Suppress finalization
        GC.SuppressFinalize(this);
    }

    // Finalizer
    ~MicrosoftRecommendedCleanup() {
        CleanUp(false);
    }

    private void CleanUp(bool isDispose) {
        if (!this.disposed) {
            if (isDispose) {
                // dispose managed resources
                Console.WriteLine("Is a Dispose call. Not Finalization.");
            }
            // Clean up unmanaged resources here

            this.disposed = true;
        }
    }
}
