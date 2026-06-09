<<<<<<< HEAD
﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class _Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string[] cities = { "Lucknow", "Kanpur", "Sitapur", "Barabanki" };
            //DDLCity.Items.Add(new ListItem("Select city", ""));
            foreach (string city in cities)
            {
               DDLCity.Items.Add(new ListItem(city, city));
            }
            DDLCity.Items.Insert(0, new ListItem("----Select City---", ""));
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

public partial class _Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string[] cities = { "Lucknow", "Kanpur", "Sitapur", "Barabanki" };
            //DDLCity.Items.Add(new ListItem("Select city", ""));
            foreach (string city in cities)
            {
               DDLCity.Items.Add(new ListItem(city, city));
            }
            DDLCity.Items.Insert(0, new ListItem("----Select City---", ""));
        }
    }
=======
﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class _Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string[] cities = { "Lucknow", "Kanpur", "Sitapur", "Barabanki" };
            //DDLCity.Items.Add(new ListItem("Select city", ""));
            foreach (string city in cities)
            {
               DDLCity.Items.Add(new ListItem(city, city));
            }
            DDLCity.Items.Insert(0, new ListItem("----Select City---", ""));
        }
    }
>>>>>>> 136ab3f2d3248c3ff524b5e3961b732fc134fec4
>>>>>>> 55c7a8c460464ebc7b8089e3b967921b66e1e1f5
}