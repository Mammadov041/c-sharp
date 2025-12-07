namespace Models;

public class Student
{
	public int Id { get; set; }
	public string? Name { get; set; }
	public string? Surname { get; set; }
	public float Score { get; set; }
	public DateOnly BirthDate { get; set; }


	public static List<Student> GetStudents() => new List<Student>
	{
		new Student{ Id = 1, Name = "XXX", Surname = "XXX", Score = 10, BirthDate = new DateOnly(0000, 0, 00) },
		new Student{ Id = 1, Name = "XXX", Surname = "XXX", Score = 10, BirthDate = new DateOnly(0000, 0, 00) }
	};

	public override string ToString() => $@"
Id: {Id}
Name: {Name}
Surname: {Surname}
Score: {Score}
BirthDate: {BirthDate.ToShortDateString()}";

}