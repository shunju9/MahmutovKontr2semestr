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
    public partial class FormSoldGoods : Form
    {
        private TitleUserControl Title;
        private Workers Worker;

        private Model1 model = new Model1();

        public FormSoldGoods(Workers worker)
        {
            InitializeComponent();
            Title = new TitleUserControl("Проданный товар", "Назад");
            this.Controls.Add(Title);

            Worker = worker;
        }

        private void FormSoldGoods_Load(object sender, EventArgs e)
        {
            Title.ChangeSize(this.Width);

            labelWelcome.Text = $"{Worker.Second_Name} {Worker.First_Name} {Worker.Middle_Name}";

            var res = from sold_item in model.Sold_item
                      join good in model.Goods on sold_item.ID_Good equals good.ID
                      join worker in model.Workers on sold_item.ID_Worker equals worker.ID
                      where worker.ID == Worker.ID
                      orderby sold_item.Date_of_sale descending
                      select new
                      {
                          Наименование = good.Name,
                          Тип = good.Type,
                          Дата = sold_item.Date_of_sale,
                          Цена = good.Price,
                          Фото = good.Image,
                          Работник = worker.Second_Name + " " + worker.First_Name
                      };

            dataGridView1.RowTemplate.Height = 50;

            dataGridView1.DataSource = res.ToList();
            dataGridView1.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            foreach (DataGridViewColumn column in dataGridView1.Columns)
            {
                if (column is DataGridViewImageColumn)
                {
                    var clm = (DataGridViewImageColumn)column;
                    clm.ImageLayout = DataGridViewImageCellLayout.Stretch;
                    clm.Width = 50;
                    clm.DefaultCellStyle.NullValue = Properties.Resources.Default;
                }
            }
        }
    }
}

