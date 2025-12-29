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
    public partial class MemberForm : Form
    {
        IFirebaseConfig fc = new FirebaseConfig()
        {
            AuthSecret = "kCUADcqWfosi8Z2lJDcLg54pWPpbTNTigLtRCEep",
            BasePath = "https://otomasyon3-e8f76-default-rtdb.firebaseio.com/"
        };

        IFirebaseClient client;

        public MemberForm()
        {
            InitializeComponent();
            client = new FireSharp.FirebaseClient(fc);
            LoadList();
        }

        
        void LoadList()
        {
            FirebaseResponse response = client.Get("Members");

            if (response.Body == "null")
            {
                dataGridView1.DataSource = null;
                return;
            }

            var data = JsonConvert.DeserializeObject<Dictionary<string, Member>>(response.Body);
            dataGridView1.DataSource = new List<Member>(data.Values);
        }

        
        private void btnAdd_Click(object sender, EventArgs e)
        {
            Member m = new Member()
            {
                Id = int.Parse(textBox1.Text),
                Name = textBox2.Text,
                Phone = textBox3.Text
            };

            client.Push("Members", m);
            LoadList();
            Temizle();
        }

       
        private void btnDelete_Click(object sender, EventArgs e)
        {
            FirebaseResponse response = client.Get("Members");
            var data = JsonConvert.DeserializeObject<Dictionary<string, Member>>(response.Body);

            foreach (var item in data)
            {
                if (item.Value.Id == int.Parse(textBox1.Text))
                {
                    client.Delete("Members/" + item.Key);
                    break;
                }
            }

            LoadList();
            Temizle();
        }

        
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                textBox1.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
                textBox2.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
                textBox3.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
            }
        }

        void Temizle()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
        }

        

        }
    }
