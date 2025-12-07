namespace myLiblary;

public class Person
{
    // members => (Fields, Methods, Properties)

    private string name; // field
    public void SetName(string name)
    {
        this.name = name;
    }

    public string GetName() => this.name;

    //public string GetName()
    //{
    //    return this.name;
    //}




    //Properties =|> oz daxilinde get ve set saxlayan hazir bir Memberdir

    // Full property

    private string surname;

    public string Surname
    {
        get { return this.surname; }
        set 
        {
            if (value.Length > 3)
                this.surname = value;
            else
                throw new Exception("Error");

        }
    }


    // Auto property
    public int Age { get; set; }
    public string FullName { get { return $"{name} {Surname}"; }  }


    // init (initalize)
    public string FatherName { get; init; }


    public Person(string fathername)
    {
        FatherName = fathername;
    }














    public void print() // Method
    {

    }
}
