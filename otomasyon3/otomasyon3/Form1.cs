using FireSharp;
using FireSharp.Config;
using FireSharp.Interfaces;
using FireSharp.Response;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace otomasyon3
{
    public partial class Form1 : Form
 {
        User user = new User();
       
        public Form1()
        {
            InitializeComponent();
        }
        IFirebaseConfig fc = new FirebaseConfig()
        {
            AuthSecret = "kCUADcqWfosi8Z2lJDcLg54pWPpbTNTigLtRCEep",
            BasePath = "https://otomasyon3-e8f76-default-rtdb.firebaseio.com/"

        };
        IFirebaseClient client;


        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                client = new FireSharp.FirebaseClient(fc);

              
                user.Username = "admin";
                user.Password = "1234";
            }
            catch
            {
                MessageBox.Show("Veri tabanı bağlantı hatası");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string girilenKullaniciAdi = txtKullaniciAdi.Text;
            string girilenSifre = txtSifre.Text;

            bool basariliMi = user.Login(girilenKullaniciAdi, girilenSifre);

            
            LoginLog log = new LoginLog()
            {
                KullaniciAdi = girilenKullaniciAdi,
                GirisZamani = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"),
                Durum = basariliMi ? "Başarılı" : "Başarısız"
            };

            client.Push("GirisKayitlari", log);

            if (basariliMi)
            {
                MainMenu menu = new MainMenu(); 
                menu.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı");
            }
        }
    }
}
