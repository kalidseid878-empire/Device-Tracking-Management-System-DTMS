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
    public partial class AssignDeviceForm : Form
    {
        public AssignDeviceForm()
        {
            InitializeComponent();
        }

        private void btnAssign_Click(object sender, EventArgs e)
        {
            if (cmbDevice.SelectedIndex == -1 || cmbUser.SelectedIndex == -1)
            {
                MessageBox.Show("Please select device and user");
                return;
            }

            // Extract IDs safely
            string deviceText = cmbDevice.SelectedItem.ToString();
            string userText = cmbUser.SelectedItem.ToString();

            int deviceID = int.Parse(deviceText.Split('-')[0].Trim());
            int userID = int.Parse(userText.Split('-')[0].Trim());

            Assignment assignment = new Assignment
            {
                AssignmentID = DataStore.AssignmentCount + 1,
                DeviceID = deviceID,
                UserID = userID,
                AssignedDate = DateTime.Now
            };

            DataStore.Assignments[DataStore.AssignmentCount] = assignment;
            DataStore.AssignmentCount++;

            // Update device status
            for (int i = 0; i < DataStore.DeviceCount; i++)
            {
                if (DataStore.Devices[i].DeviceID == deviceID)
                {
                    DataStore.Devices[i].Status = "Assigned";
                    break;
                }
            }

            MessageBox.Show(
                "Assigned DeviceID=" + deviceID + " to UserID=" + userID
            );

        }

        private void AssignDeviceForm_Load(object sender, EventArgs e)
        {
            cmbDevice.Items.Clear();
            cmbUser.Items.Clear();

            for (int i = 0; i < DataStore.DeviceCount; i++)
            {
                if (DataStore.Devices[i].Status == "Available")
                {
                    cmbDevice.Items.Add(
                        DataStore.Devices[i].DeviceID + " - " +
                        DataStore.Devices[i].DeviceName
                    );
                }
            }

            for (int i = 0; i < DataStore.UserCount; i++)
            {
                if (DataStore.Users[i].Role == "Staff")
                {
                    cmbUser.Items.Add(
                        DataStore.Users[i].UserID + " - " +
                        DataStore.Users[i].Username
                    );
                }
            }

            InitializeGrid();
        }
        private void InitializeGrid()
        {
            dgvAssignments.ColumnCount = 4;
            dgvAssignments.Columns[0].Name = "Assignment ID";
            dgvAssignments.Columns[1].Name = "Device ID";
            dgvAssignments.Columns[2].Name = "User ID";
            dgvAssignments.Columns[3].Name = "Assigned Date";

            LoadAssignments();
        }
        private void LoadAssignments()
        {
            dgvAssignments.Rows.Clear();

            for (int i = 0; i < DataStore.AssignmentCount; i++)
            {
                dgvAssignments.Rows.Add(
                    DataStore.Assignments[i].AssignmentID,
                    DataStore.Assignments[i].DeviceID,
                    DataStore.Assignments[i].UserID,
                    DataStore.Assignments[i].AssignedDate.ToShortDateString()
                );
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
