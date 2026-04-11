using PlcManager.Commands;
using PlcManager.Data;
using PlcManager.Infrastructure;
using PlcManager.Models;
using PlcManager.Services;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace PlcManager.ViewModels;

public class PlcConfigVM : BaseVM
{
    private readonly AppDbContext _db = new();

    public ObservableCollection<PlcConnection> PlcConnections { get; set; } = new();
    public ObservableCollection<PlcTag> Tags { get; set; } = new();

    private PlcConnection _selectedPlc;
    public PlcConnection SelectedPlc
    {
        get => _selectedPlc;
        set
        {
            _selectedPlc = value;

            OnPropertyChanged(); // notify UI

            // STEP 5: Clear previous tag selection
            SelectedTag = null;
            OnPropertyChanged(nameof(SelectedTag));

            // STEP 4: Reload tags based on PLC
            LoadTags();

            RefreshService.OnDataChanged += Refresh;
        }
    }

    private PlcTag _selectedTag;
    public PlcTag SelectedTag
    {
        get => _selectedTag;
        set
        {
            _selectedTag = value;
            OnPropertyChanged();
        }
    }
    
    private string _value;
    public string Value
    {
        get => _value;
        set
        {
            _value = value;
            OnPropertyChanged();
        }
    }

    public bool IsTrueSelected { get; set; }


    public PlcConfigVM()
    {
        var data = _db.PlcConnections.ToList();

        PlcConnections = new ObservableCollection<PlcConnection>(data);
    }

    private void LoadTags()
    {
        if (SelectedPlc == null)
            return;

        Tags.Clear();

        var tags = _db.PlcTags
                      .Where(x => x.PlcId == SelectedPlc.Id)
                      .ToList();

        foreach (var tag in tags)
            Tags.Add(tag);
    }

    private void LoadPlcs()
    {
        using var db = new AppDbContext();
        PlcConnections = new ObservableCollection<PlcConnection>(db.PlcConnections.ToList());
        OnPropertyChanged(nameof(PlcConnections));
    }

    private void Refresh()
    {
        LoadPlcs();
        Tags.Clear();
    }

    private readonly PlcService _plcService = new();

    public ICommand ReadValueCommand => new RelayCommand(ReadValue);

    private void ReadValue(object obj)
    {
        if (SelectedPlc == null || SelectedTag == null)
        {
            Value = "Select PLC & Tag";
            return;
        }

        try
        {
            _plcService.Start(SelectedPlc);

            var val = _plcService.Read(
                SelectedPlc.Id,
                SelectedTag.Address
            );

            Value = val?.ToString();
        }
        catch (Exception ex)
        {
            Value = "Error";
        }
    }
}