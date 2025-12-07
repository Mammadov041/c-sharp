using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReadOnly
{
    public class Person
    {
        public Person(int id, string? name, string? username, string? email)
        {
            this.id = id;
            this.name = name;
            this.username = username;
            this.email = email;
        }
        public Person()
        {
            
        }

        public int id { get; set; }

        public string? name { get; set; }
        public string? username { get; set; }
        public string? email { get; set; }
    }
}
