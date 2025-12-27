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
    public partial class ReportsForm : Form
    {
        public ReportsForm()
        {
            InitializeComponent();
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            dgvReports.ColumnCount = 4;
            dgvReports.Columns[0].Name = "Device ID";
            dgvReports.Columns[1].Name = "Device Name";
            dgvReports.Columns[2].Name = "Device Type";
            dgvReports.Columns[3].Name = "Status";
        }

        private void btnAvailable_Click(object sender, EventArgs e)
        {
            dgvReports.Rows.Clear();

            for (int i = 0; i < DataStore.DeviceCount; i++)
            {
                if (DataStore.Devices[i].Status == "Available")
                {
                    dgvReports.Rows.Add(
                        DataStore.Devices[i].DeviceID,
                        DataStore.Devices[i].DeviceName,
                        DataStore.Devices[i].DeviceType,
                        DataStore.Devices[i].Status
                    );
                }
            }
        }

        private void btnAssigned_Click(object sender, EventArgs e)
        {
            dgvReports.Rows.Clear();

            for (int i = 0; i < DataStore.DeviceCount; i++)
            {
                if (DataStore.Devices[i].Status == "Assigned")
                {
                    dgvReports.Rows.Add(
                        DataStore.Devices[i].DeviceID,
                        DataStore.Devices[i].DeviceName,
                        DataStore.Devices[i].DeviceType,
                        DataStore.Devices[i].Status
                    );
                }
            }
        }

        private void btnMaintenance_Click(object sender, EventArgs e)
        {
            dgvReports.Rows.Clear();

            for (int i = 0; i < DataStore.DeviceCount; i++)
            {
                if (DataStore.Devices[i].Status == "Maintenance")
                {
                    dgvReports.Rows.Add(
                        DataStore.Devices[i].DeviceID,
                        DataStore.Devices[i].DeviceName,
                        DataStore.Devices[i].DeviceType,
                        DataStore.Devices[i].Status
                    );
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
