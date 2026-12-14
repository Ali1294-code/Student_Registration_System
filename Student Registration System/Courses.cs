using Hassan_Projket;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Student_Registration_System
{
    public partial class Courses : Form
    {
        public Courses()
        {
            InitializeComponent();
        }

        private void Add_button1_Click(object sender, EventArgs e)
        {
            About_As about = new About_As();
            about.ShowDialog();
        }
    }
}
