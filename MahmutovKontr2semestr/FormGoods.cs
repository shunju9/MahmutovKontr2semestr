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
    public partial class FormGoods : Form
    {
        private TitleUserControl Title;
        private Workers Worker;

        private Model1 model = new Model1();

        private int firstID = 0, lastID = 6;

        private List<Goods> goods;
        public FormGoods(Workers worker)
        {
            InitializeComponent();
            InitializeComponent();
            Title = new TitleUserControl("Товары", "Назад");
            this.Controls.Add(Title);

            Worker = worker;

            goods = model.Goods.OrderBy(x => x.ID).ToList();
        }
        private void UpdateButtonsEnabled()
        {
            buttonRight.Enabled = model.Goods.Where(x => x.ID > lastID).Count() != 0;
            buttonLeft.Enabled = firstID != 0;
        }

        private void FormGoods_Load(object sender, EventArgs e)
        {
            Title.ChangeSize(this.Width);
            label1.Text = $"Добро пожаловать\n{Worker.Second_Name} {Worker.First_Name} {Worker.Middle_Name}";

            ShowGoods();
        }

        private void buttonRight_Click(object sender, EventArgs e)
        {
            firstID = lastID;
            lastID += 6;
            ShowGoods();
            UpdateButtonsEnabled();
        }

        private void buttonLeft_Click(object sender, EventArgs e)
        {
            lastID = firstID;
            firstID = Math.Max(0, firstID - 6);
            ShowGoods();
            UpdateButtonsEnabled();
        }
        private void ShowGoods()
        {
            for (int i = 0; i < 6; i++)
            {
                GoodUserControl userControl = groupBox1.Controls[5 - i] as GoodUserControl;

                try
                {
                    userControl.Show();
                    userControl.SetData(goods[i + firstID]);
                }
                catch (ArgumentOutOfRangeException)
                {
                    userControl.Hide();
                }
            }
        }
    }
}
