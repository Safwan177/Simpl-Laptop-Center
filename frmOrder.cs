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
    public partial class frmOrder : Form
    {
        public frmOrder(DataTable dt)
        {
            InitializeComponent();
            _dt= dt;    
        }
        
        public event EventHandler<DataTable> OrderChanged;
        private DataTable _dt=new DataTable();
        private decimal _TotalPraise = 0;
        private void frmOrder_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource= _dt;
            totalPrais();
           
        }
        public void totalPrais()
        {
            
            for(int i=0;i<_dt.Rows.Count;i++) 
            {
                _TotalPraise = Convert.ToDecimal(_dt.Rows[i]["Prais"]) * Convert.ToInt32(_dt.Rows[i]["Qantity"]);
            }

            lblItemCount.Text=_TotalPraise.ToString();

        }

        private void btnOrderDetails_Click(object sender, EventArgs e)
        {
            //the code
            OrderChanged?.Invoke(this, _dt);
        }


    }
}
