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
    public partial class BorrowForm : Form
    {
        IFirebaseConfig fc = new FirebaseConfig()
        {
            AuthSecret = "kCUADcqWfosi8Z2lJDcLg54pWPpbTNTigLtRCEep",
            BasePath = "https://otomasyon3-e8f76-default-rtdb.firebaseio.com/"
        };

        IFirebaseClient client;

        public BorrowForm()
        {
            InitializeComponent();
            client = new FireSharp.FirebaseClient(fc);
            LoadList();
        }

      
        void LoadList()
        {
            FirebaseResponse response = client.Get("Borrows");

            if (response.Body == "null")
            {
                dataGridView1.DataSource = null;
                return;
            }

            var data = JsonConvert.DeserializeObject<Dictionary<string, Borrow>>(response.Body);
            dataGridView1.DataSource = new List<Borrow>(data.Values);
        }

       
        private void btnBorrow_Click(object sender, EventArgs e)
        {
            Borrow b = new Borrow()
            {
                Id = int.Parse(textBox1.Text),
                MemberId = int.Parse(textBox2.Text),
                BookId = int.Parse(textBox3.Text),
                BorrowDate = dateTimePicker1.Value
            };

            client.Push("Borrows", b);
            LoadList();
            Temizle();
        }

       
        private void btnDelete_Click(object sender, EventArgs e)
        {
            FirebaseResponse response = client.Get("Borrows");
            var data = JsonConvert.DeserializeObject<Dictionary<string, Borrow>>(response.Body);

            foreach (var item in data)
            {
                if (item.Value.Id == int.Parse(textBox1.Text))
                {
                    client.Delete("Borrows/" + item.Key);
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
                dateTimePicker1.Value = Convert.ToDateTime(
                    dataGridView1.Rows[e.RowIndex].Cells[3].Value
                );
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
