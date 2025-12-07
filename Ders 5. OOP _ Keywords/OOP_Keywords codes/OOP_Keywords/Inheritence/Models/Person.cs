namespace Inheritence.Models;

internal class Person
{
    public Guid Id { get; set; }
    public string ? Name { get; set; }
    public string  ?Surname { get; set; }
    public int Age { get; set; }
    public Person()
    {
        Id = Guid.NewGuid();
    }

    // Delegate of Constructor
    public Person( string name, string surname, int age)
        :this() 
    {
        Name = name;
        Surname = surname;
        Age = age;
    }
}


internal class Student: Person
{
    public float Score { get; set; }

    // Biz Delegate olaraq bildirmesekde Student aftomatik olaraq base class-in default constructoruna muraciet edir
    // Eyer Default constructor yoxdur error olacaq Cunki Olmayan birsheye muraciet etmek olmaz. Yada Biz Bile bile Ozumuz
    // base class-in herhansisa bir diger constructoruna muraciet ede bilerik.

    public Student()
    {
        
    }
    // delegate constructor
    public Student(string name, string surname, int age, float score)
        : base(name, surname, age)
    {
        Score = score;
    }


}