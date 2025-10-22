using System.Data.SqlClient;
using System;
using System.Windows.Forms;
using HotelTransylvania.Admin_Interface;

namespace HotelTransylvania
{
    public partial class LogInPage : Form
    {
        // Call database
        static CallDatabase callDatabase = new CallDatabase();
        SqlConnection con = new SqlConnection(callDatabase.GetDatabasePath());
        SqlCommand cmd;


        public LogInPage()
        {
            InitializeComponent();
        }

        private void LogInPage_Load(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = true;
        }

        private void chckBackShowPass_CheckedChanged(object sender, EventArgs e)
        {
            if (chckBackShowPass.Checked)
            {
                txtPassword.UseSystemPasswordChar = false;
            }
            else
            {
                txtPassword.UseSystemPasswordChar = true;
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            SignUpPage signUpPage = new SignUpPage();
            signUpPage.Show();
            this.Hide();
        }


        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                string username = txtUsername.Text.Trim();
                string password = txtPassword.Text.Trim();

                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("Please enter both Username and Password.");
                    return;
                }

                // Query the temporary_table_userlogin table for authentication
                using (var cmd = new SqlCommand("SELECT [user_id], [role] FROM [dbo].[Users] WHERE [email] = @Email AND [password] = @Password", con))
                {
                    cmd.Parameters.AddWithValue("@Email", username);
                    cmd.Parameters.AddWithValue("@Password", password);

                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string role = (reader["role"] ?? string.Empty).ToString();

                            // Distinct role checks (case-insensitive)
                            if (string.Equals(role, "customer", StringComparison.OrdinalIgnoreCase))
                            {
                                MainMenuForm adminPage = new MainMenuForm();
                                adminPage.Show();
                                this.Hide();
                            }
                            else if (string.Equals(role, "customer", StringComparison.OrdinalIgnoreCase))
                            {
                                MainMenuForm customerPage = new MainMenuForm();
                                customerPage.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Unrecognized role: " + role);
                            }
                        }
                        else
                        {
                            MessageBox.Show("Invalid Username or Password.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
