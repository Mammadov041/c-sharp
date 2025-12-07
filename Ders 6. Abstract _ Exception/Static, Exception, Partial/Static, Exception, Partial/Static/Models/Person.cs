namespace Static.Models;


// static Class
// static Memmber => Object yaradilmadan birbasa class adindan muraciet edilib istifade edilmesi ucundur
                    // Object uzerinden hecbir halda muraciet edile bilmir

internal class Person
{
    public int Id { get; set; }
    public string Name { get; set; }
    public static string QanQrupu { get; set; }


    public void Foo()
    {
        Console.WriteLine("Foo");
    }

    public static void Doo()
    {
        Console.WriteLine("Doo");
    }

}
