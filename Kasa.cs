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
    public partial class Kasa : Form
    {
        public Kasa()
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
            SqlCommand komut = new SqlCommand("SELECT * FROM Hesap where tarih between  '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' and (OdemeTuru like '%" + comboBox1.Text + "%')", baglanti);
            SqlDataReader oku = komut.ExecuteReader();

            while (oku.Read())
            {
                ListViewItem ekle = new ListViewItem();
                ekle.Text = oku["HesapNo"].ToString();
                ekle.SubItems.Add(oku["MasaNo"].ToString());
                ekle.SubItems.Add(oku["OdemeTuru"].ToString());
                ekle.SubItems.Add(oku["Tutar"].ToString());
                ekle.SubItems.Add(oku["Tarih"].ToString());
                listView1.Items.Add(ekle);

            }

            baglanti.Close();
        }
        private void Kasa_Load(object sender, EventArgs e)
        {
            goster();
            ds.Clear();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            goster();
            {

                double toplam = 0;

                double[] topla = new double[listView1.Items.Count]; // sonuç ondalıklı değer çıkabilir, işimizi sağlama alabilmek için double kullandık

                for (int i = 0; i < listView1.Items.Count; i++) //Listviewdeki tüm değerleri alabilmek için for kullandık
                {

                    topla[i] = Convert.ToDouble(listView1.Items[i].SubItems[3].Text.ToString());// burada dikkat edilmesi gereken, SubItems değeri 2 kolon olduğu için 0. kolon ürünün adı 1. kolon ise fiyatı göstermekte

                    toplam = toplam + topla[i];

                }

                textBox1.Text = toplam.ToString("c");

            }
            baglanti.Close();
        }
    }
}
