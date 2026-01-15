using System.Collections;
// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

// Some collection classes include: ArrayList, BitArray, Hashtable, Queue, SortedList, Stack.
ArrayList strArray = new ArrayList();
strArray.AddRange(new string[] {"First", "Second", "Third"});

// Number of items in ArrayList
Console.WriteLine("This collection has {0} items", strArray.Count);

strArray.Add("This is the fourth element");
System.Console.WriteLine("This collection now has {0} items", strArray.Count);


// System.Collections.Specialized has some cool members for niche use-cases (collection for optimal string storage etc)

// Why need generics at all?
// C# Boxing - store value type within Reference variable. IE set an 'object' equal to the value. you can unbox by casting it back to the value type.

//what are the practical uses?
// ArrayList built to operate on Objects needs to be unboxed. writeLine requires object types so it boxes them before output.
// You have to unox data into the same type that it was boxed into, even though it's a generic 'object'

// to have strongly typed collections, you could handle the casts in a wrapper function...



