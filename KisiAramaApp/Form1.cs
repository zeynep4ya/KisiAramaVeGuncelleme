
using MySql.Data.MySqlClient;
using System.Data;

namespace KisiAramaApp
{
    public partial class Form1 : Form
    {
        DB db = new DB();

        private void AramaYap()
        {
            string ad = txtAd.Text.Trim();
            string soyad = txtSoyad.Text.Trim();
            string tc = txtTC.Text.Trim();

            string query = "SELECT * FROM kisiler WHERE 1=1";

            if (!string.IsNullOrEmpty(ad)) query += " AND ad LIKE @ad";
            if (!string.IsNullOrEmpty(soyad)) query += " AND soyad LIKE @soyad";
            if (!string.IsNullOrEmpty(tc)) query += " AND tc LIKE @tc";

            using (MySqlCommand cmd = new MySqlCommand(query, db.Connect()))
            {
                if (!string.IsNullOrEmpty(ad)) cmd.Parameters.AddWithValue("@ad", "%" + ad + "%");
                if (!string.IsNullOrEmpty(soyad)) cmd.Parameters.AddWithValue("@soyad", "%" + soyad + "%");
                if (!string.IsNullOrEmpty(tc)) cmd.Parameters.AddWithValue("@tc", "%" + tc + "%");

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }

            db.Disconnect();
        }




        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            AramaYap();

        }





        private void btnEkle_Click(object sender, EventArgs e)
        {
            string ad = txtAd.Text;
            string soyad = txtSoyad.Text;
            string tc = txtTC.Text;

            string query = "INSERT INTO kisiler (ad, soyad, tc) VALUES (@ad, @soyad, @tc)";

            using (MySqlCommand cmd = new MySqlCommand(query, db.Connect()))
            {
                cmd.Parameters.AddWithValue("@ad", ad);
                cmd.Parameters.AddWithValue("@soyad", soyad);
                cmd.Parameters.AddWithValue("@tc", tc);
                cmd.ExecuteNonQuery();
            }

            db.Disconnect();
            MessageBox.Show("Kayýt eklendi!");
            AramaYap();
        }

        private void dataGridView1_CellDoubleClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int id = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["id"].Value);
                string ad = dataGridView1.Rows[e.RowIndex].Cells["ad"].Value.ToString();
                string soyad = dataGridView1.Rows[e.RowIndex].Cells["soyad"].Value.ToString();
                string tc = dataGridView1.Rows[e.RowIndex].Cells["tc"].Value.ToString();

                Form2 frm = new Form2(id, ad, soyad, tc);
                frm.ShowDialog();
                AramaYap();
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtAd.Text = dataGridView1.Rows[e.RowIndex].Cells["ad"].Value.ToString();
                txtSoyad.Text = dataGridView1.Rows[e.RowIndex].Cells["soyad"].Value.ToString();
                txtTC.Text = dataGridView1.Rows[e.RowIndex].Cells["tc"].Value.ToString();
            }
        }

        private void txtSoyad_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
