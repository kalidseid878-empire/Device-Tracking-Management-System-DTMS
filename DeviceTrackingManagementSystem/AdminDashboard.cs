using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DeviceTrackingManagementSystem;


namespace DeviceTrackingManagementSystem
{
    public partial class AdminDashboard : Form
    {
        public AdminDashboard()
        {
            InitializeComponent();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Close();
        }

        private void btnManageDevices_Click(object sender, EventArgs e)
        {
            DeviceForm deviceForm = new DeviceForm();
            deviceForm.Show();
        }

        private void btnAssignDevice_Click(object sender, EventArgs e)
        {
            AssignDeviceForm assignForm = new AssignDeviceForm();
            assignForm.Show();
        }
        private void btnMaintenance_Click(object sender, EventArgs e)
        {
            MaintenanceForm mForm = new MaintenanceForm();
            mForm.Show();
        }

        private void btnMaintenance_Click_1(object sender, EventArgs e)
        {
            MaintenanceForm maintenanceForm = new MaintenanceForm();
            maintenanceForm.Show();
        }

        private void btnViewReports_Click(object sender, EventArgs e)
        {
            ReportsForm reports = new ReportsForm();
            reports.Show();
        }
    }
}
