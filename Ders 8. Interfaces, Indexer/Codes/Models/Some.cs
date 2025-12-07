using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface_Indexer.Models
{


    interface IA
    {
        public void Foo();
    
        public void Bar()
        {
            Console.WriteLine("IA Inerface");
        }
    }



    internal class Some : IA
    {
        public void Foo()
        {
            Console.WriteLine("FOO");
        }
        public void Bar()
        {
 
            Console.WriteLine("Some class");
        }

    }
}
