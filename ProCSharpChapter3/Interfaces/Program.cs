using Interfaces;
using InterfacesTwo;
using InterfaceHeirarchies;
using CustomEnumerator;
using Cloneables;
using Comparables;

Console.WriteLine("*********BEGINNING WITH INTERFACES***********\n");
static void CloneMe(ICloneable c) {
    object clone = c.Clone();
    Console.WriteLine("Your clone is: {0}", clone.GetType().Name);
}
static void CloneableExample() {
    string myString = "I am sad!";
    OperatingSystem unixOS = new OperatingSystem(PlatformID.Unix, new Version());
    CloneMe(myString);
    CloneMe(unixOS);
}

CloneableExample();

// how can we tell if a class implements an interface? Use structured exception handling.
object test = new object();
IPointy type = null;
try {
    type = (IPointy) test;

} catch(InvalidCastException e) {
    // Object does NOT implement interface.
    Console.WriteLine(e.Message);
}

//you can also determine if a type supports an interface by using 'as'.
type = test as IPointy; //will be null if not implementing

//Likewise with the 'is' keyword.
if (test is IPointy type2) {
    // if yes it will come in here and we can access
    Console.WriteLine("Yes, we do implement it {0}", type2.Points);
} else {
    Console.WriteLine("Nope, don't got it.");
}

// 8.0 default implementations in interfaces.
var thing = new ThingClass("Wawa"){
    NumSides = 4,
    SideLength = 2
};
Console.WriteLine("Hash code {0}", thing.GetHashCode());
// sadly this won't compile
// Console.WriteLine($"{thing.Name} has {thing.NumSides} of length {thing.SideLength}, perimeter {thing.Perimeter}"); // need to exp. cast to IRegularPointy
Console.WriteLine($"{thing.Name} has {thing.NumSides} of length {thing.SideLength}, perimeter {((IRegularPointy) thing).Perimeter}"); 

Console.WriteLine("Static prop of IRegularPointy {0}", IRegularPointy.ExampleProp);
IRegularPointy.ExampleProp = "Woah. Updated";
Console.WriteLine("Static prop is now {0}", IRegularPointy.ExampleProp);

ImplementingClass instance = new ImplementingClass();
//interface as parameter.
static void PerformTask(ICustomInterface i) {
    i.PerformTask();
}
Console.WriteLine("About to perform task");
PerformTask(instance);

// Can even be return values. Maybe take an array of objects and return the first that implements an interface.

object[] objects = {new object(), new object(), new ImplementingClass()};

static ICustomInterface returnFirstImplementInterface(object[] objects) {
    for (int i = 0; i < objects.Length; i++) {
        if (objects[i] is ICustomInterface castObject) {
            return castObject;
        }
    }
    return null;
}

Console.WriteLine("Do we have an obj implementing ICustomInterface? {0}", returnFirstImplementInterface(objects));
// You can also declare arrays of interface implementing objects. Meaning that the array can contain any class or struct implementing the interface.

// What happens if we somehow have a name clash after implementing a ton of interfaces?
// Calling interface methods on explicit implementation requires a cast.

ImplementerOfMany instance2 = new ImplementerOfMany();
((ICustomInterface)instance2).PerformTask(); //gotta typecast the explicit implemented methods.
((IAnotherInterface) instance2).PerformTask();

// Multi layer interface implementation
BitmapImage bittyBaby = new BitmapImage();
// We can access all methods up the chain (if public; without cast)
bittyBaby.Draw();
bittyBaby.DrawInBoundingBox(1,2,3,4);
bittyBaby.DrawUpsideDown();
if (bittyBaby is IAdvancedDrawable advancedBittyBaby) {
    Console.WriteLine("Time to draw {0}", advancedBittyBaby.TimeToDraw());
}

// now let's get crazy, call both versions of the default implementation using typecasting.
Console.WriteLine($"Time to draw as IDrawable base {((IDrawable)bittyBaby).TimeToDraw()} as IAdvancedDrawable: {((IAdvancedDrawable)bittyBaby).TimeToDraw()}");

// Why interfaces?
// - single heirarchy where only a portion of derived types support common behavior
// - need to model common behavior across MULTIPLE class heirarchies with no common parent.

// Predefined interfaces:
int[] myArrayOInts = {1, 10, 100, 1000};
foreach(int num in myArrayOInts) { //ANY TYPE SUPPORTING GETENUMERATOR() can be evaluated by foreach.
    Console.WriteLine("MyArrayOInts val {0}", num);
}

Garage theGarageOutBack = new Garage();
foreach (Car c in theGarageOutBack) {
    // Now we get each car!
    Console.WriteLine("Car from {0}: {1}", theGarageOutBack.GetHashCode(), c.Name);
} // throws error if not IEnumerable

// Using our NAMED ITERATOR
Console.WriteLine("USING NAMED ITERATOR (THROWN IN REVERSE)");
foreach (Car c in theGarageOutBack.GetThoseCars(true)) {
    // Sheesh, new Order!
     Console.WriteLine("Car from {0}: {1}", theGarageOutBack.GetHashCode(), c.Name);
}

//ICloneable!

// By default ICloneable returns a vague 'object', so type narrowing is useful
Pointy pointOne = new Pointy(1,2);
Console.WriteLine("Point One {0}", pointOne);

Pointy cloneOfPointOne = (Pointy)(pointOne.Clone());
Console.WriteLine("Clone of Point One {0}", pointOne);
Console.WriteLine("We cloned it! I can prove it! They aren't memory reference equal, right, program? {0}", !pointOne.Equals(cloneOfPointOne));

Console.WriteLine("Comparable and Sorting");
ComparableCar[] myCars = new ComparableCar[5];
myCars[0] = new ComparableCar("Rellemo", 0, 123);
myCars[1] = new ComparableCar("Elmo", 25, 456);
myCars[2] = new ComparableCar("Alfred", 99, 789);
myCars[3] = new ComparableCar("Ralfred", 87, 987);
myCars[4] = new ComparableCar("Slow Guy", 18, 321);

Console.WriteLine("Array pre-sorting");
foreach(ComparableCar car in myCars) {
    Console.WriteLine("{0} ({1})", car.CarID, car.Name);
}
Array.Sort(myCars);
Console.WriteLine("Array post-sorting {0}", myCars);
foreach(ComparableCar car in myCars) {
    Console.WriteLine("{0} ({1})", car.CarID, car.Name);
}

// Now using the custom Comparer class!
// Array.Sort(myCars, new CarComparer());// OR:
Array.Sort(myCars, ComparableCar.SortByName);
Console.WriteLine("Using custom name comparer class");
foreach(ComparableCar car in myCars) {
    Console.WriteLine("{0} ({1})", car.CarID, car.Name);
}
