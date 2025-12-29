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
    public partial class ExtraReportForm : Form
    {
        IFirebaseConfig fc = new FirebaseConfig()
        {
            AuthSecret = "kCUADcqWfosi8Z2lJDcLg54pWPpbTNTigLtRCEep",
            BasePath = "https://otomasyon3-e8f76-default-rtdb.firebaseio.com/"
        };

        IFirebaseClient client;

        public ExtraReportForm()
        {
            InitializeComponent();
            client = new FireSharp.FirebaseClient(fc);
        }

      
        private void btnBooks_Click(object sender, EventArgs e)
        {
            FirebaseResponse response = client.Get("Books");

            if (response.Body == "null")
            {
                dataGridView1.DataSource = null;
                return;
            }

            List<Book> liste =
                JsonConvert.DeserializeObject<List<Book>>(response.Body);

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = liste;
        }

       
        private void btnMembers_Click(object sender, EventArgs e)
        {
            FirebaseResponse response = client.Get("Members");

            if (response.Body == "null")
            {
                dataGridView1.DataSource = null;
                return;
            }

           
            if (response.Body.TrimStart().StartsWith("{"))
            {
                var dict = JsonConvert.DeserializeObject<Dictionary<string, Member>>(response.Body);
                dataGridView1.DataSource = new List<Member>(dict.Values);
            }
            
            else
            {
                var liste = JsonConvert.DeserializeObject<List<Member>>(response.Body);
                dataGridView1.DataSource = liste;
            }
        }


       
        private void btnBorrows_Click(object sender, EventArgs e)
        {
            FirebaseResponse response = client.Get("Borrows");

            if (response.Body == "null")
            {
                dataGridView1.DataSource = null;
                return;
            }

            if (response.Body.TrimStart().StartsWith("{"))
            {
                var dict = JsonConvert.DeserializeObject<Dictionary<string, Borrow>>(response.Body);
                dataGridView1.DataSource = new List<Borrow>(dict.Values);
            }
            else
            {
                var liste = JsonConvert.DeserializeObject<List<Borrow>>(response.Body);
                dataGridView1.DataSource = liste;
            }
        }

       
        }
    }

