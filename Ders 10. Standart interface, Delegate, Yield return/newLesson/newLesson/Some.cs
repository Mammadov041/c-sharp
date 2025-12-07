namespace newLesson;

internal class Some
{

    public static int Foo()
    {
        return 1;
        return 2;
        return 3;
        return 4;
    }


    // Yield Return => IEnumerable  return edir. Funksiyadan birden cox return yazib data qaytarmaq ucundur. 
                    // Datalar bize collection formasinda gelir
    public static IEnumerable<int> Doo()
    {
        yield return 1;
        yield return 2;
        yield return 3;
        yield return 4;
    }

    public static IEnumerable<int> Qoo()
    {
        int a = 10;
        yield return a;
        for (int i = 0; i < 10; i++)
        {
            a += i;
        }
        yield return a;
    }


}
