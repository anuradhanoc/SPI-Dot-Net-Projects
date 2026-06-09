<<<<<<< HEAD
﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class adminwelcome_userwelcome_userwelcome : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
           {
            Response.Redirect("~../default.aspx");
           }
           else
           { 
            Lbl_Userid.Text=Session["userid"]+"";
            Lbl_Username.Text=Session["username"]+"";
            }

        }
    }
=======
<<<<<<< HEAD
﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class adminwelcome_userwelcome_userwelcome : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
           {
            Response.Redirect("~../default.aspx");
           }
           else
           { 
            Lbl_Userid.Text=Session["userid"]+"";
            Lbl_Username.Text=Session["username"]+"";
            }

        }
    }
=======
﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class adminwelcome_userwelcome_userwelcome : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
           {
            Response.Redirect("~../default.aspx");
           }
           else
           { 
            Lbl_Userid.Text=Session["userid"]+"";
            Lbl_Username.Text=Session["username"]+"";
            }

        }
    }
>>>>>>> 136ab3f2d3248c3ff524b5e3961b732fc134fec4
>>>>>>> 55c7a8c460464ebc7b8089e3b967921b66e1e1f5
}