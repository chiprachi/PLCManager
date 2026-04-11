using System.Windows;
using PlcManager.Data;
using PlcManager.Models;
using System.Linq;

namespace PlcManager;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        using (var db = new AppDbContext())
        {
            // 🔥 STEP 1: Delete existing DB
           //db.Database.EnsureDeleted();

            // 🔥 STEP 2: Create fresh DB
            db.Database.EnsureCreated();

            // 🔥 STEP 3: Seed data (SAFE way)
            //var plc1 = new PlcConnection { Name = "PLC1", IpAddress = "192.168.0.1" };
            //var plc2 = new PlcConnection { Name = "PLC2", IpAddress = "192.168.1.10" };

            //db.PlcConnections.AddRange(plc1, plc2);
            //db.SaveChanges(); // important to generate IDs

            //db.PlcTags.AddRange(
            //    new PlcTag { PlcId = plc1.Id, TagName = "Tag1", Address = "DB1.DBW0", DataType = "Int" },
            //    new PlcTag { PlcId = plc1.Id, TagName = "Tag2", Address = "DB1.DBW2", DataType = "Int" },

            //    new PlcTag { PlcId = plc2.Id, TagName = "TagA", Address = "DB2.DBW0", DataType = "Int" },
            //    new PlcTag { PlcId = plc2.Id, TagName = "TagB", Address = "DB2.DBW1", DataType = "Int" },
            //    new PlcTag { PlcId = plc2.Id, TagName = "TagC", Address = "DB2.DBW2", DataType = "Int" }
            //);

            //db.SaveChanges();
        }
    }
}