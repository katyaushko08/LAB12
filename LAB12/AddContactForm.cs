using System;
using System.Drawing;
using System.Windows.Forms;

namespace LAB12
{
    public partial class AddContactForm : Form
    {
        private TextBox textBoxName;
        private TextBox textBoxCity;
        private TextBox textBoxPhone;

        public Contact NewContact { get; private set; }

        public AddContactForm()
        {
            InitializeComponent();

            this.Text = "Добавление контакта";
            this.Size = new Size(350, 280);

            Label labelName = new Label();
            labelName.Text = "Имя:";
            labelName.Location = new Point(20, 20);
            labelName.AutoSize = true;

            this.Controls.Add(labelName);

            textBoxName = new TextBox();
            textBoxName.Location = new Point(120, 20);
            textBoxName.Width = 180;

            this.Controls.Add(textBoxName);

            Label labelCity = new Label();
            labelCity.Text = "Город:";
            labelCity.Location = new Point(20, 60);
            labelCity.AutoSize = true;

            this.Controls.Add(labelCity);

            textBoxCity = new TextBox();
            textBoxCity.Location = new Point(120, 60);
            textBoxCity.Width = 180;

            this.Controls.Add(textBoxCity);

            Label labelPhone = new Label();
            labelPhone.Text = "Телефон:";
            labelPhone.Location = new Point(20, 100);
            labelPhone.AutoSize = true;

            this.Controls.Add(labelPhone);

            textBoxPhone = new TextBox();
            textBoxPhone.Location = new Point(120, 100);
            textBoxPhone.Width = 180;

            this.Controls.Add(textBoxPhone);

            Button buttonAdd = new Button();
            buttonAdd.Text = "Добавить";
            buttonAdd.Location = new Point(40, 160);
            buttonAdd.Click += buttonAdd_Click;

            Controls.Add(buttonAdd);

            Button buttonCancel = new Button();
            buttonCancel.Text = "Отмена";
            buttonCancel.Location = new Point(170, 160);
            buttonCancel.Click += buttonCancel_Click;

            Controls.Add(buttonCancel);

        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                MessageBox.Show(
                    "Введите имя контакта.",
                    "Предупреждение",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (string.IsNullOrWhiteSpace(textBoxCity.Text))
            {
                MessageBox.Show(
                    "Введите город контакта.",
                    "Предупреждение",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (string.IsNullOrWhiteSpace(textBoxPhone.Text))
            {
                MessageBox.Show(
                    "Введите номер контакта.",
                    "Предупреждение",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            NewContact = new Contact
            {
                Name = textBoxName.Text,
                City = textBoxCity.Text,
                Phone = textBoxPhone.Text
            };

            DialogResult = DialogResult.OK;
            Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}