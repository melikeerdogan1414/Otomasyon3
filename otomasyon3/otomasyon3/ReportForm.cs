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
    public partial class ReportForm : Form
    {
        IFirebaseConfig fc = new FirebaseConfig()
        {
            AuthSecret = "kCUADcqWfosi8Z2lJDcLg54pWPpbTNTigLtRCEep",
            BasePath = "https://otomasyon3-e8f76-default-rtdb.firebaseio.com/"
        };

        IFirebaseClient client;

        public ReportForm()
        {
            InitializeComponent();

           
            btnRaport.Click += new EventHandler(btnRaport_Click);

            client = new FireSharp.FirebaseClient(fc);
            RaporlariYukle();
        }

       
        void RaporlariYukle()
        {
            labelBook.Text = "Toplam Kitap: " + Say("Books");
            labelMember.Text = "Toplam Üye: " + Say("Members");
            labelBorrow.Text = "Toplam Ödünç: " + Say("Borrows");
        }

        
        int Say(string yol)
        {
            FirebaseResponse response = client.Get(yol);

            if (response.Body == "null")
                return 0;

            if (response.Body.TrimStart().StartsWith("["))
            {
                var liste = JsonConvert.DeserializeObject<List<object>>(response.Body);
                return liste.Count;
            }
            else
            {
                var dict = JsonConvert.DeserializeObject<Dictionary<string, object>>(response.Body);
                return dict.Count;
            }
        }

       
        private void btnRaport_Click(object sender, EventArgs e)
        {
            ExtraReportForm frm = new ExtraReportForm();
            frm.ShowDialog();
        }

       
        }
    }


    