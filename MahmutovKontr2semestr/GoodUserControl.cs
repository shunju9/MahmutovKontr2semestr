using MahmutovKontr2semestr.DB;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MahmutovKontr2semestr
{
    public partial class GoodUserControl : UserControl
    {
        public GoodUserControl()
        {
            InitializeComponent();
        }

        public void SetData(Goods good)
        {
            iDTextBox.Text = good.ID.ToString();
            nameTextBox.Text = good.Name;

            if (good.Image != null)
            {
                using (var ms = new MemoryStream(good.Image))
                {
                    pictureBox1.Image = Image.FromStream(ms);
                }
            }
            else
            {
                pictureBox1.Image = Properties.Resources.Default;
            }
        }
    }
}
