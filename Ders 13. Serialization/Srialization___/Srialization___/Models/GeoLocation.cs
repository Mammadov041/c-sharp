using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Srialization___.Models
{
    [Serializable]
    public class GeoLocation
    {
        public string? lat { get; set; }
        public string? lng { get; set; }
    }
}
