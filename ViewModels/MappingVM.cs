using Microsoft.EntityFrameworkCore;
using PlcManager.Commands;
using PlcManager.Data;
using PlcManager.Infrastructure;
using PlcManager.Models;
using PlcManager.Services;
using System.Collections.ObjectModel;
using System.Windows;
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
    private MappingEngine _engine;
    private readonly PlcService _plcService = new();

    public ObservableCollection<PlcConnection> PlcConnections { get; set; }
    public ObservableCollection<MappingRowVM> Rows { get; set; } = new();

    public ObservableCollection<TagMapping> SavedMappings { get; set; } = new();

    public ICommand AddRowCommand => new RelayCommand(AddRow);
    
    public MappingVM()
    {
        using var db = new AppDbContext();
        PlcConnections = new ObservableCollection<PlcConnection>(db.PlcConnections.ToList());

        Rows.Add(new MappingRowVM());

        LoadMappings();
    }

    // ➕ Clone row
    private void AddRow(object parameter)
    {
        if (parameter is not MappingRowVM row)
            return;

        if (row.FromPlc == null || row.ToPlc == null ||
            row.FromTag == null || row.ToTag == null)
        {
            MessageBox.Show("Select all fields");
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

        // Refresh UI
        LoadMappings();
    }

    
    private void LoadData()
    {
        using var db = new AppDbContext();
        PlcConnections = new ObservableCollection<PlcConnection>(db.PlcConnections.ToList());
        OnPropertyChanged(nameof(PlcConnections));
    }

    private void Refresh()
    {
        LoadData();

        // 🔥 refresh each row
        foreach (var row in Rows)
        {
            row.FromPlc = null;
            row.ToPlc = null;

            row.FromTags.Clear();
            row.ToTags.Clear();
        }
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

    // 🚀 START ENGINE
    public ICommand StartMappingCommand => new RelayCommand(StartMapping);

    private void StartMapping(object obj)
    {
        using var db = new AppDbContext();

        var mappings = db.TagMappings
            .Include(x => x.FromPlc)
            .Include(x => x.ToPlc)
            .Include(x => x.FromTag)
            .Include(x => x.ToTag)
            .ToList();

        _engine = new MappingEngine(_plcService, mappings);
        _engine.Start();

        SavedMappings = new ObservableCollection<TagMapping>(mappings);
        OnPropertyChanged(nameof(SavedMappings));
    }

    public ICommand StopMappingCommand => new RelayCommand(_ => _engine?.Stop());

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
}