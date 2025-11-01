using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laptop_Center
{
    public class clsSMS
    {

        public void subsicraib(frmOrder form)
        {
            form.OrderChanged += Hadel;
        }

        public void Hadel(object sender, DataTable dt)
        {
            // send SMS 
        }
    }
}
