namespace Anonym;

internal static class Some
{
    public static bool MyPre(int num) => num % 2 == 0;

    public static bool FindMenfi(int num) => num < 0;

    public static void Foo(Func<int, string> param)
    {
        param.Invoke(150);
    }

}
