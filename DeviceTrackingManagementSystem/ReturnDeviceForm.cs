using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DeviceTrackingManagementSystem.Data;
using DeviceTrackingManagementSystem.Models;


namespace DeviceTrackingManagementSystem
{
    public partial class ReturnDeviceForm : Form
    {
        public ReturnDeviceForm()
        {
            InitializeComponent();
        }

        private void ReturnDeviceForm_Load(object sender, EventArgs e)
        {
            cmbAssignedDevices.Items.Clear();

            int currentUserId = DataStore.CurrentUser.UserID;


            dgvMyDevices.ColumnCount = 4;
            dgvMyDevices.Columns[0].Name = "Assignment ID";
            dgvMyDevices.Columns[1].Name = "Device ID";
            dgvMyDevices.Columns[2].Name = "User ID";
            dgvMyDevices.Columns[3].Name = "Assigned Date";

            dgvMyDevices.Rows.Clear();

            for (int i = 0; i < DataStore.AssignmentCount; i++)
            {
                Assignment a = DataStore.Assignments[i];

                if (a != null && a.UserID == currentUserId)
                {
                    string deviceName = GetDeviceName(a.DeviceID);

                    cmbAssignedDevices.Items.Add(
                        a.AssignmentID + " - " + deviceName
                    );

                    dgvMyDevices.Rows.Add(
                        a.AssignmentID,
                        a.DeviceID,
                        a.UserID,
                        a.AssignedDate.ToShortDateString()
                    );
                }
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (cmbAssignedDevices.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a device to return");
                return;
            }

            int assignmentID = int.Parse(
                cmbAssignedDevices.SelectedItem.ToString().Split('-')[0].Trim()
            );

            int deviceID = 0;

            for (int i = 0; i < DataStore.AssignmentCount; i++)
            {
                if (DataStore.Assignments[i].AssignmentID == assignmentID)
                {
                    deviceID = DataStore.Assignments[i].DeviceID;

                    // Remove assignment
                    for (int j = i; j < DataStore.AssignmentCount - 1; j++)
                    {
                        DataStore.Assignments[j] = DataStore.Assignments[j + 1];
                    }

                    DataStore.AssignmentCount--;
                    break;
                }
            }

            // Update device status to Available
            for (int i = 0; i < DataStore.DeviceCount; i++)
            {
                if (DataStore.Devices[i].DeviceID == deviceID)
                {
                    DataStore.Devices[i].Status = "Available";
                    break;
                }
            }

            MessageBox.Show("Device returned successfully");

            ReturnDeviceForm_Load(null, null); // Refresh form
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            StaffDashboard staff = new StaffDashboard();
            staff.Show();
            this.Close();
        }
        private string GetDeviceName(int deviceId)
        {
            for (int i = 0; i < DataStore.DeviceCount; i++)
            {
                if (DataStore.Devices[i].DeviceID == deviceId)
                {
                    return DataStore.Devices[i].DeviceName;
                }
            }
            return "Unknown Device";
        }

    }
}
