using System.Threading.Channels;

namespace myLiblary;

//public class PointClass
//{
//    internal int x; // diger projectde istifade edile bilmez
//    public int y;

//    protected int z;

//    protected internal int w;

//    private protected int h;

//    void foo()
//    {
//        PointClass point = new PointClass();
//        point.w = w;
//    }
//}


public class PointClass
{
    // members => (Fields, Methods, Properties)
    public int x; 
    public int y;
    public int X { get { return x; } private init { } }
    public PointClass()
    {
        
    }
    public PointClass(int x, int y)
    {
        this.x = x;
        this.y = y;
        this.X = 15;
    }
}







