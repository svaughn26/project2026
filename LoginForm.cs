using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using MySql.Data.MySqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project2026
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            //hides the password characters with asterisks

            txtPassword.UseSystemPasswordChar = true;
        }
        //clear the user session when the form is closed
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            UserSession.LoginID = 0;
            UserSession.UserName = "";

            base.OnFormClosed(e);
        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblPassword_Click(object sender, EventArgs e)
        {

        }

        private void lblUsername_Click(object sender, EventArgs e)
        {

        }

        private void titlelbl_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter your username and password.");
                return;
            }

            string connectionString =
    System.Configuration.ConfigurationManager
        .ConnectionStrings["PatientMedicalRecords"]
        .ConnectionString;

            try
            {
                using (MySqlConnection connection =
                    new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query =
                        "SELECT LoginID FROM Login " +
                        "WHERE UserName = @username " +
                        "AND Password = @password " +
                        "AND Active = 1 AND deleted = 0 " +
                        "LIMIT 1";

                    using (MySqlCommand command =
                        new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@username", username);
                        command.Parameters.AddWithValue("@password", password);

                        object result = command.ExecuteScalar();

                        if (result != null)
                        {
                            UserSession.LoginID = Convert.ToInt32(result);
                            UserSession.UserName = username;

                            MessageBox.Show("Login Successful!");
                            this.Hide();


                            using (SelectPatientForm patientForm =
                                new SelectPatientForm())
                            {
                                patientForm.ShowDialog();
                            }

                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Invalid username or password.");
                        }
                    }
                }
            }
            catch (MySqlException)
            {
                MessageBox.Show(
                    "Could not connect to the database. Check your MySQL connection settings.");
            }
        }
    }
}
