namespace Extent;

internal static class MyExtention
{
    public static int WordCount(this string str)
    {
        return str.Split(" ").Length;
    }




    public static int FindIndexFromLast(this string str, string symbol)
    {
        return str.Split(" ").Length;
    }


    public static string GetConvertToString(this double num)
    {
        return num.ToString();
    }


}
