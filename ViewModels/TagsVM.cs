using PlcManager.Commands;
using PlcManager.Data;
using PlcManager.Infrastructure;
using PlcManager.Models;
using PlcManager.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace PlcManager.ViewModels
{
    public class TagsVM : BaseVM
    {
        private readonly AppDbContext _db = new();

        public ObservableCollection<PlcConnection> PlcConnections { get; set; }
        public ObservableCollection<PlcTag> Tags { get; set; } = new();

        public PlcConnection SelectedPlc
        {
            get => _selectedPlc;
            set
            {
                _selectedPlc = value;
                OnPropertyChanged();
                LoadTags();
            }
        }
        private PlcConnection _selectedPlc;

        public string TagName { get; set; }
        public string Address { get; set; }
        public string DataType { get; set; }

        public ICommand AddCommand => new RelayCommand(Add);

        public TagsVM()
        {
            PlcConnections = new ObservableCollection<PlcConnection>(_db.PlcConnections.ToList());
        }

        private void LoadTags()
        {
            Tags.Clear();

            if (SelectedPlc == null) return;

            var tags = _db.PlcTags.Where(x => x.PlcId == SelectedPlc.Id).ToList();

            foreach (var t in tags)
                Tags.Add(t);
        }

        private void Add(object obj)
        {
            if (SelectedPlc == null) return;

            var tag = new PlcTag
            {
                PlcId = SelectedPlc.Id,
                TagName = TagName,
                Address = Address,
                DataType = DataType
            };

            _db.PlcTags.Add(tag);
            _db.SaveChanges();

            Tags.Add(tag);

            RefreshService.RaiseDataChanged();
        }
    }

}
