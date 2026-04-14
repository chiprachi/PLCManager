using PlcManager.Data;
using PlcManager.Models;
using System.ComponentModel;
using System.Linq;

public class ExampleVM : IDataErrorInfo
{
    // ===================== PROPERTIES =====================

    public string Name { get; set; }
    public string Address { get; set; }
    public string DataType { get; set; }

    // Example dependency (like your DB)
    private readonly AppDbContext _db = new();

    public PlcConnection SelectedPlc { get; set; }

    // ===================== VALIDATION =====================

    public string this[string columnName]
    {
        get
        {
            switch (columnName)
            {
                case nameof(SelectedPlc):
                    if (SelectedPlc == null)
                        return "Select PLC";
                    break;

                case nameof(Name):
                    if (string.IsNullOrWhiteSpace(Name))
                        return "Name is required";

                    // 🔥 Duplicate check example
                    if (SelectedPlc != null &&
                        _db.PlcTags.Any(x =>
                            x.PlcId == SelectedPlc.Id &&
                            x.TagName == Name))
                        return "Duplicate entry";
                    break;

                case nameof(Address):
                    if (string.IsNullOrWhiteSpace(Address))
                        return "Address is required";
                    break;

                case nameof(DataType):
                    if (string.IsNullOrWhiteSpace(DataType))
                        return "Select Data Type";
                    break;
            }

            return null; // ✅ No error
        }
    }

    // Not used but required
    public string Error => null;
}