using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface_Indexer
{

    // interface daxilinde Property ola biler ve mutleq Public olmalidir

    /*
       public property
       static constructor
       method
       const field
       static field 
    */


    interface IA 
    {
      
      
        public string Name { get; set; }
        public void Foo();

    }


    interface IB
    {
        public void Doo();
        public void Foo();

    }


    internal class SooMe : IA, IB
    {
        private int a = 10;
        public string Name { get => a.ToString(); set { a = Convert.ToInt32(value); } }

        public void Doo()
        {
            throw new NotImplementedException();
        }
        public void Foo()
        {
            Console.WriteLine("Salam");
        }

        void IA.Foo()
        {
            Console.WriteLine("IA FOO");
        }

        public void IB.Foo()
        {
            Console.WriteLine("IB FOO");
        }
       
    }
}
