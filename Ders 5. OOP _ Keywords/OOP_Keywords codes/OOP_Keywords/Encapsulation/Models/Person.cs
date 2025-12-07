namespace Encapsulation.Models;

public class Person
{
    //private string name;

    //// accessors
    //public string GetName() => name;
    //public void SetName(string name) => this.name = name;


    // Full Property
    private string name;
    public string Name
    {
        get => name;
        set
        {
            if (value.Length > 3)
                this.name = value;
            else
                throw new ArgumentException("Error");
        }
    }

    // Auto property
    public string Surname { get; set; }
    public int Age { get => 25; }
}
