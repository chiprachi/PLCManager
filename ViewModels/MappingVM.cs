using PlcManager.Commands;
using PlcManager.Data;
using PlcManager.Infrastructure;
using PlcManager.Models;
using PlcManager.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace PlcManager.ViewModels;


public class MappingRowVM : BaseVM
{
    private readonly AppDbContext _db = new();

    public ObservableCollection<PlcTag> FromTags { get; set; } = new();
    public ObservableCollection<PlcTag> ToTags { get; set; } = new();

    private PlcConnection _fromPlc;
    public PlcConnection FromPlc
    {
        get => _fromPlc;
        set
        {
            _fromPlc = value;
            OnPropertyChanged();
            LoadFromTags();
        }
    }

    private PlcTag _fromTag;
    public PlcTag FromTag
    {
        get => _fromTag;
        set
        {
            _fromTag = value;
            OnPropertyChanged();
            FilterToTags();
        }
    }

    private PlcConnection _toPlc;
    public PlcConnection ToPlc
    {
        get => _toPlc;
        set
        {
            _toPlc = value;
            OnPropertyChanged();
            LoadToTags();
        }
    }

    private PlcTag _toTag;
    public PlcTag ToTag
    {
        get => _toTag;
        set
        {
            _toTag = value;
            OnPropertyChanged();
        }
    }

    // 🔹 Load FROM tags
    private void LoadFromTags()
    {
        FromTags.Clear();

        if (FromPlc == null) return;

        var tags = _db.PlcTags.Where(x => x.PlcId == FromPlc.Id).ToList();

        foreach (var tag in tags)
            FromTags.Add(tag);
    }

    // 🔹 Load TO tags
    private void LoadToTags()
    {
        ToTags.Clear();

        if (ToPlc == null) return;

        var tags = _db.PlcTags.Where(x => x.PlcId == ToPlc.Id).ToList();

        foreach (var tag in tags)
            ToTags.Add(tag);

        FilterToTags();
    }

    // 🔥 Filter ToTags ≠ FromTag
    private void FilterToTags()
    {
        if (FromTag == null || ToPlc == null) return;

        var filtered = _db.PlcTags
            .Where(x => x.PlcId == ToPlc.Id && x.Id != FromTag.Id)
            .ToList();

        ToTags.Clear();

        foreach (var tag in filtered)
            ToTags.Add(tag);
    }

}

public class MappingVM : BaseVM
{
    private readonly PlcService _plcService = new();

    public ObservableCollection<PlcConnection> PlcConnections { get; set; }
    public ObservableCollection<MappingRowVM> Rows { get; set; } = new();

    public ICommand AddRowCommand => new RelayCommand(AddRow);
    public ICommand StartMappingCommand => new RelayCommand(StartMapping);

    public MappingVM()
    {
        using var db = new AppDbContext();
        PlcConnections = new ObservableCollection<PlcConnection>(db.PlcConnections.ToList());

        Rows.Add(new MappingRowVM());
    }

    // ➕ Clone row
    private void AddRow(object parameter)
    {
        System.Diagnostics.Debug.WriteLine("Add clicked");
        if (parameter is not MappingRowVM currentRow)
            return;

        var index = Rows.IndexOf(currentRow);

        Rows.Insert(index + 1, new MappingRowVM());
    }

    // 🚀 START ENGINE
    private void StartMapping(object obj)
    {
        System.Diagnostics.Debug.WriteLine("Start Mapping Clicked");
        var mappings = new List<TagMapping>();

        foreach (var row in Rows)
        {
            // ❌ Validation
            if (row.FromPlc == null || row.ToPlc == null ||
                row.FromTag == null || row.ToTag == null)
                continue;

            // ❌ Prevent duplicate mapping
            bool exists = mappings.Any(m =>
                m.FromPlc.Id == row.FromPlc.Id &&
                m.FromTag.Id == row.FromTag.Id &&
                m.ToPlc.Id == row.ToPlc.Id &&
                m.ToTag.Id == row.ToTag.Id);

            if (exists)
                continue;

            mappings.Add(new TagMapping
            {
                FromPlc = row.FromPlc,
                FromTag = row.FromTag,
                ToPlc = row.ToPlc,
                ToTag = row.ToTag
            });

            // 🔌 Ensure PLC started
            _plcService.Start(row.FromPlc);
            _plcService.Start(row.ToPlc);
        }

        var engine = new MappingEngine(_plcService, mappings);
        engine.Start();
    }
}