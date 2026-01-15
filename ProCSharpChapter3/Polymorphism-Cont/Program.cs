// See https://aka.ms/new-console-template for more information
using System;
using Shapes;

Hexagon hex = new Hexagon("Giggity");
hex.Draw();

Console.WriteLine();
Circle cir = new Circle("Circley");
cir.Draw();

CastingExamples();

// even if a method is shadowing another method from a base class, you can invoke it with a cast.
// ((Circle)cir).Draw();

static void CastingExamples() {
    // Object - "Circle Is-An Object"
    Object cir = new Circle();
    Shape circ = new Circle(); 
    // casting law - when two classes "is-a" - always safe to store a narrower class as a base class. Implicit Cast.

    // What happens if you declare it too wide and need to narrow? Say you needed 'cir' as a Circle.
    // Explicit cast needed 
    // (Circle)cir;

    // Explicit cast: -> evaluated at RUNTIME, not compile time.. so you won't see the horrors until after
    // Employee emp = (Employee)cir;

    // AS keyword, quickly determine at runtime if classes are compatible. 

    // Use AS to test compatibility. returns null if not successful

    Object circObj = cir as Object;
    if (circObj != null) {
        Console.WriteLine("circObj is compatible with Object");
    }

    // IS keyword returns a boolean if the type comparison is true -> runtime check
    // It also functions as an assignment. 
    if (circObj is Shape shape) {
        Console.WriteLine("Circ is shape!");
    }

    // More pattern matching with 'is'.
    if (circObj is not Hexagon) {
        Console.WriteLine("Circle not a hexagon");
    }

    // if you add a variable after the is you can assign it on success
    if (circObj is Circle c) {
        Console.WriteLine("circObj coerced is a Circle {0}", c.GetType());
    }

    // you can do a really weird catch-all too for some reason
    if (circObj is var _ ) {
        // why would you want this? See page 571 of Pro C#
    }

    // Pattern matching switch statement can be handy with this. Want to check if a variable is a type and then do something specific with it's narrower type? Look no further!
}

// OMG it's time for System.Object.