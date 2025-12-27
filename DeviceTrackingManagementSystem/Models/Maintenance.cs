using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeviceTrackingManagementSystem.Models
{
    class Maintenance
    {
        public int MaintenanceID;
        public int DeviceID;
        public string Description;
        public string Status; // Ongoing, Completed
    }
}
