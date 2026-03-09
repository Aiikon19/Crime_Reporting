using System;
using System.Web.UI;

namespace ComplaintSystem.UserControls
{
    public partial class AccusedFormControl : UserControl
    {
        public string AccusedNumber { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DataBind();
            }
        }
    }
}