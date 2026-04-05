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
    public partial class FormAuthorization : Form
    {
        private TitleUserControl title;
        private Model1 model = new Model1();

        public FormAuthorization()
        {
            InitializeComponent();
            title = new TitleUserControl("Авторизация");
            this.Controls.Add(title);
        }

        private void FormAuthorization_Load(object sender, EventArgs e)
        {
            title.ChangeSize(this.Width);
        }

        private void FormAuthorization_ResizeEnd(object sender, EventArgs e)
        {
            title.ChangeSize(this.Width);
        }

        private void buttonEnter_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(LoginTb.Text) || String.IsNullOrEmpty(PasswordTb.Text))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            Workers worker = model.Workers.FirstOrDefault(x => x.Login == LoginTb.Text && x.Password == PasswordTb.Text);

            if (worker != null)
            {
                switch (worker.Role)
                {
                    case "Administrator":
                        AdminMenu adminForm = new AdminMenu(worker);
                        adminForm.ShowDialog();
                        break;
                    case "Seller":
                        SellerMenu sellerForm = new SellerMenu(worker);
                        sellerForm.ShowDialog();
                        break;
                    case "Director":
                        DirectorMenu directorForm = new DirectorMenu(worker);
                        directorForm.ShowDialog();
                        break;
                }
            }
            else
            {
                MessageBox.Show("Неверное имя пользователя или пароль");
            }
        }
    }
}