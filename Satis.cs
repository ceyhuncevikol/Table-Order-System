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
    public partial class Satis : Form
    {
        public Satis()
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
                ekle.SubItems.Add(oku["ResimYolu"].ToString());
                listView1.Items.Add(ekle);
            }

            baglanti.Close();
        }

        private void goster2()
        {
            listView2.Items.Clear();
            baglanti.Open();
            SqlCommand komut = new SqlCommand(" SELECT * FROM Satis where Masa= '"+ textBoxMasa.Text + "' and Durum='False'", baglanti);
            SqlDataReader oku = komut.ExecuteReader();

            while (oku.Read())
            {
                ListViewItem ekle = new ListViewItem();
                ekle.Text = oku["SparisNo"].ToString();
                ekle.SubItems.Add(oku["Adi"].ToString());
                ekle.SubItems.Add(oku["Fiyati"].ToString());
                ekle.SubItems.Add(oku["Grup"].ToString());
                ekle.SubItems.Add(oku["ResimYolu"].ToString());
                ekle.SubItems.Add(oku["Masa"].ToString());
                listView2.Items.Add(ekle);
            }

            baglanti.Close();
        }

        private void toplam()
        {
            double toplam = 0;

            double[] topla = new double[listView2.Items.Count]; // sonuç ondalıklı değer çıkabilir, işimizi sağlama alabilmek için double kullandık

            for (int i = 0; i < listView2.Items.Count; i++) //Listviewdeki tüm değerleri alabilmek için for kullandık
            {

                topla[i] = Convert.ToDouble(listView2.Items[i].SubItems[2].Text.ToString());// burada dikkat edilmesi gereken, SubItems değeri 2 kolon olduğu için 0. kolon ürünün adı 1. kolon ise fiyatı göstermekte

                toplam = toplam + topla[i];

            }

            textBox1.Text = toplam.ToString();


        }

        private void Satis_Load(object sender, EventArgs e)
        {
            goster();
            goster2();
            ds.Clear();



        }

        private void listView1_MouseClick(object sender, MouseEventArgs e)
        {
            textBox2.Text = listView1.SelectedItems[0].SubItems[0].Text;
            textBox3.Text = listView1.SelectedItems[0].SubItems[1].Text;
            textBox4.Text = listView1.SelectedItems[0].SubItems[2].Text;
            textBox5.Text = listView1.SelectedItems[0].SubItems[3].Text;
            textBox6.Text = listView1.SelectedItems[0].SubItems[4].Text;
            pictureBox1.ImageLocation = listView1.SelectedItems[0].SubItems[4].Text;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox5.Text != "" && textBox2.Text != "" && textBox3.Text != "" && textBox4.Text != "" && textBox6.Text != "")
            {

                baglanti.Open();
                SqlCommand komut = new SqlCommand("select * from Satis where Adi,Fiyati,Grup,ResimYolu,Masa='" + textBox3.Text + "'" + textBox4.Text + "'" + textBox5.Text + "'" + textBox6.Text + "'" + textBoxMasa.Text + "'", baglanti);
                komut.CommandText = " INSERT INTO Satis ( Adi,Fiyati,Grup,ResimYolu,Masa) VALUES ('" + textBox3.Text + "','" + textBox4.Text + "','" + textBox5.Text + "','" + textBox6.Text + "','" + textBoxMasa.Text + "')";
                komut.ExecuteNonQuery();
                komut.Dispose();
                baglanti.Close();
                textBox3.Text = "";
                textBox4.Text = "";
                textBox5.Text = "";
                textBox6.Text = "";
                textBox2.Text = "";
                pictureBox1.ImageLocation = "";
                ds.Clear();
                goster2();
                toplam();


            }
            else
            {
                MessageBox.Show("Baş Alan Geçmeyiniz.");
            }
        }

        private void listView2_MouseClick(object sender, MouseEventArgs e)
        {
            textBox7.Text = listView2.SelectedItems[0].SubItems[0].Text;
            textBox8.Text = listView2.SelectedItems[0].SubItems[1].Text;
            textBox9.Text = listView2.SelectedItems[0].SubItems[2].Text;
            textBox10.Text = listView2.SelectedItems[0].SubItems[3].Text;
            textBox11.Text = listView2.SelectedItems[0].SubItems[4].Text;
            pictureBox2.ImageLocation = listView2.SelectedItems[0].SubItems[4].Text;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox7.Text != "")
            {

                baglanti.Open();
                komut.Connection = baglanti;
                komut.CommandText = "DELETE FROM Satis WHERE SparisNo ='" + textBox7.Text + "'";
                komut.ExecuteNonQuery();
                komut.Dispose();
                baglanti.Close();
                goster2();
                textBox7.Text = "";
                textBox8.Text = "";
                textBox9.Text = "";
                textBox10.Text = "";
                textBox11.Text = "";
                pictureBox2.ImageLocation = "";
                toplam();


            }
            else
            {
                MessageBox.Show("Ürün Seçilmedi");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            
           
            this.Close();
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "" && comboBox1.Text != "")
            {

                baglanti.Open();
                SqlCommand komut = new SqlCommand("select * from Hesap where MasaNo,OdemeTuru,Tutar,Tarih='" + textBoxMasa.Text + "'" + comboBox1.Text + "'" + textBox1.Text + "'" + dateTimePicker1.Text + "'", baglanti);
                komut.CommandText = " INSERT INTO Hesap (MasaNo,OdemeTuru,Tutar,Tarih) VALUES ('" + textBoxMasa.Text + "','" + comboBox1.Text + "','" + textBox1.Text + "','" + dateTimePicker1.Text + "')";
                komut.ExecuteNonQuery();
                komut.Dispose();
                MessageBox.Show("Ödeme Alındı.");
                textBox1.Text = "";
                comboBox1.Text = "";
                komut.Connection = baglanti;
                komut.CommandText = "Update Satis set Durum='True' where Masa='" + textBoxMasa.Text + "'";
                komut.ExecuteNonQuery();
                komut.Dispose();
                baglanti.Close();
                goster2();
                toplam();
                ds.Clear();



            }
            else
            {
                MessageBox.Show("Baş Alan Geçmeyiniz.");
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            goster();
            goster2();
            toplam();
        }
    }
}
