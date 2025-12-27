using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DeviceTrackingManagementSystem.Models;


namespace DeviceTrackingManagementSystem.Data
{
    class DataStore
    {
        public static User[] Users = new User[50];
        public static Device[] Devices = new Device[100];
        public static Assignment[] Assignments = new Assignment[100];
        public static Maintenance[] Maintenances = new Maintenance[100];
        public static User CurrentUser;


        public static int UserCount = 0;
        public static int DeviceCount = 0;
        public static int AssignmentCount = 0;
        public static int MaintenanceCount = 0;
    }
}
