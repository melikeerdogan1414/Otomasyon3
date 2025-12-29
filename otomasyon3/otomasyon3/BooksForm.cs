using FireSharp.Config;
using FireSharp.Interfaces;
using FireSharp.Response;
using Newtonsoft.Json;
using otomasyon3;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace otomasyon3
{
    public partial class BooksForm : Form
    {
        IFirebaseConfig fc = new FirebaseConfig()
        {
            AuthSecret = "kCUADcqWfosi8Z2lJDcLg54pWPpbTNTigLtRCEep",
            BasePath = "https://otomasyon3-e8f76-default-rtdb.firebaseio.com/"
        };

        IFirebaseClient client;

        public BooksForm()
        {
            InitializeComponent();
            client = new FireSharp.FirebaseClient(fc);
            LoadList();
        }

      
        void LoadList()
        {
            FirebaseResponse response = client.Get("Books");

            if (response.Body == "null")
            {
                dataGridView1.DataSource = null;
                return;
            }

           
            List<Book> books = JsonConvert.DeserializeObject<List<Book>>(response.Body);

            dataGridView1.DataSource = books;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Book b = new Book()
            {
                Id = int.Parse(textBox1.Text),
                Name = textBox2.Text,
                Author = textBox3.Text
            };

           
            client.Set("Books/" + b.Id, b);

            LoadList();
            Temizle();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = int.Parse(textBox1.Text);

            client.Delete("Books/" + id);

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
