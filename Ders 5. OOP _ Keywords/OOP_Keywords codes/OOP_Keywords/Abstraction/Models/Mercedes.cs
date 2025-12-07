namespace Abstraction.Models;


internal class Mercedes : Car
{
    public bool isAMG { get; set; }

    public Mercedes() { }
    public Mercedes(string model, string vendor, DateTime date, bool isamg)
          : base(model, vendor, date)
    {
        isAMG = isamg;
    }
  

    public sealed override string ToString()
    {
        return base.ToString() + $"\n{isAMG}";
    }

    public sealed override void Print()
    {
        Console.WriteLine(ToString());
    }
}


//internal class A: Mercedes
//{
//    public override void Print()
//    {
//        base.Print();
//    }

//    public override string ToString()
//    {
//        return base.ToString();
//    }
//}