using System.Collections;

namespace CustomEnumerator;

//IEnumerable and IEnumerator
public class Garage: IEnumerable

// sneaky shortcut for IEnumerable implementation is to forward the request for the enumerator to the array that we already have.
{
    private Car[] arrayOfCars = new Car[2]; // 2-car Garage.

    public Garage() {
        arrayOfCars[0] = new Car("Jerri");
        arrayOfCars[1] = new Car("Perri");
    }

    public IEnumerable GetThoseCars(bool returnReversed) {
        return FullImp();

        IEnumerable FullImp() {
            if (returnReversed) {
                for(int i = arrayOfCars.Length - 1; i >= 0; i--) {
                    yield return arrayOfCars[i];
                }
            } else {
                foreach(Car c in arrayOfCars) {
                    yield return c;
                }
            }
        }
    }

    public IEnumerator GetEnumerator()
    {
        // Woah. Neat trick!
        return arrayOfCars.GetEnumerator();
    }

    // There is also the option of iterators.

    // public IEnumerator GetEnumerator() {
    //      NOTHING HAPPENS HERE UNTIL MOVENEXT IS CALLED ON THE RESULT. Guard Clauses can go here (start of function call before iteration)
    //     foreach(Car c in arrayOfCars) {
    //         yield return c; //essentially returns the point in execution of iteration (stops on each one until next)
    //     }
    // }
}

public class Car {
    public string Name { get; init; }
    public Car(string name) {
        Name = name;
    }
}
