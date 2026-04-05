using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MahmutovKontr2semestr.DB;

namespace MahmutovKontr2semestr
{
    public partial class DirectorMenu : Form
    {
        private TitleUserControl Title;
        private Workers Worker;

        public DirectorMenu(Workers worker)
        {
            InitializeComponent();
            Title = new TitleUserControl("Меню", "Выйти");
            this.Controls.Add(Title);

            Worker = worker;
        }

        private void buttonWorkers_Click(object sender, EventArgs e)
        {
            FormWorkers frm = new FormWorkers(Worker);
            frm.ShowDialog();
        }

        private void DirectorMenu_Load(object sender, EventArgs e)
        {
            Title.ChangeSize(this.Width);

            labelWelcome.Text = $"Добро пожаловать\n{Worker.Second_Name} {Worker.First_Name} {Worker.Middle_Name}";
        }
    }
}
