using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace discreteProject
{
    public partial class SORTING : Form
    {
        public SORTING()
        {
            InitializeComponent();
        }

        private void SORTING_Load(object sender, EventArgs e)
        {

        }

        private void name_Click(object sender, EventArgs e)
        {

        }

        private void next_Click(object sender, EventArgs e)
        {
            page2 p2 = new page2();
            p2.Show();
            this.Hide();
        }
    }
}
