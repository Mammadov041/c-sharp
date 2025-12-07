using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface_Indexer
{
    internal class Some
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public List<int> Marks = new List<int>() { 10, 10, 12, 10 };

        // Indexer => property -ye oxsayir

        // Get data
        //public int this[int index] => Marks[index];


        // Hem get hemde set
        public int this[int index]
        {
            get => Marks[index]; 
            set
            {
                if (index >= 0 && index <= Marks.Count-1)
                {
                    Marks[index] = value;
                }
                else
                {
                    throw new Exception("Index error");
                }
            }
        }
    }
}
