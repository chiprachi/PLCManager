using PlcManager.Models;
using PlcManager.Infrastructure;
using PlcManager.Commands;
using PlcManager.Data;
using System.Collections.ObjectModel;
using System.Linq;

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

    public string Value { get; set; }

    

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
}