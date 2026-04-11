using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlcManager.Models
{
    public class TagMapping
    {
        public int Id { get; set; }

        public int FromPlcId { get; set; }
        public int FromTagId { get; set; }

        public int ToPlcId { get; set; }
        public int ToTagId { get; set; }

        // Navigation (optional but useful)
        public PlcConnection FromPlc { get; set; }
        public PlcTag FromTag { get; set; }

        public PlcConnection ToPlc { get; set; }
        public PlcTag ToTag { get; set; }

        // 🔥 Runtime properties
        public object CurrentValue { get; set; }
        public bool IsActive { get; set; }
    }
}
