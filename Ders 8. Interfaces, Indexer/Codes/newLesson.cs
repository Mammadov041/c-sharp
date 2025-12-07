using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface_Indexer
{

    // Inheritence  (is a)
    // Association  (has a)

    // -------------------------------
    // Interface    (can do)

    // Qeyd: Bir classs ancaq bir classdan inheritence ede biler lakin istenilen qeder INTERFACE-den  implement ede biler


    // Struct -da inheritence olmur lakin stract istenilen qeder interfacxe-den implement ede biler

    // Interface-de  objecti yaradilmir. Constructor yoxdur
    // Interface daxilindeki memberler default olaraq Public-dir



    // static constructor
    interface IElectronic
    {
        public void Foo();
        public void Doo();

        static IElectronic()
        {

        }
        
    }
    

    class Printer : IElectronic, IEquatable<Int32>
    {
        public void Doo()
        {
            Console.WriteLine("Printer DOOOOOOOOO");
        }

        public bool Equals(int other)
        {
            throw new NotImplementedException();
        }

        public void Foo()
        {
            Console.WriteLine("Printer FOOOOOOOO");
        }
    }

    class Scaner : IElectronic
    {
        public void Doo()
        {
            Console.WriteLine("ScanerDOOOOOO");
        }

        public void Foo()
        {
            Console.WriteLine("Scaner FOOOOOOOOOO");
        }
    }








}
