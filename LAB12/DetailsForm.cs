using System.Drawing;
using System.Windows.Forms;

namespace LAB12
{
    public partial class DetailsForm : Form
    {
        public DetailsForm(Contact contact)
        {
            InitializeComponent();

            this.Text = "Подробная информация";
            this.Size = new Size(350, 220);

            Label labelName = new Label();
            labelName.Text = "Имя: " + contact.Name;
            labelName.Location = new Point(20, 30);
            labelName.AutoSize = true;

            Label labelCity = new Label();
            labelCity.Text = "Город: " + contact.City;
            labelCity.Location = new Point(20, 70);
            labelCity.AutoSize = true;

            Label labelPhone = new Label();
            labelPhone.Text = "Телефон: " + contact.Phone;
            labelPhone.Location = new Point(20, 110);
            labelPhone.AutoSize = true;

            this.Controls.Add(labelName);
            this.Controls.Add(labelCity);
            this.Controls.Add(labelPhone);
        }
    }
}