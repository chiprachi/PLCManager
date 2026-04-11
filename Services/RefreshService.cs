using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlcManager.Services
{
    public static class RefreshService
    {
        public static event Action OnDataChanged;

        public static void RaiseDataChanged()
        {
            OnDataChanged?.Invoke();
        }
    }
}
