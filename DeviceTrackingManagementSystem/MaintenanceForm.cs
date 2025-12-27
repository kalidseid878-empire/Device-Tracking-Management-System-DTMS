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
    public partial class MaintenanceForm : Form
    {
        public MaintenanceForm()
        {
            InitializeComponent();
        }

        private void MaintenanceForm_Load(object sender, EventArgs e)
        {
            cmbDevices.Items.Clear();

            dgvMaintenance.ColumnCount = 4;
            dgvMaintenance.Columns[0].Name = "Maintenance ID";
            dgvMaintenance.Columns[1].Name = "Device ID";
            dgvMaintenance.Columns[2].Name = "Description";
            dgvMaintenance.Columns[3].Name = "Status";

            dgvMaintenance.Rows.Clear();

            // Load devices that are Assigned or Under Maintenance
            for (int i = 0; i < DataStore.DeviceCount; i++)
            {
                if (DataStore.Devices[i].Status == "Assigned" ||
                    DataStore.Devices[i].Status == "Maintenance")
                {
                    cmbDevices.Items.Add(
                        DataStore.Devices[i].DeviceID + " - " +
                        DataStore.Devices[i].DeviceName
                    );
                }
            }

            LoadMaintenance();
        }
        private void LoadMaintenance()
        {
            dgvMaintenance.Rows.Clear();

            for (int i = 0; i < DataStore.MaintenanceCount; i++)
            {
                Maintenance m = DataStore.Maintenances[i];

                if (m != null)
                {
                    dgvMaintenance.Rows.Add(
                        m.MaintenanceID,
                        m.DeviceID,
                        m.Description,
                        m.Status
                    );
                }
            }
        }

        private void btnStartMaintenance_Click(object sender, EventArgs e)
        {
            if (cmbDevices.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a device");
                return;
            }

            if (txtDescription.Text.Trim() == "")
            {
                MessageBox.Show("Please enter maintenance description");
                return;
            }

            int deviceID = int.Parse(
                cmbDevices.SelectedItem.ToString().Split('-')[0].Trim()
            );

            Maintenance maintenance = new Maintenance
            {
                MaintenanceID = DataStore.MaintenanceCount + 1,
                DeviceID = deviceID,
                Description = txtDescription.Text,
                Status = "Ongoing"
            };

            DataStore.Maintenances[DataStore.MaintenanceCount] = maintenance;
            DataStore.MaintenanceCount++;

            // Update device status
            for (int i = 0; i < DataStore.DeviceCount; i++)
            {
                if (DataStore.Devices[i].DeviceID == deviceID)
                {
                    DataStore.Devices[i].Status = "Maintenance";
                    break;
                }
            }

            MessageBox.Show("Maintenance started");

            txtDescription.Clear();
            LoadMaintenance();
        }

        private void btnCompleteMaintenance_Click(object sender, EventArgs e)
        {
            if (dgvMaintenance.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a maintenance record");
                return;
            }

            int maintenanceID = int.Parse(
                dgvMaintenance.SelectedRows[0].Cells[0].Value.ToString()
            );

            int deviceID = 0;

            for (int i = 0; i < DataStore.MaintenanceCount; i++)
            {
                if (DataStore.Maintenances[i].MaintenanceID == maintenanceID)
                {
                    DataStore.Maintenances[i].Status = "Completed";
                    deviceID = DataStore.Maintenances[i].DeviceID;
                    break;
                }
            }

            // Set device back to Available
            for (int i = 0; i < DataStore.DeviceCount; i++)
            {
                if (DataStore.Devices[i].DeviceID == deviceID)
                {
                    DataStore.Devices[i].Status = "Available";
                    break;
                }
            }

            MessageBox.Show("Maintenance completed");
            LoadMaintenance();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}


