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
    public partial class UrunEkle : Form
    {
        public UrunEkle()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=localhost;Initial Catalog=kafe;Integrated Security=True;");
        SqlCommand komut = new SqlCommand();
        SqlDataAdapter adtr = new SqlDataAdapter();
        DataSet ds = new DataSet();

        private void btnUrunGozat_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            pictureBox1.ImageLocation = openFileDialog1.FileName;
            lblGozat.Text = openFileDialog1.FileName;
        }

        private void btnUrunEkle_Click(object sender, EventArgs e)
        {
            if (txtUrunAdi.Text != "" && txtUrunFiyati.Text != "" && comboGrup.Text != "")
            {

                baglanti.Open();
                SqlCommand komut = new SqlCommand("select * from Urun where Adi,Fiyati,Grup,ResimYolu='" + txtUrunAdi.Text + "'" + txtUrunFiyati.Text + "'" + comboGrup.Text + "'" + lblGozat.Text+ "'", baglanti);
                komut.CommandText = " INSERT INTO Urun ( Adi,Fiyati,Grup,ResimYolu) VALUES ('" + txtUrunAdi.Text + "','" + txtUrunFiyati.Text + "','" + comboGrup.Text + "','" + lblGozat.Text + "')";
                komut.ExecuteNonQuery();
                komut.Dispose();
                baglanti.Close();
                MessageBox.Show("Kayıt Tamamlandı.");
                txtUrunAdi.Text = "";
                txtUrunFiyati.Text = "";
                comboGrup.Text = "";
                lblGozat.Text = "";
                pictureBox1.ImageLocation = "";
                ds.Clear();
               


            }
            else
            {
                MessageBox.Show("Baş Alan Geçmeyiniz.");
            }
        }

        private void UrunEkle_Load(object sender, EventArgs e)
        {

        }

        private void btnUrunGoster_Click(object sender, EventArgs e)
        {
            Urunler Urn = new Urunler();
            Urn.Show();
        }
    }
}
