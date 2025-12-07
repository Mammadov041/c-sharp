using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mime;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4.Models
{

    public interface A
    {
        void foo();
    }

    public class B : A
    {
        public void foo()
        {
            throw new NotImplementedException();
        }
    }

    public class C : A
    {
        public void foo()
        {
            throw new NotImplementedException();
        }
    }
    public class D : A
    {
        public void foo()
        {
            throw new NotImplementedException();
        }
    }
    public abstract class E
    {

    }

    public class Q : E
    {
        

    }
    internal static class Lesson
    {
        // Generic  

        public static void Nihad<T>()
        {
            Console.WriteLine("Hakunaaaaaa");
        }

        public static void Nihad<T>(T a, T b)
        {
            Console.WriteLine("Hakunaaaaaa22222");
        }


        // where  => keyword (template gelecek olan type-a qisitlama vermek ucundur)
        public static TResault FindName<T, TResault>(T name) where TResault : A,new()
        {
            return new TResault();
        }
    }
}
