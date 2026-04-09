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
    public partial class Ana : Form
    {
        public Ana()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=localhost;Initial Catalog=kafe;Integrated Security=True;");
        SqlCommand komut = new SqlCommand();
        SqlDataAdapter adtr = new SqlDataAdapter();
        DataSet ds = new DataSet();


        private void listele()
        {
            //1
            baglanti.Open();
            SqlCommand komut1 = new SqlCommand("select * from Satis where Masa='1' and Durum='False'", baglanti);
            SqlDataReader oku1 = komut1.ExecuteReader();

            while (oku1.Read())
            {
                button1.BackColor = Color.MediumVioletRed; 
            }
            baglanti.Close();
            

            //2
            baglanti.Open();
            SqlCommand komut2 = new SqlCommand("select * from Satis where Masa='2'and Durum='False'", baglanti);
            SqlDataReader oku2 = komut2.ExecuteReader();

            while (oku2.Read())
            {
                button2.BackColor = Color.MediumVioletRed;
            }
            baglanti.Close();
            

            //3
            baglanti.Open();
            SqlCommand komut3 = new SqlCommand("select * from Satis where Masa='3'and Durum='False'", baglanti);
            SqlDataReader oku3 = komut3.ExecuteReader();

            while (oku3.Read())
            {
                button3.BackColor = Color.MediumVioletRed;
            }
            baglanti.Close();


            //4
            baglanti.Open();
            SqlCommand komut4 = new SqlCommand("select * from Satis where Masa='4' and Durum='False'", baglanti);
            SqlDataReader oku4 = komut4.ExecuteReader();

            while (oku4.Read())
            {
                button4.BackColor = Color.MediumVioletRed;
            }
            baglanti.Close();


            //5
            baglanti.Open();
            SqlCommand komut5 = new SqlCommand("select * from Satis where Masa='5'and Durum='False'", baglanti);
            SqlDataReader oku5 = komut5.ExecuteReader();

            while (oku5.Read())
            {
                button5.BackColor = Color.MediumVioletRed;
            }
            baglanti.Close();


            //6
            baglanti.Open();
            SqlCommand komut6 = new SqlCommand("select * from Satis where Masa='6'and Durum='False'", baglanti);
            SqlDataReader oku6 = komut6.ExecuteReader();

            while (oku6.Read())
            {
                button10.BackColor = Color.MediumVioletRed;
            }
            baglanti.Close();


            //7
            baglanti.Open();
            SqlCommand komut7 = new SqlCommand("select * from Satis where Masa='7'and Durum='False'", baglanti);
            SqlDataReader oku7 = komut7.ExecuteReader();

            while (oku7.Read())
            {
                button9.BackColor = Color.MediumVioletRed;
            }
            baglanti.Close();

            //8
            baglanti.Open();
            SqlCommand komut8 = new SqlCommand("select * from Satis where Masa='8'and Durum='False'", baglanti);
            SqlDataReader oku8 = komut8.ExecuteReader();

            while (oku8.Read())
            {
                button8.BackColor = Color.MediumVioletRed;
            }
            baglanti.Close();

            //9
            baglanti.Open();
            SqlCommand komut9 = new SqlCommand("select * from Satis where Masa='9'and Durum='False'", baglanti);
            SqlDataReader oku9 = komut9.ExecuteReader();

            while (oku9.Read())
            {
                button7.BackColor = Color.MediumVioletRed;
            }
            baglanti.Close();

            //10
            baglanti.Open();
            SqlCommand komut10 = new SqlCommand("select * from Satis where Masa='10'and Durum='False'", baglanti);
            SqlDataReader oku10 = komut9.ExecuteReader();

            while (oku10.Read())
            {
                button6.BackColor = Color.MediumVioletRed;
            }
            baglanti.Close();

        }
        private void ürünTanımToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UrunEkle urnekle = new UrunEkle();
            urnekle.Show();
            
        }

        private void button1_MouseClick(object sender, MouseEventArgs e)
        {
            Satis sat = new Satis();
            sat.Show();
            sat.textBoxMasa.Text = button1.Text.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void Ana_Load(object sender, EventArgs e)
        {
            listele();
        }

        private void button2_MouseClick(object sender, MouseEventArgs e)
        {
            Satis sat = new Satis();
            sat.Show();
            sat.textBoxMasa.Text = button2.Text.ToString();
        }

        private void button3_MouseClick(object sender, MouseEventArgs e)
        {
            Satis sat = new Satis();
            sat.Show();
            sat.textBoxMasa.Text = button3.Text.ToString();
        }

        private void button4_MouseClick(object sender, MouseEventArgs e)
        {
            Satis sat = new Satis();
            sat.Show();
            sat.textBoxMasa.Text = button4.Text.ToString();
        }

        private void button5_MouseClick(object sender, MouseEventArgs e)
        {
            Satis sat = new Satis();
            sat.Show();
            sat.textBoxMasa.Text = button5.Text.ToString();
        }

        private void button10_MouseClick(object sender, MouseEventArgs e)
        {
            Satis sat = new Satis();
            sat.Show();
            sat.textBoxMasa.Text = button10.Text.ToString();
        }

        private void button9_MouseClick(object sender, MouseEventArgs e)
        {
            Satis sat = new Satis();
            sat.Show();
            sat.textBoxMasa.Text = button9.Text.ToString();
        }

        private void button8_MouseClick(object sender, MouseEventArgs e)
        {
            Satis sat = new Satis();
            sat.Show();
            sat.textBoxMasa.Text = button8.Text.ToString();
        }

        private void button7_MouseClick(object sender, MouseEventArgs e)
        {
            Satis sat = new Satis();
            sat.Show();
            sat.textBoxMasa.Text = button7.Text.ToString();
        }

        private void button6_MouseClick(object sender, MouseEventArgs e)
        {
            Satis sat = new Satis();
            sat.Show();
            sat.textBoxMasa.Text = button6.Text.ToString();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            listele();
        }

        private void kasaDurumuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Kasa ks = new Kasa();
            ks.Show();
        }

        private void kullanıcıTanımToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Kullanici kl = new Kullanici();
            kl.Show();
        }

        private void button11_MouseClick(object sender, MouseEventArgs e)
        {
            listele();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}
