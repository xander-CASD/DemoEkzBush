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

namespace DemoEkzBush
{
    public partial class FormAuth : Form
    {
        public FormAuth()
        {
            InitializeComponent();
        }

        static string myConnection = "Data Source=172.19.235.170;Initial Catalog=DemoEkzBush;User ID=stud;Password=1234";
        SqlConnection connection = new SqlConnection(myConnection);

        private void buttonGuest_Click(object sender, EventArgs e)
        {
            FormCatalog newform = new FormCatalog();
            newform.Show();
            this.Hide();
        }
    }
}
