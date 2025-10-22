using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelTransylvania.Admin_Interface
{
    public partial class MainMenuForm : Form
    {
        static CallDatabase callDatabase = new CallDatabase();
        SqlConnection con = new SqlConnection(callDatabase.GetDatabasePath());
        SqlCommand cmd;

        public MainMenuForm()
        {
            InitializeComponent();
        }

        private void MainMenuForm_Load(object sender, EventArgs e)
        {

        }

        private void btnSearchRooms_Click(object sender, EventArgs e)
        {
            SearchForm searchRoomsForm = new SearchForm();
            searchRoomsForm.Show();
            this.Hide();
        }
        private void btnViewReservations_Click(object sender, EventArgs e)
        {
            ReservationForm viewReservationsForm = new ReservationForm();
            viewReservationsForm.Show();
            this.Hide();
        }
        private void btnLogout_Click(object sender, EventArgs e)
        {
            LogInPage logInPage = new LogInPage();
            logInPage.Show();
            this.Hide();

        }

    }
}
