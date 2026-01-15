using System;

namespace Exceptions;

public class Radio
{
    public void TurnOn(bool on) {
        Console.WriteLine(on ? "Jamming" : "Not On");
    }
}

public class Car {
    public const int MaxSpeed = 100;

    public int CurrentSpeed { get; set; } = 0;
    public string Name { get; set; } = "";

    private bool _carIsDead;

    private readonly Radio _musicBox = new Radio();

    public Car() {}

    public Car(string name, int speed) {
        CurrentSpeed = speed;
        Name = name;
    }

    public void CrankTunes(bool state) {
        this._musicBox.TurnOn(state);
    }

    public void Accelerate(int delta) {
        if (_carIsDead) Console.WriteLine("{0} died. Sadly.", Name);
        else {
            CurrentSpeed += delta;
            if (CurrentSpeed > MaxSpeed) {
                CurrentSpeed = 0;
                _carIsDead = true;
                throw new Exception($"{Name} has left this realm."){
                    HelpLink = "http://localhost",
                    // Data property - relevant other info (IDictionary implementation)
                    Data = {
                        {"Timestamp",$"The car died at {DateTime.Now}"},
                        {"Cause","Weawwy Big Speed"}
                    }
                };
            }
            Console.WriteLine("New Cur Speed {0}", CurrentSpeed);
        }
    }

    public void AccelerateWithFancyException(int delta) {
        if (delta < 0) {
            throw new ArgumentOutOfRangeException(nameof(delta), "Speed to loow bruh"); //nameof returns a string with the name of object - safeer way to refer to objects methods and vars
        }
        if (_carIsDead) Console.WriteLine("{0} died. Sadly.", Name);
        else {
            CurrentSpeed += delta;
            if (CurrentSpeed > MaxSpeed) {
                CurrentSpeed = 0;
                _carIsDead = true;
                // throw new CarDeadException("$Overheated BIG OOF DAWG", "Abundance of Speed", DateTime.Now) {
                //     HelpLink = "www.help.me"
                // }; // OR:
                throw new FancyCarDeadException("Idiocy", DateTime.Now, $"{Name} died.") {
                    HelpLink = "Who even needs this?"
                };
            }
            Console.WriteLine("New Cur Speed {0}", CurrentSpeed);
        }
    }
}
// Generally, a class like this is just to strongly type errors and allow applications to function differently based on different exceptions.
public class CarDeadException : ApplicationException {
    public DateTime ErrorTimeStamp {get; set; }

    public string RootCause {get; set; } = String.Empty;

    public CarDeadException() {}
    public CarDeadException(string message, string cause, DateTime time): base(message) {
        RootCause = cause;
        ErrorTimeStamp = time;
    }

    // public override string Message => $"Car Error: {_messageDetails}"; if you want to override for some reason, otherwise use parent constructor
}

// True Kosher exception class.
// 1. Derives from Exception
// 2. Defines def constructor and default that sets Message
// 3. Constructor to handle inner exceptions

public class FancyCarDeadException : ApplicationException {
    public string _messageDetails = String.Empty;
    public DateTime ErrorTimestamp { get; set; }

    public string RootCause {get; set; } = String.Empty;


    public FancyCarDeadException() {}

    public FancyCarDeadException(string cause, DateTime time) : this(cause,time,string.Empty) {}

    public FancyCarDeadException(string cause, DateTime time, string message) : this(cause,time,message, new Exception())   {   }

    public FancyCarDeadException(string cause, DateTime time, string message, System.Exception inner) :base(message, inner) {
        RootCause = cause;
        ErrorTimestamp = time;
    }
}