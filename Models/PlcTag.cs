using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlcManager.Models
{
    public class PlcTag
    {
        public int Id { get; set; }

        public int PlcId { get; set; }

        // 🔥 ADD THIS (IMPORTANT)
        public PlcConnection Plc { get; set; }

        public string TagName { get; set; }
        public string Address { get; set; }
        public string DataType { get; set; }
    }
}
