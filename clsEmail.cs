using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Threading.Tasks;

namespace Laptop_Center
{
    public class clsEmail
    {

        public void subsicraib(frmOrder form)
        {
            form.OrderChanged += Hadel;
        }

        public void Hadel(object sender,DataTable dt)
        {
            // send Email
        }
    }
}
