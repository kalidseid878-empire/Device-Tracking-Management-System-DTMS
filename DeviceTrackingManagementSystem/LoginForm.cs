using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DeviceTrackingManagementSystem.Models;
using DeviceTrackingManagementSystem.Data;


namespace DeviceTrackingManagementSystem
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Admin user
            DataStore.Users[0] = new User
            {
                UserID = 1,
                Username = "admin",
                Password = "admin",
                Role = "Admin"
            };

            // Staff user
            DataStore.Users[1] = new User
            {
                UserID = 2,
                Username = "staff1",
                Password = "123",
                Role = "Staff"
            };
            DataStore.Users[2] = new User
            {
                UserID = 3,
                Username = "tech1",
                Password = "123",
                Role = "Technician"
            };

            DataStore.UserCount = 3;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            for (int i = 0; i < DataStore.UserCount; i++)
            {
                if (DataStore.Users[i] != null &&
                    DataStore.Users[i].Username == username &&
                    DataStore.Users[i].Password == password)
                {
                    DataStore.CurrentUser = DataStore.Users[i];
                    string role = DataStore.Users[i].Role;

                    if (role == "Admin")
                    {
                        new AdminDashboard().Show();
                    }
                    else if (role == "Staff")
                    {
                        StaffDashboard staff = new StaffDashboard();
                        staff.Show();
                        this.Hide();
                    }
                    else if (role == "Technician")
                    {
                        new TechnicianDashboard().Show();
                    }

                    this.Hide();
                    return;   // 🔴 STOP EVERYTHING HERE
                }
            }

            MessageBox.Show("Incorrect username or password");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}


           
        

    


