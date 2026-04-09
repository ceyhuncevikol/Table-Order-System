using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Sql;
using System.Data.SqlClient;


namespace OtomasyonRestoran
{
    public partial class Giriş : Form
    {
        public Giriş()
        {
            InitializeComponent();
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            SqlConnection baglanti = new SqlConnection();
            baglanti.ConnectionString = "Data Source=localhost;Initial Catalog=kafe;Integrated Security=True;";
            baglanti.Open();
            SqlParameter prm1 = new SqlParameter("@kadi", txtKullaniciAdi.Text);
            SqlParameter prm2 = new SqlParameter("@sifres", txtSifre.Text);
            string sql = "";
            sql = "select * from Kullanici where KullaniciAdi = @kadi and sifre = @sifres";
            SqlCommand cmd = new SqlCommand(sql, baglanti);
            cmd.Parameters.Add(prm1);
            cmd.Parameters.Add(prm2);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                baglanti.Close();
                Ana ana = new Ana();
                ana.Show();
                this.Hide();

            }
            else
            {
                MessageBox.Show("Kullanıcı Adı veya Şifreniz Yanlış!");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
