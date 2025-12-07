/*
    1. Record         +
    2. Ecapsulation   +
    3. Inheritence    +
    4. Polymorphism   +
    5. Abstraction    +
    6. Delegate Constructor  +
    7. Sealed => C++ Final   +
    8. Static Class
*/


/*
 // 1. Record  => Class-kimidir lakin Data kocurulmesinde daha optimaldir
// buna gorede data kocurulen zmaan  class-yerine recorda ustunluk veririr
record Person
{
    public int MyProperty { get; set; }
}
 */


using Encapsulation.Models;

Person person = new Person();
person.Name = "Test";
Console.WriteLine(person.Name);
