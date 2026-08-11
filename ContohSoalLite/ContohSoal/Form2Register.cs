using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ContohSoal
{
    public partial class Form2Register : Form
    {
        public Form2Register()
        {
            InitializeComponent();
        }

        private void tombolDaftar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Berhasil Daftar, Silakan Login!");
        }

        private void teksLogin_Click(object sender, EventArgs e)
{
    Form1Login login = new Form1Login();
    this.Close();
    login.Show();
}
    }
}
