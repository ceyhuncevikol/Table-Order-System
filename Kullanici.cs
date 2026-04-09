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
    public partial class Kullanici : Form
    {
        public Kullanici()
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
            SqlCommand komut = new SqlCommand(" SELECT * FROM Kullanici ", baglanti);
            SqlDataReader oku = komut.ExecuteReader();

            while (oku.Read())
            {
                ListViewItem ekle = new ListViewItem();
                ekle.Text = oku["KullaniciNo"].ToString();
                ekle.SubItems.Add(oku["KullaniciAdi"].ToString());
                ekle.SubItems.Add(oku["Adi"].ToString());
                ekle.SubItems.Add(oku["Soyadi"].ToString());
                listView1.Items.Add(ekle);
            }

            baglanti.Close();
        }
        private void Kullanici_Load(object sender, EventArgs e)
        {
            goster();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (textBox1.Text != "" && textBox2.Text != "" && textBox3.Text != "" && textBox4.Text != "")
            {

                baglanti.Open();
                SqlCommand komut = new SqlCommand("select * from Kullanici where KullaniciAdi,sifre,Adi,Soyadi='" + textBox1.Text + "'" + textBox2.Text + "'" + textBox3.Text + "'" + textBox4.Text + "'", baglanti);
                komut.CommandText = " INSERT INTO Kullanici ( KullaniciAdi,sifre,Adi,Soyadi) VALUES ('" + textBox1.Text + "','" + textBox2.Text + "','" + textBox3.Text + "','" + textBox4.Text + "')";
                komut.ExecuteNonQuery();
                komut.Dispose();
                baglanti.Close();
                MessageBox.Show("Kayıt Tamamlandı.");
                textBox1.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
                textBox4.Text = "";
                ds.Clear();
                goster();


            }
            else
            {
                MessageBox.Show("Baş Alan Geçmeyiniz.");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox6.Text != "" & textBox2.Text != "")
            {


                baglanti.Open();
                SqlCommand komut = new SqlCommand("UPDATE Kullanici SET KullaniciAdi='" + textBox1.Text + "',sifre='" + textBox2.Text + "',Adi='" + textBox3.Text + "',Soyadi='" + textBox4.Text + "'WHERE id='" + textBox6.Text + "'", baglanti);
                komut.ExecuteNonQuery();
                baglanti.Close();
                MessageBox.Show("Kayıt Güncellendi!.");
                goster();
                textBox1.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
                textBox4.Text = "";
                textBox6.Text = "";
                button1.Enabled = true;

            }
            else
            {
                MessageBox.Show("Boş Alan Geçmeyiniz.");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (textBox6.Text != "")
            {
                DialogResult c;
                c = MessageBox.Show("Silmek İstediğinize Eminmisiniz?", "Uyarı!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (c == DialogResult.Yes)
                {


                    baglanti.Open();
                    komut.Connection = baglanti;
                    komut.CommandText = "DELETE FROM Kullanici WHERE KullaniciNo ='" + textBox6.Text + "'";
                    komut.ExecuteNonQuery();
                    komut.Dispose();
                    baglanti.Close();
                    MessageBox.Show("Silindi!");
                    goster();
                    textBox1.Text = "";
                    textBox2.Text = "";
                    textBox3.Text = "";
                    textBox4.Text = "";
                    textBox6.Text = "";
                    button1.Enabled = true;
                }
            }
            else
            {
                MessageBox.Show("Silinecek Kaydı Seçmelisiniz!");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox6.Text = "";
            goster();
            button1.Enabled = true;
        }

        private void listView1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            textBox6.Text = listView1.SelectedItems[0].SubItems[0].Text;
            textBox1.Text = listView1.SelectedItems[0].SubItems[1].Text;
            textBox3.Text = listView1.SelectedItems[0].SubItems[2].Text;
            textBox4.Text = listView1.SelectedItems[0].SubItems[3].Text;
            button1.Enabled = false;
        }
    }
}
