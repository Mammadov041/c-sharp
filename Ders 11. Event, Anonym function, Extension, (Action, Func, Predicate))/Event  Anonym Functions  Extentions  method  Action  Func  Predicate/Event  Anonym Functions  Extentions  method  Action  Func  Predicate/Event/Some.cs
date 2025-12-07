namespace Event;

internal class NumberControl
{

    public event Func<int,bool> NumberStatus;


    public NumberControl(Func<int, bool> param)
    {
        NumberStatus += param;
    }
    // property

    private int num;

    public int Num
    {
        get { return num; }
        set 
        { 
            if(NumberStatus.Invoke(value))
            {
                num = value;
            }
            else
            {
                throw new InvalidOperationException();
            }
        
        }
    }



}
