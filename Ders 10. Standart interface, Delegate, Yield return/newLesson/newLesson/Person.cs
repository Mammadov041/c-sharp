namespace newLesson;

#nullable disable  // warning-i sondurmek ucundur
internal class Person : ICloneable, IEquatable<Person>
{
    // Standart Interface

    // ICloneable  -> Interface-inden implement eden herbir class-da Mutrlqe shekilde Clone methodu olmalidir
    // Clone methodunun return type-i object -dir cunki bu interface-den herbir class implement ede biler


    // IEquatable  -> herhansisa class-imizia reference gore deyilde Deyere gore muqayise methodu yazmaq istesek bu interface istifade ede bilerik
        // Equals methodu yazmaqa mecbur edir


    // IEnumerator




    public string Name { get; set; }
    public string Surname { get; set; }
    public int Age { get; set; }
    public Person()
    {
        Name = default;
        Surname = default;
        Age = default;
    }
    public Person(string name, string surname, int age)
    {
        Name = name;
        Surname = surname;
        Age = age;
    }

    // MY Clone method
    //public Person Clone()
    //{
    //    return new Person(Name, Surname, Age);
    //}


    public object Clone()
    {
        return new Person(Name, Surname, Age);
    }

    // Object- den gelenide istifade ede bilerik.
    // IEquatable  gelenide istifade ede bilerik



    public bool Equals(Person other) =>
       this.Name == other.Name && this.Age == other.Age && this.Surname == other.Surname;
}
