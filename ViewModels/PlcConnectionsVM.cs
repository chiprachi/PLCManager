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
using System.Windows;
using System.Windows.Input;

namespace PlcManager.ViewModels
{
    public class PlcConnectionsVM : BaseVM
    {
        private readonly AppDbContext _db = new();

        public ObservableCollection<PlcConnection> PlcConnections { get; set; }

        public string Name { get; set; }
        public string IpAddress { get; set; }
        public short Rack { get; set; }
        public short Slot { get; set; }

        public ICommand AddCommand => new RelayCommand(Add, CanAdd);

        private bool CanAdd(object obj)
        {
            return !string.IsNullOrWhiteSpace(Name)
                && !string.IsNullOrWhiteSpace(IpAddress)
                && System.Net.IPAddress.TryParse(IpAddress, out _);
        }

        public PlcConnectionsVM()
        {
            PlcConnections = new ObservableCollection<PlcConnection>(_db.PlcConnections.ToList());
        }

        private void Add(object obj)
        {
            // 🔥 VALIDATION FIRST
            if (!Validate())
                return;

            var plc = new PlcConnection
            {
                Name = Name,
                IpAddress = IpAddress,
                Rack = Rack,
                Slot = Slot
            };

            _db.PlcConnections.Add(plc);
            _db.SaveChanges();

            PlcConnections.Add(plc);

            // Clear fields
            Name = "";
            IpAddress = "";
            Rack = 0;
            Slot = 0;

            OnPropertyChanged(nameof(Name));
            OnPropertyChanged(nameof(IpAddress));
            OnPropertyChanged(nameof(Rack));
            OnPropertyChanged(nameof(Slot));

            RefreshService.RaiseDataChanged();
        }

        public ICommand DeleteCommand => new RelayCommand(Delete);

        private void Delete(object obj)
        {
            if (obj is not PlcConnection plc) return;

            using var db = new AppDbContext();

            db.PlcConnections.Remove(plc);
            db.SaveChanges();

            PlcConnections.Remove(plc);
        }

        private bool Validate()
        {
            if (string.IsNullOrWhiteSpace(Name) ||
                string.IsNullOrWhiteSpace(IpAddress))
            {
                MessageBox.Show("All fields required");
                return false;
            }

            if (!System.Net.IPAddress.TryParse(IpAddress, out _))
            {
                MessageBox.Show("Invalid IP Address");
                return false;
            }

            if (Rack < 0 || Slot < 0)
            {
                MessageBox.Show("Invalid Rack/Slot");
                return false;
            }

            return true;
        }
    }

}
