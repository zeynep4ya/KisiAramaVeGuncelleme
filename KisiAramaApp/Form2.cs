using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace KisiAramaApp
{
    public partial class Form2 : Form
    {
        int kisiID;
        DB db = new DB();

        public Form2(int id, string ad, string soyad, string tc)
        {
            InitializeComponent();

            kisiID = id;
            txtAd.Text = ad;
            txtSoyad.Text = soyad;
            txtTC.Text = tc;
        }

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            string query = "UPDATE kisiler SET ad=@ad, soyad=@soyad, tc=@tc WHERE id=@id";

            using (MySqlCommand cmd = new MySqlCommand(query, db.Connect()))
            {
                cmd.Parameters.AddWithValue("@ad", txtAd.Text);
                cmd.Parameters.AddWithValue("@soyad", txtSoyad.Text);
                cmd.Parameters.AddWithValue("@tc", txtTC.Text);
                cmd.Parameters.AddWithValue("@id", kisiID);
                cmd.ExecuteNonQuery();
            }

            db.Disconnect();
            MessageBox.Show("Kayıt güncellendi.");
            this.Close();
        }
    }
}
