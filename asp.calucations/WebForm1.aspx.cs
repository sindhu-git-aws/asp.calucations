using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace asp.calucations
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        public int num1, num2, result;

                   
        





        protected void btnadd_Click(object sender, EventArgs e)
        {
            int num1 = Convert.ToInt32(txtnum1.Text);
            int num2 = Convert.ToInt32(txtnum2.Text);
            int result = num1 + num2;
            lblresult.Text = result.ToString();

        }

        protected void btnsub_Click1(object sender, EventArgs e)
        {
            int num1 = Convert.ToInt32(txtnum1.Text);
            int num2 = Convert.ToInt32(txtnum2.Text);
            int result = num1 - num2;
            lblresult.Text = result.ToString();
        }

        protected void btnmul_Click1(object sender, EventArgs e)
        {
            int num1 = Convert.ToInt32(txtnum1.Text);
            int num2 = Convert.ToInt32(txtnum2.Text);
            int result = num1 * num2;
            lblresult.Text = result.ToString();
        }

        protected void btndiv_Click1(object sender, EventArgs e)
        {
            int num1 = Convert.ToInt32(txtnum1.Text);
            int num2 = Convert.ToInt32(txtnum2.Text);
            int result = num1 / num2;
            lblresult.Text = result.ToString();
        }

        
        protected void Page_Load(object sender, EventArgs e)
        {

        }

     
    }
}