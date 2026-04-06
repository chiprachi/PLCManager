using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlcManager.Models
{
    public class PlcConnection
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string IpAddress { get; set; }
        public short Rack { get; set; } = 0;
        public short Slot { get; set; } = 1;
    }
}
