using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Диплом.EF;

namespace Диплом
{
    public partial class Form1 : Form
    {
        public static Пользователь пользователь;

        public Form1()
        {
            InitializeComponent();

            textBoxPassword.PasswordChar = '*';
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxLogin.Text))
            {
                MessageBox.Show("Введите логин!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(textBoxPassword.Text))
            {
                MessageBox.Show("Введите пароль!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string hashedPassword = SHA256Builder.ConvertToHash(textBoxPassword.Text);

            пользователь = null;
            Model1 model1 = new Model1();

            пользователь = model1.Пользователь.FirstOrDefault(x => x.логин == textBoxLogin.Text && x.хеш_пароля == hashedPassword);

            if (пользователь != null)
            {
                if (пользователь.активен != true)
                {
                    MessageBox.Show("Учетная запись заблокирована! Обратитесь к администратору.", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                CaprchForm captchaForm = new CaprchForm();
                if (captchaForm.ShowDialog() != DialogResult.OK)
                {
                    MessageBox.Show("Капча введена верно!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);



                    switch (пользователь.id_роли)
                    {
                        case 1:
                            Admin admin = new Admin();
                            admin.ShowDialog();
                            break;
                        case 2:
                            User user = new User();
                            user.ShowDialog();
                            break;
                        default:
                            MessageBox.Show($"Роль с ID = {пользователь.id_роли} не найдена!", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;
                    }
                }

                this.Hide();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!", "Ошибка авторизации",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBoxPassword.Clear();
                textBoxPassword.Focus();
            }
        }
    }
}
