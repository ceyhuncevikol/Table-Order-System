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
    public partial class Urunler : Form
    {
        public Urunler()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=localhost;Initial Catalog=kafe;Integrated Security=True;");
        SqlCommand komut = new SqlCommand();
        SqlDataAdapter adtr = new SqlDataAdapter();
        DataSet ds = new DataSet();

        private void goster()
        {
            listView1.Items.Clear();
            baglanti.Open();
            SqlCommand komut = new SqlCommand(" SELECT * FROM Urun ", baglanti);
            SqlDataReader oku = komut.ExecuteReader();

            while (oku.Read())
            {
                ListViewItem ekle = new ListViewItem();
                ekle.Text = oku["UrunNo"].ToString();
                ekle.SubItems.Add(oku["Adi"].ToString());
                ekle.SubItems.Add(oku["Fiyati"].ToString());
                ekle.SubItems.Add(oku["Grup"].ToString());
                listView1.Items.Add(ekle);
            }

            baglanti.Close();
        }
        private void Urunler_Load(object sender, EventArgs e)
        {
            goster();
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
