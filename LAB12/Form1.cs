using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace LAB12
{
    public partial class Form1 : Form
    {
        private BindingList<Contact> contacts;               
        private BindingSource bindingSource;
        private DataGridView dataGridViewContacts;
        private Label labelStatus;

        public Form1()
        {
            InitializeComponent();

            this.Text = "Мои контакты";
            this.Size = new Size(700, 450);

            contacts = new BindingList<Contact>();

            contacts.Add(new Contact{ Name = "Анна", City = "Минск", Phone = "+375291111111" });

            contacts.Add(new Contact{ Name = "Иван", City = "Гродно", Phone = "+375292222222" });

            contacts.Add(new Contact{ Name = "Мария", City = "Брест", Phone = "+375293333333" });

            bindingSource = new BindingSource();
            bindingSource.DataSource = contacts;

            dataGridViewContacts = new DataGridView();                     
            dataGridViewContacts.Location = new Point(20, 20);
            dataGridViewContacts.Size = new Size(640, 250);
            dataGridViewContacts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewContacts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewContacts.MultiSelect = false;
            dataGridViewContacts.ReadOnly = true;
            dataGridViewContacts.AllowUserToAddRows = false;

            dataGridViewContacts.DataSource = bindingSource;

            Button buttonAdd = new Button();
            buttonAdd.Text = "Добавить";
            buttonAdd.Location = new Point(20, 290);
            buttonAdd.Size = new Size(120, 35);
            buttonAdd.Click += buttonAdd_Click;

            Button buttonDetails = new Button();
            buttonDetails.Text = "Подробности";
            buttonDetails.Location = new Point(160, 290);
            buttonDetails.Size = new Size(120, 35);
            buttonDetails.Click += buttonDetails_Click;

            Button buttonDelete = new Button();
            buttonDelete.Text = "Удалить";
            buttonDelete.Location = new Point(300, 290);
            buttonDelete.Size = new Size(120, 35);
            buttonDelete.Click += buttonDelete_Click;

            labelStatus = new Label();
            labelStatus.Text = "Готово";
            labelStatus.Location = new Point(20, 350);
            labelStatus.AutoSize = true;

            Controls.Add(dataGridViewContacts);
            Controls.Add(buttonAdd);
            Controls.Add(buttonDetails);
            Controls.Add(buttonDelete);
            Controls.Add(labelStatus);
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            AddContactForm addForm = new AddContactForm();

            if (addForm.ShowDialog() == DialogResult.OK)
            {
                contacts.Add(addForm.NewContact);

                labelStatus.Text = "Контакт успешно добавлен.";

                MessageBox.Show(
                    "Новый контакт добавлен.",
                    "Информация",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        private void buttonDetails_Click(object sender, EventArgs e)
        {
            if (dataGridViewContacts.CurrentRow == null)
            {
                MessageBox.Show(
                    "Сначала выберите контакт.",
                    "Внимание",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            Contact? selectedContact = dataGridViewContacts.CurrentRow.DataBoundItem as Contact;

            DetailsForm detailsForm = new DetailsForm(selectedContact);
            detailsForm.Show();

            labelStatus.Text = "Открыта информация о контакте: " + selectedContact.Name;
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewContacts.CurrentRow == null)
            {
                MessageBox.Show(
                    "Выберите контакт для удаления.",
                    "Внимание",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            Contact? selectedContact = dataGridViewContacts.CurrentRow.DataBoundItem as Contact;

            DialogResult result = MessageBox.Show(
                "Вы действительно хотите удалить контакт " + selectedContact.Name + "?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                contacts.Remove(selectedContact);
                labelStatus.Text = "Контакт удалён.";

                MessageBox.Show(
                    "Контакт успешно удалён.",
                    "Информация",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }
    
    }
}