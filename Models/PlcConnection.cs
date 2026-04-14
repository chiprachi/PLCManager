using System.Collections.Generic;

namespace PlcManager.Models
{
    public class PlcConnection
    {
        public int Id { get; set; }

        public string Name { get; set; }
        public string IpAddress { get; set; }

        public short Rack { get; set; }
        public short Slot { get; set; }

        // 🔥 ADD THIS (VERY IMPORTANT)
        public ICollection<PlcTag> Tags { get; set; } = new List<PlcTag>();
    }
}