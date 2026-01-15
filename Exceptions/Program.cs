// See https://aka.ms/new-console-template for more information
using Exceptions;
using System.Collections;

// Exceptions in Code!

// Console.WriteLine("Hello, World!");

// Car car = new Car("Sixty", 60);
// car.CrankTunes(true);
// try {
//     car.Accelerate(45);
// } catch (Exception e) {
//     // if an Exception is a SystemException it comes directly from .NET.
//     NullReferenceException refEx = new NullReferenceException();
//     Console.WriteLine("NullRef is a system exception? {0}, our error from Car is a system exception? {1}", refEx is SystemException, e is SystemException);
//     Console.WriteLine("Method: {0}", e.TargetSite); //System.Reflection.MethodBase object
//     Console.WriteLine("\n*** Error! ***"); 

//     Console.WriteLine("Member name: {0}", e.TargetSite); 

//     Console.WriteLine("Class defining member: {0}", 
//     e.TargetSite.DeclaringType); 

//     Console.WriteLine("Member type: {0}", 
//     e.TargetSite.MemberType); 

//     Console.WriteLine("Message: {0}", e.Message); 

//     Console.WriteLine("Source: {0}", e.Source);
//     Console.WriteLine("Stack: {0}", e.StackTrace);
//     Console.WriteLine("Help Link: {0}", e.HelpLink);
//     Console.WriteLine("Custom Data");
//     foreach(DictionaryEntry entry in e.Data) {
//         Console.WriteLine("-> {0}: {1}", entry.Key, entry.Value);
//     }
// }

// //App-level exceptions extend ApplicationException.
// car = new Car("Billy Bob", 99);
// try {
//     car.AccelerateWithFancyException(2);
// } catch (CarDeadException e) {
//     Console.WriteLine("App exception!");
//     Console.WriteLine(e.Message);
//     Console.WriteLine(e.ErrorTimeStamp);
//     Console.WriteLine(e.RootCause);

//     // What about multiple exception processing?

// }

// Multiple Exceptions!
Console.WriteLine("Multiple Exceptions \n");

Car theCar = new Car("Rooster", 99);
try {
    theCar.AccelerateWithFancyException(-100);
    // Make sure tiering doesn't conflict - don't catch a more general Exception than the one below - it won't be handled how you expect.
} catch (FancyCarDeadException e) when (e.ErrorTimestamp.DayOfWeek != DayOfWeek.Friday) { //when gives more conditions to excetion handling.
    // When Friday, do nothing.
    Console.WriteLine("Regular FancyCarDeadException {0}", e.Message);
        // what if you had another Exception while processing another? Try catch nested and supply next error as inner exception
    try {
        throw new Exception("Another one.");
    } catch (Exception ex) {
        throw new FancyCarDeadException(e.RootCause, e.ErrorTimestamp, e.Message, ex); //second catch is the 'inner' exception passed to parent object.
    }
} catch (ArgumentOutOfRangeException e) {
    Console.WriteLine("Caught argumentOutOfRange {0}", e.Message);
}

// general catch statements work too: catch {} => maybe handle all errors generally?
// it is also permissable to rethrow catch (e) throw;... general throw preseres context of original target.

// finally block
try {
    Console.WriteLine("Oh yes!");
} catch (Exception e) {
    Console.WriteLine("Oh no!");
} finally // always runs 
{
    Console.WriteLine("All done. For better or worse");
};

//Exception filters ('new'). 'When' keyword: executed only if condition holds true.

// If you don't catch one and you're in Visual Studio debug, it will pause and show the information about the Exception to you.
