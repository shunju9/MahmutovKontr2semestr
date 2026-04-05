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
    public partial class AdminMenu : Form
    {
        private TitleUserControl Title;
        private Workers Worker;

        public AdminMenu(Workers worker)
        {
            InitializeComponent();
            Title = new TitleUserControl("Меню", "Выйти");
            this.Controls.Add(Title);

            Worker = worker;
        }

        private void buttonGoods_Click(object sender, EventArgs e)
        {
            FormGoods frm = new FormGoods(Worker);
            frm.ShowDialog();
        }

        private void AdminMenu_Load(object sender, EventArgs e)
        {
            Title.ChangeSize(this.Width);

            labelWelcome.Text = $"Добро пожаловать\n{Worker.Second_Name} {Worker.First_Name} {Worker.Middle_Name}";
        }
    }
    }

