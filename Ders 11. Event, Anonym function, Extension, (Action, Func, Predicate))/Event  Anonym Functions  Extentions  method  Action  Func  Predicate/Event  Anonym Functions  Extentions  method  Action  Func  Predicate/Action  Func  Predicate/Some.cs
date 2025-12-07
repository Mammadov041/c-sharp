namespace Action__Func__Predicate;

internal static class Some
{
    public delegate void MyVoidDelegate();
    public static void Step() =>
        Console.WriteLine("Step It Academy");

    public static void Step_1(int num) =>
        Console.WriteLine("Step It Academy");
    public static void Step_2(int num, double a, string b) =>
        Console.WriteLine("Step It Academy");



    public static int Calculate() => 10;
    public static double Calculate_1(int num_1, string name) => 10;
    public static bool Compare(int a) => a > 10;


    // ---------------------------------------------------
    public static void Foo()
    {
        // Code
        // Code
        // Code
        throw new Exception();
        // Code
        // Code
        // Code
    }


    public static void Doo()
    {
        // Code
        // Code
        // Code
        throw new Exception();
        // Code
        // Code
        // Code
    }

    public static void Too()
    {
        // Code
        // Code
        // Code
        throw new Exception();
        // Code
        // Code
        // Code
    }


    public static void CallFunction(Action action)
    {
        try
        {
            action.Invoke();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
        }
    }
}
