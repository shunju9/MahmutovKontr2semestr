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
    public partial class FormWorkers : Form
    {
        private TitleUserControl Title;
        private Workers Worker;

        private Model1 model = new Model1();

        public FormWorkers(Workers worker)
        {
            InitializeComponent();
            Title = new TitleUserControl("Сотдруники", "Назад");
            this.Controls.Add(Title);

            Worker = worker;

            workersBindingSource.DataSource = model.Workers.ToList();
        }

        private void FormWorkers_Load(object sender, EventArgs e)
        {
            Title.ChangeSize(this.Width);
            label1.Text = $"Добро пожаловать\n{Worker.Second_Name} {Worker.First_Name} {Worker.Middle_Name}";
        }
    }
}
