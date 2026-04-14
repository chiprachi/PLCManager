using PlcManager.Commands;
using PlcManager.Data;
using PlcManager.Infrastructure;
using PlcManager.Models;
using PlcManager.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;

namespace PlcManager.ViewModels
{
    public class TagsVM : BaseVM, IDataErrorInfo
    {
        private readonly AppDbContext _db = new();

        // ===================== COLLECTIONS =====================
        public ObservableCollection<PlcConnection> PlcConnections { get; set; }
        public ObservableCollection<PlcTag> Tags { get; set; } = new();

        // ===================== SELECTED PLC =====================
        private PlcConnection _selectedPlc;
        public PlcConnection SelectedPlc
        {
            get => _selectedPlc;
            set
            {
                _selectedPlc = value;
                OnPropertyChanged();
                LoadTags();
                ValidateField(nameof(SelectedPlc));
                RaiseCanExecute();
            }
        }

        // ===================== TAG NAME =====================
        private string _tagName;
        public string TagName
        {
            get => _tagName;
            set
            {
                _tagName = value;
                OnPropertyChanged();
                ValidateField(nameof(TagName));
                RaiseCanExecute();
            }
        }

        // ===================== ADDRESS =====================
        private string _address;
        public string Address
        {
            get => _address;
            set
            {
                _address = value;
                OnPropertyChanged();
                ValidateField(nameof(Address));
                RaiseCanExecute();
            }
        }

        // ===================== DATA TYPE =====================
        private string _dataType;
        public string DataType
        {
            get => _dataType;
            set
            {
                _dataType = value;
                OnPropertyChanged();
                ValidateField(nameof(DataType));
                RaiseCanExecute();
            }
        }

        // ===================== CONSTRUCTOR =====================
        public TagsVM()
        {
            PlcConnections = new ObservableCollection<PlcConnection>(
                _db.PlcConnections.ToList());

            LoadTags(); // 🔥 ADD THIS
        }

        // ===================== LOAD TAGS =====================
        private void LoadTags()
        {
            Tags.Clear();

            var tags = _db.PlcTags
                          .Include(x => x.Plc) // 🔥 needed for Plc.Name
                          .ToList();

            foreach (var t in tags)
                Tags.Add(t);
        }

        // ===================== ADD COMMAND =====================
        public ICommand AddCommand => new RelayCommand(Add, CanAdd);

        private bool CanAdd(object obj)
        {
            return SelectedPlc != null
                && !string.IsNullOrWhiteSpace(TagName)
                && !string.IsNullOrWhiteSpace(Address)
                && !string.IsNullOrWhiteSpace(DataType)
                && !_db.PlcTags.Any(x =>
                    x.PlcId == SelectedPlc.Id &&
                    x.TagName == TagName);
        }

        private void Add(object obj)
        {
            var tag = new PlcTag
            {
                PlcId = SelectedPlc.Id,
                TagName = TagName,
                Address = Address,
                DataType = DataType
            };

            _db.PlcTags.Add(tag);
            _db.SaveChanges();

            LoadTags();

            // 🔥 CLEAR INPUTS
            TagName = "";
            Address = "";
            DataType = "";

            // 🔥 SET FIRST PLC IN DROPDOWN
            SelectedPlc = PlcConnections.FirstOrDefault();

            OnPropertyChanged(nameof(TagName));
            OnPropertyChanged(nameof(Address));
            OnPropertyChanged(nameof(DataType));
            OnPropertyChanged(nameof(SelectedPlc));

            RefreshService.RaiseDataChanged();
        }

        // ===================== DELETE =====================
        public ICommand DeleteCommand => new RelayCommand(Delete);

        private void Delete(object obj)
        {
            if (obj is not PlcTag tag) return;

            using var db = new AppDbContext();

            var entity = db.PlcTags.FirstOrDefault(x => x.Id == tag.Id);
            if (entity == null) return;

            db.PlcTags.Remove(entity);
            db.SaveChanges();

            Tags.Remove(tag);
        }

        // ===================== VALIDATION =====================
        public string this[string columnName]
        {
            get
            {
                switch (columnName)
                {
                    case nameof(SelectedPlc):
                        return SelectedPlc == null ? "Select PLC" : null;

                    case nameof(TagName):
                        if (string.IsNullOrWhiteSpace(TagName))
                            return "Tag Name required";

                        if (SelectedPlc != null &&
                            _db.PlcTags.Any(x =>
                                x.PlcId == SelectedPlc.Id &&
                                x.TagName == TagName))
                            return "Tag already exists";

                        break;

                    case nameof(Address):
                        if (string.IsNullOrWhiteSpace(Address))
                            return "Address required";
                        break;

                    case nameof(DataType):
                        if (string.IsNullOrWhiteSpace(DataType))
                            return "Select Data Type";
                        break;
                }

                return null;
            }
        }

        public string Error => null;

        private void ValidateField(string propertyName)
        {
            OnPropertyChanged("Item[]");
        }

        // ===================== COMMAND REFRESH =====================
        private void RaiseCanExecute()
        {
            CommandManager.InvalidateRequerySuggested();
        }
    }
}