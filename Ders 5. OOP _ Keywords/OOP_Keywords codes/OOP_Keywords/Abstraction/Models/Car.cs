

namespace Abstraction.Models;

internal abstract class Car
{
    public Guid Id { get; set; }
    public string Model { get; set; }
    public string Vendor { get; set; }
    public DateTime Date { get; set; }

    public Car()
    {
        Id = Guid.NewGuid();
    }

    public Car(string model, string vendor, DateTime date)
        : this()
    {
        Model = model;
        Vendor = vendor;
        Date = date;
    }

    public abstract void Print();

    public override string ToString()
    {
        return $"{Id}\n{Vendor}\n{Model}\n{Date}";
    }

}
