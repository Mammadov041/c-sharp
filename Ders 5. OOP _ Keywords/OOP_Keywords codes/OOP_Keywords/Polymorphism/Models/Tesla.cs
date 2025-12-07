namespace Polymorphism.Models;

internal class Tesla : Car
{
    public double KV { get; set; }

    public Tesla() {}
    public Tesla(string model, string vendor, DateTime date, double kv)
          : base(model, vendor, date)
    {
        KV = kv; 
    }

    // overried => ustunluk BAse-den Derive-da kecir 
    // new      => 
    public override void Print()
    {
        base.Print();
        Console.WriteLine($"{KV}");
    }

    public override string ToString()
    {
        return base.ToString() + $"\n{KV}";
    }
}
