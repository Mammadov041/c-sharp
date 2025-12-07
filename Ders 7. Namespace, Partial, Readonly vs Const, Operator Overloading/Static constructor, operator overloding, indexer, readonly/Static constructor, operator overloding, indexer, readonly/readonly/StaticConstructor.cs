namespace ReadOnly
{
    internal class StaticConstructor
    {
        public string Name { get; set; }
        public string Surname{ get; set; }
        public int Age{ get; set; }

        public const int Score = 15;

        public readonly string FullName;

        public static readonly DateTime Date_;

        public StaticConstructor()
        {
            Name = "UnKnown";
            Surname = "UnKnown";
            Age = 0;
            FullName = Name + " " + Surname;
            Console.WriteLine("Default");
        }


        public StaticConstructor(string name, string surname, int age)
        {
            Name = name;
            Surname = surname;
            Age = age;
            FullName = Name + " " + Surname;
            Console.WriteLine("Param");
        }


        // static constructor => Butun class-larin static constructoru ola biler
        // Cemisi birdefe ishleyir. 
        static StaticConstructor()
        {
            Date_ = DateTime.Now;
            Console.WriteLine("Static COnstructor");
        }

    }
}
