using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Laptop_Center
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

       public DataTable dt = new DataTable();
        int ItemCount=0;
        private void pictureBox1_Click(object sender, EventArgs e)
        {


         

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dt.Columns.Add("ID", typeof(int));
            dt.Columns.Add("Name", typeof(string));
            dt.Columns.Add("Prais", typeof(double));
            dt.Columns.Add("Qantity", typeof(int));
        }

        private void btnHawawi_Click(object sender, EventArgs e)
        {
            dt.Rows.Add(1, "Hawawi laptop",1500, nudHawawi.Value);
            ItemCount++;
            lblItemCount.Text = ItemCount.ToString();
            btnHawawi.Enabled = false;
        }

        private void btnAppell_Click(object sender, EventArgs e)
        {
            dt.Rows.Add(2, "Apple laptop", 1700, nudAppel.Value);
            ItemCount++;
            lblItemCount.Text = ItemCount.ToString();
            btnAppell.Enabled = false;
        }

        private void btnHP_Click(object sender, EventArgs e)
        {
            dt.Rows.Add(3, "HP laptop", 1500, nudHP.Value);
            ItemCount++;
            lblItemCount.Text = ItemCount.ToString();
            btnHP.Enabled = false;
        }

        private void btnOrderDetails_Click(object sender, EventArgs e)
        {
            frmOrder frm = new frmOrder(dt);
            clsEmail clsEmail=new clsEmail();
            clsSMS clsSMS=new clsSMS();
            clsSMS.subsicraib(frm);
            clsEmail.subsicraib(frm);

            frm.ShowDialog();
        }
    }
}
