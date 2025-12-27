using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeviceTrackingManagementSystem.Models
{
    class Device
    {
        public int DeviceID;
        public string DeviceName;
        public string DeviceType;
        public string Status; // Available, Assigned, Maintenance
    }
}
