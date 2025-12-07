namespace ReadOnly
{
    internal class Fraction
    {
        public int Numerator { get; set; }
        public int Denominator { get; set; }


        private List<string> Values = new List<string>() { "Vusal", "Huseyn", "Step", "Hesen", "Eli"};



        // []  => Overrloadingi yoxdur bunu  yerine indexer anlayisi var
        // property  kimi yazilish


        // indexer => property
        public string this[int index]
        {
            get => Values[index];
            set
            {
                Values[index] = value;
            }
        }




        public Fraction()
        {
            Numerator = 0;
            Denominator = 1;
        }

        public Fraction(int numerator, int denominator)
        {
            Numerator = numerator;
            Denominator = denominator;
        }

        public override string ToString()
        {
            return $"{Numerator} / {Denominator}";
        }


        // Binary operator overloading
        // +
        public static Fraction operator +(Fraction ot_1, Fraction ot_2)
        {
            int denum = ot_1.Denominator * ot_2.Denominator;
            int num = (ot_1.Numerator * ot_2.Denominator) + (ot_1.Denominator * ot_2.Numerator);
            return new Fraction(num, denum);
        }

        // -
        public static Fraction operator -(Fraction ot_1, Fraction ot_2)
        {
            int denum = ot_1.Denominator * ot_2.Denominator;
            int num = (ot_1.Numerator * ot_2.Denominator) - (ot_1.Denominator * ot_2.Numerator);
            return new Fraction(num, denum);
        }

        // *
        public static Fraction operator *(Fraction ot_1, Fraction ot_2)
        => new Fraction(ot_1.Numerator * ot_2.Numerator, ot_1.Denominator * ot_2.Denominator);



        public static bool operator ==(Fraction ot_1, Fraction ot_2)
            => ot_1.Numerator == ot_2.Numerator && ot_1.Denominator == ot_2.Denominator;

        public static bool operator !=(Fraction ot_1, Fraction ot_2)
            => ot_1.Numerator != ot_2.Numerator || ot_1.Denominator != ot_2.Denominator;



        // UNAR OPERATOR OVERLOADING
        public static Fraction operator-(Fraction other)
        {
            (other.Numerator, other.Denominator) = (-other.Numerator, other.Denominator);
            return other;
            //return new Fraction(-other.Numerator, other.Denominator);
        }


    }
}
