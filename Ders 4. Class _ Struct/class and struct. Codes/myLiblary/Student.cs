namespace myLiblary;

public class Student
{

    public string Name { get; set; }
    public string Surname { get; set; }
    public int Age { get; set; }
    public string FullName { get => $"{Name} {Surname}"; }

    public Student(string name, string surname, int age)
    {
        Name = name;
        Surname = surname;
        Age = age;
    }

    public override string ToString()
    {
        string Text = $@"{FullName}, hemcinin menim yashim {Age} -dir";

        return Text;
    }





}
