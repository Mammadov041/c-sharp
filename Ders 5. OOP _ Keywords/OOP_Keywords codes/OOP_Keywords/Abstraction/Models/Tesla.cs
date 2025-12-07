namespace Abstraction.Models;


internal sealed class Tesla : Car
{
    public double KV { get; set; }

    public Tesla() { }
    public Tesla(string model, string vendor, DateTime date, double kv)
          : base(model, vendor, date)
    {
        KV = kv;
    }


    public override string ToString()
    {
        return base.ToString() + $"\n{KV}";
    }

    public override void Print()
    {
        Console.WriteLine(ToString());
    }
}


