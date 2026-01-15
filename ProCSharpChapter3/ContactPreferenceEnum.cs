enum EmployeeTypeEnum { // default System.Int32 but you can also use 'byte' if going to low memory device.
    Manager,
    Grunt,
    VicePresident
}

namespace FunWithBitwiseOperations {
    [Flags] //allows multiple values from an enum to be combined.
    public enum ContactPreferenceEnum: byte {
        None = 1,
        Email = 2,
        Phone = 4,
        PonyExpress = 6
    }
}