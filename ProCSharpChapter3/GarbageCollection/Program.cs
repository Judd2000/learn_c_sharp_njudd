// See https://aka.ms/new-console-template for more information
using GarbageCollection;

Console.WriteLine("Garbage Collected Heap");
Console.WriteLine($"Estimated heap bytes {GC.GetTotalMemory(false)}");

// Max generation zero-based.
Console.WriteLine($"OS has {GC.MaxGeneration + 1} generations");
GarbageCar refToCar = new GarbageCar("ZZIPPYY", 50); // references to the object are on the stack, full obj on managed heap


// get generation of object
Console.WriteLine($"Generation of refToCar {GC.GetGeneration(refToCar)}");

Console.WriteLine("Car tostring {0}", refToCar.ToString());

MakeCar();

// why would you ever consider interacting with this?
// 1. You want a section of code uninterrupted by garbage collection
// 2. Application has finished allocating a huge number of objs and you want to remove it ASAP.

// // Explicitly trigger collection like this:
// GC.Collect(); // can also pass a generation number abd GCCollectionMode enum - default, forced optimized.
// GC.WaitForPendingFinalizers(); // important otherwise your code could call methods on objects being destroyed.


object[] lotsAndLotsOfObjects = new object[4500];
for (int i = 0; i < lotsAndLotsOfObjects.Length; i++) {
    lotsAndLotsOfObjects[i]= new object();
}

// Collect gen 0 objects 
GC.Collect(0, GCCollectionMode.Forced);
GC.WaitForPendingFinalizers();

Console.WriteLine("Generation of car is now {0}", GC.GetGeneration(refToCar));

// Check if one of them is alive
if (lotsAndLotsOfObjects[3000] != null) {
    Console.WriteLine("Generation of objects[3000] was {0}", GC.GetGeneration(lotsAndLotsOfObjects[3000]));
} else {
    Console.WriteLine("Object 3000 gone, but not forgotten.");
}

Console.WriteLine("Generation 0 has been swept {0} times", GC.CollectionCount(0));

Console.WriteLine("Generation 1 has been swept {0} times", GC.CollectionCount(1));

Console.WriteLine("Generation 2 has been swept {0} times", GC.CollectionCount(2));

// When does the garbage collector decide to destroy an obj instance? Only when it is unreachable by code OR the managed heap is out of room.

static void MakeCar() {
    // if car is only reference to this object it may be cleaned up on return
    GarbageCar theCar = new(); //limited in scope
    theCar = null; //what does this do? it only severs your connection to the object instance, it does not automatically garbage collect it.

    //Garbage collector uses this info to determine if an obj is "live":
    // 1. Stack roots - stack variables
    // 2. Garbage collection handles: handled that point to managed objects that can be referenced from code or runtime
    // 3. Static data - static objects in application domains that can reference other objects.

    // uses an object graph to find reachable objects.

    // "Generations" Of Objects
    // Generation 0: Newly allocated and never marked for collection
    // Generation 1: Oject that has survived garbage collection
    // Generation 2: 1+ sweeps of collection or significantly larger obj on separate heap

    // GC.Collect() calls collection manually.
    return;
}

// Objects have Finalize inherited - no default imp, use if you have more to do before your object is reclaimed.
// you ONLY NEED TO DO THIS TO TEARDOWN UNMANAGED RESROUECES LIKE: Raw OS File Handles, Raw Unmanaged DB Connections, Chunks of Unmanaged Memory,etc.
// not a general override. destructure syntax

// static void CreateObjects(int count) {
//     MyResourceRapper[]? ridiculousAmountOfObjects = new MyResourceRapper[count];
//     for (int i = 0; i < count; i++) {
//         ridiculousAmountOfObjects[i] = new MyResourceRapper();
//     }
//     // Sever the connection to all of them...
//     ridiculousAmountOfObjects = null;
// }

// Attempt to force garbage collection - sussy.
// Console.WriteLine("********ATTEMPTING GARBAGE COLLECTION**********");
// CreateObjects(1_000_000);

// GC.AddMemoryPressure(int.MaxValue);
// GC.Collect(0, GCCollectionMode.Forced);
// GC.WaitForPendingFinalizers();

Console.WriteLine("Fun with DISPOSE");
MyResourceRapper rw = new MyResourceRapper();
rw.Dispose();

// can programmatically check if an obj impelements IDisposable
if (rw is IDisposable) { // if an object you use implements IDisposable, consider calling Dispose when it falls out of scope.
    Console.WriteLine("RW is disposable. Disposing...");
    rw.Dispose();
}

// Things get yucky when exceptions are in the mix. Ideally you call Dispose no matter if the code fails or succeeds but try catch blocks everywhere are bad.

// Less obtrusive manner
using(MyResourceRapper rapper = new MyResourceRapper()) { //add more with comma delimeted list.
    // this is a safe space, ensures that object being used will automatically be Disposed no matter what.
    Console.WriteLine("IN USING BLOCK FOR MY RESOURCE RAPPER");
    // In this scope you can declare more MyResourceRappers and the compiler will inject this for them as well.
}

UsingDeclaration();

// using declaration
static void UsingDeclaration() {
    using var rw = new MyResourceRapper(); //shorthand for using block
    Console.WriteLine("O.M.G we used using declarations!");
}

// Testing finalizable class
Console.WriteLine("Dispose and Finalize Combination");
MicrosoftRecommendedCleanup objeeeect = new MicrosoftRecommendedCleanup();
objeeeect.Dispose();

MicrosoftRecommendedCleanup objeeeect2 = new MicrosoftRecommendedCleanup(); // no dispose, finalizer triggered.