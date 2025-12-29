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
    public partial class MainMenu : Form
    {
        private void FormAc(Form frm)
        {
            frm.ShowDialog();
        }
        public MainMenu()
        {
            InitializeComponent();
        }


        private void btnBooks_Click(object sender, EventArgs e)
        {
            FormAc(new BooksForm());
        }

        private void btnMembers_Click(object sender, EventArgs e)
        {
            FormAc(new MemberForm());
        }

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            FormAc(new BorrowForm());
        }


        private void btnReportsClick(object sender, EventArgs e)
        {
            FormAc(new ReportForm());
        }

       

        }
    }
    
    
    





     








