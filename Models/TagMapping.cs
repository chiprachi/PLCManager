using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlcManager.Models
{
    public class TagMapping
    {
        public PlcConnection FromPlc { get; set; }
        public PlcTag FromTag { get; set; }
        public PlcConnection ToPlc { get; set; }
        public PlcTag ToTag { get; set; }
    }
}
