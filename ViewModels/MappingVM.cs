using Microsoft.EntityFrameworkCore;
using PlcManager.Commands;
using PlcManager.Data;
using PlcManager.Infrastructure;
using PlcManager.Models;
using PlcManager.Services;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using System.ComponentModel;
using System.Linq;

namespace PlcManager.ViewModels;


public class MappingRowVM : INotifyPropertyChanged
{
    public ObservableCollection<PlcTag> FromTags { get; set; } = new();
    public ObservableCollection<PlcTag> ToTags { get; set; } = new();

    private PlcConnection _fromPlc;
    public PlcConnection FromPlc
    {
        get => _fromPlc;
        set
        {
            _fromPlc = value;
            LoadFromTags();
            OnPropertyChanged(nameof(FromPlc));
        }
    }

    private PlcConnection _toPlc;
    public PlcConnection ToPlc
    {
        get => _toPlc;
        set
        {
            _toPlc = value;
            LoadToTags();
            OnPropertyChanged(nameof(ToPlc));
        }
    }

    public PlcTag FromTag { get; set; }
    public PlcTag ToTag { get; set; }

    private void LoadFromTags()
    {
        if (FromPlc == null) return;

        using var db = new AppDbContext();
        var tags = db.PlcTags.Where(x => x.PlcId == FromPlc.Id).ToList();

        FromTags.Clear();
        foreach (var t in tags)
            FromTags.Add(t);
    }

    private void LoadToTags()
    {
        if (ToPlc == null) return;

        using var db = new AppDbContext();
        var tags = db.PlcTags.Where(x => x.PlcId == ToPlc.Id).ToList();

        ToTags.Clear();
        foreach (var t in tags)
            ToTags.Add(t);
    }

    public event PropertyChangedEventHandler PropertyChanged;
    protected void OnPropertyChanged(string name)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}



public class MappingVM : INotifyPropertyChanged
{
    public ObservableCollection<MappingRowVM> Rows { get; set; } = new();
    public ObservableCollection<TagMapping> SavedMappings { get; set; } = new();
    public ObservableCollection<PlcConnection> PlcConnections { get; set; } = new();

    private readonly PlcService _plcService = new();
    private MappingEngine _engine;

    public MappingVM()
    {
        LoadPlcs();
        LoadMappings();

        Rows.Add(new MappingRowVM());
    }

    // ---------------- LOAD DATA ----------------

    private void LoadPlcs()
    {
        using var db = new AppDbContext();
        var plcs = db.PlcConnections.ToList();

        PlcConnections = new ObservableCollection<PlcConnection>(plcs);
        OnPropertyChanged(nameof(PlcConnections));
    }

    private void LoadMappings()
    {
        using var db = new AppDbContext();

        var data = db.TagMappings
            .Include(x => x.FromPlc)
            .Include(x => x.ToPlc)
            .Include(x => x.FromTag)
            .Include(x => x.ToTag)
            .ToList();

        SavedMappings = new ObservableCollection<TagMapping>(data);
        OnPropertyChanged(nameof(SavedMappings));
    }

    // ---------------- ADD MAPPING ----------------

    public ICommand AddRowCommand => new RelayCommand(AddRow);

    private void AddRow(object obj)
    {
        if (obj is not MappingRowVM row)
            return;

        if (row.FromPlc == null || row.ToPlc == null ||
            row.FromTag == null || row.ToTag == null)
        {
            MessageBox.Show("Complete all fields");
            return;
        }

        using var db = new AppDbContext();

        var mapping = new TagMapping
        {
            FromPlcId = row.FromPlc.Id,
            FromTagId = row.FromTag.Id,
            ToPlcId = row.ToPlc.Id,
            ToTagId = row.ToTag.Id
        };

        db.TagMappings.Add(mapping);
        db.SaveChanges();

        LoadMappings();

        // Add new empty row (clone behavior)
        Rows.Add(new MappingRowVM());
    }

    // ---------------- DELETE ----------------

    public ICommand DeleteMappingCommand => new RelayCommand(DeleteMapping);

    private void DeleteMapping(object obj)
    {
        if (obj is not TagMapping map)
            return;

        using var db = new AppDbContext();

        var item = db.TagMappings.FirstOrDefault(x => x.Id == map.Id);
        if (item != null)
        {
            db.TagMappings.Remove(item);
            db.SaveChanges();
        }

        SavedMappings.Remove(map);
    }

    // ---------------- START / STOP ----------------

    public ICommand StartMappingCommand => new RelayCommand(StartMapping);
    public ICommand StopMappingCommand => new RelayCommand(_ => _engine?.Stop());

    private void StartMapping(object obj)
    {
        using var db = new AppDbContext();

        var mappings = db.TagMappings
            .Include(x => x.FromPlc)
            .Include(x => x.ToPlc)
            .Include(x => x.FromTag)
            .Include(x => x.ToTag)
            .ToList();

        if (!mappings.Any())
        {
            MessageBox.Show("No mappings found");
            return;
        }

        _engine = new MappingEngine(_plcService, mappings);
        _engine.Start();

        SavedMappings = new ObservableCollection<TagMapping>(mappings);
        OnPropertyChanged(nameof(SavedMappings));
    }

    // ---------------- PROPERTY CHANGED ----------------

    public event PropertyChangedEventHandler PropertyChanged;
    protected void OnPropertyChanged(string name)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}