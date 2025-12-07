/*
 
    1. String And Stringbuilder          +
    2. Yield Return                      + 
    3. Standart Interface                +
    4. Delegate


    ELAVE: Final Project Teach 
 */


#region StringANDStringBuilder

using newLesson;
using System.Diagnostics;

//string name = "";

//Stopwatch stopwatch = new Stopwatch();

//stopwatch.Start();

//for (int i = 0; i < 100000; i++)
//{
//    name += i.ToString();
//}
//stopwatch.Stop();
//Console.WriteLine(stopwatch.Elapsed);






//using System.Text;
//Stopwatch stopwatch = Stopwatch.StartNew();
//stopwatch.Start();
//StringBuilder name = new StringBuilder();
//for (int i = 0; i < 100000; i++)
//{
//    name.Append(i.ToString());
//}
//stopwatch.Stop();

//Console.WriteLine(stopwatch.Elapsed);

#endregion StringANDStringBuilder

#region YieldReturn



////Console.WriteLine(Some.Foo());

//var list = Some.Doo();

//foreach (var item in list)
//    Console.WriteLine(item);

#endregion YieldReturn




#region StandartInterface


//Person p1 = new Person("Vusal", "Agayev", 19);

////Person p2 = p1; // address Copy edilir
//Person? p2 = p1.Clone() as Person;

//p2!.Name = "Huseyn";

//Console.WriteLine(p1.Name);

//Person p1 = new Person("Vusal", "Agayev", 19);
//Person p2 = new Person("Vusal", "Agayev", 19);
//Person p3 = p2;

//if(p1.Equals(p2))
//{
//    Console.WriteLine("Hakuna");
//}




#endregion StandartInterface



#region Delegate


// Delegate  => reference type-dir. 
// Delegate user defiene type- kimidir.

// Delegate -> (c++ dili ile desek "Funtion Pointer")
// Delegate funksiyaya diger bir funksiyani parametr olaraq gondere bilmek ucundur.


internal class Program
{
    public delegate int MyDelegate();    // menim yaratdiqim delaget yeni user defien type-da deye bilerik
    public delegate int MyDelegate2(int a);

    public static void Print(MyDelegate a)
    {
        a.Invoke();
        Console.WriteLine("Hakuna Matata");
    }



    static public int Foo()
    {
        Console.WriteLine("Foo");
        return 15 + 5 / 3;
    }

    static public int Too()
    {
        Console.WriteLine("Too");
        return 15 + 5 / 3;
    }


    static public int Qoo()
    {
        Console.WriteLine("Qoo");
        return 15 + 5 / 3;
    }

    static public int Doo(int num)
    {
        Console.WriteLine("Doo");
        return 15 + 5 / 3;
    }


    public static void Main(string[] args)
    {
        //Print(); // call function

        //MyDelegate a = Foo;
        //MyDelegate b = new (Foo);
        //MyDelegate2 c = new (Doo);


        //// call Function on Delegate
        //a();
        //b();
        //c(15);

        //c.Invoke(25);
        //a.Invoke();
        //b.Invoke();

        // -------------------------------------
        // Operators
        // =   => init(initalize)
        // +=   => Toplama
        // -=   => Cixma

        MyDelegate my = Foo;
        my = Qoo;
        my += null;
        my += Too;

       


        foreach (var arg in my.GetInvocationList())
        {
            if(arg.Method.Name == "Qoo")
            {
                arg.DynamicInvoke();
            }
        }


        // 
        //Print(Foo);


    }
}

//Console.WriteLine(DelegateClass.Print);



#endregion Delegate















