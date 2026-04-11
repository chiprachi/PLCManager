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
    public class PlcConnectionsVM : BaseVM
    {
        private readonly AppDbContext _db = new();

        public ObservableCollection<PlcConnection> PlcConnections { get; set; }

        public string Name { get; set; }
        public string IpAddress { get; set; }

        public ICommand AddCommand => new RelayCommand(Add);

        public PlcConnectionsVM()
        {
            PlcConnections = new ObservableCollection<PlcConnection>(_db.PlcConnections.ToList());
        }

        private void Add(object obj)
        {
            var plc = new PlcConnection
            {
                Name = Name,
                IpAddress = IpAddress
            };

            _db.PlcConnections.Add(plc);
            _db.SaveChanges();

            PlcConnections.Add(plc);

            Name = "";
            IpAddress = "";
            OnPropertyChanged(nameof(Name));
            OnPropertyChanged(nameof(IpAddress));
            RefreshService.RaiseDataChanged();
        }
    }

}
