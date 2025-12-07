namespace Partial.Models
{
    internal partial class Car
    {
        public int Id { get; set; }
        public string Make { get; set; }
        public string Vendor { get; set; }

        public partial void Foo();
    }


    internal partial class Car
    {
        public partial void Foo()
        {

        }
    }
}