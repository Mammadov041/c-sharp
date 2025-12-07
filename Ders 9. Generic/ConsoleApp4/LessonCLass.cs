using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4.Models
{

    internal class LessonCLass<TypeName> 
    {
        public readonly int a;
        public  int MyProperty { get { return a; } init { a = value; } }

        public LessonCLass()
        {
            a = 5;
        }

    }
}
