using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Srialization___.Models
{
    [Serializable]
    public class User
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        public string? name { get; set; }
        public string? username { get; set; }
        public string? email { get; set; }
        public Address? address { get; set; }

        public string? phone { get; set; }
        public string? website { get; set; }

        public Company? company{ get; set; }
    }
}
