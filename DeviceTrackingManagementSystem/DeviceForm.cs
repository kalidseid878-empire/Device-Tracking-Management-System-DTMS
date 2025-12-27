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
    public partial class DeviceForm : Form
    {
        public DeviceForm()
        {
            InitializeComponent();
        }

        private void DeviceForm_Load(object sender, EventArgs e)
        {
            dgvDevices.ColumnCount = 4;
            dgvDevices.Columns[0].Name = "ID";
            dgvDevices.Columns[1].Name = "Device Name";
            dgvDevices.Columns[2].Name = "Device Type";
            dgvDevices.Columns[3].Name = "Status";

            LoadDevices();
        }
        private void LoadDevices()
        {
            dgvDevices.Rows.Clear();

            for (int i = 0; i < DataStore.DeviceCount; i++)
            {
                dgvDevices.Rows.Add(
                    DataStore.Devices[i].DeviceID,
                    DataStore.Devices[i].DeviceName,
                    DataStore.Devices[i].DeviceType,
                    DataStore.Devices[i].Status
                );
            }
        }

        private void btnAddDevice_Click(object sender, EventArgs e)
        {
            Device device = new Device();
            device.DeviceID = DataStore.DeviceCount + 1;
            device.DeviceName = txtDeviceName.Text;
            device.DeviceType = cmbDeviceType.Text;
            device.Status = cmbStatus.Text;

            DataStore.Devices[DataStore.DeviceCount] = device;
            DataStore.DeviceCount++;

            LoadDevices();
            ClearFields();

            MessageBox.Show("Device added successfully");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
        private void ClearFields()
        {
            txtDeviceName.Clear();
            cmbDeviceType.SelectedIndex = -1;
            cmbStatus.SelectedIndex = -1;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
