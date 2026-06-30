using _9laba.Models;
using StudentsPhoto.Models;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace _9laba.Forms
{
    public partial class AddStudentForm : Form
    {
        private Label lblLastName;
        private Label lblFirstName;

        private TextBox txtLastName;
        private TextBox txtFirstName;

        private PictureBox pictureBox;

        private Button btnOpenImage;
        private Button btnSave;
        private Button btnCancel;

        private string imagePath = "";

        public AddStudentForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Добавление студента";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Width = 600;
            this.Height = 450;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            lblLastName = new Label();
            lblLastName.Text = "Фамилия";
            lblLastName.Location = new Point(30, 30);
            lblLastName.AutoSize = true;

            txtLastName = new TextBox();
            txtLastName.Location = new Point(120, 28);
            txtLastName.Width = 250;

            lblFirstName = new Label();
            lblFirstName.Text = "Имя";
            lblFirstName.Location = new Point(30, 70);
            lblFirstName.AutoSize = true;

            txtFirstName = new TextBox();
            txtFirstName.Location = new Point(120, 68);
            txtFirstName.Width = 250;

            pictureBox = new PictureBox();
            pictureBox.Location = new Point(120, 110);
            pictureBox.Width = 200;
            pictureBox.Height = 180;
            pictureBox.BorderStyle = BorderStyle.FixedSingle;
            pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;

            btnOpenImage = new Button();
            btnOpenImage.Text = "Выбрать фото";
            btnOpenImage.Location = new Point(120, 310);
            btnOpenImage.Width = 200;
            btnOpenImage.Click += BtnOpenImage_Click;

            btnSave = new Button();
            btnSave.Text = "Сохранить";
            btnSave.Location = new Point(120, 350);
            btnSave.Width = 95;
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button();
            btnCancel.Text = "Отмена";
            btnCancel.Location = new Point(225, 350);
            btnCancel.Width = 95;
            btnCancel.Click += BtnCancel_Click;

            Controls.Add(lblLastName);
            Controls.Add(txtLastName);

            Controls.Add(lblFirstName);
            Controls.Add(txtFirstName);

            Controls.Add(pictureBox);

            Controls.Add(btnOpenImage);

            Controls.Add(btnSave);
            Controls.Add(btnCancel);
        }
        private void BtnOpenImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();

            dialog.Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                imagePath = dialog.FileName;

                pictureBox.Image = Image.FromFile(imagePath);
            }
        }
        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (txtLastName.Text.Trim() == "")
            {
                MessageBox.Show("Введите фамилию");
                return;
            }

            if (txtFirstName.Text.Trim() == "")
            {
                MessageBox.Show("Введите имя");
                return;
            }

            Student student = new Student();

            student.LastName = txtLastName.Text;

            student.FirstName = txtFirstName.Text;

            if (imagePath != "")
            {
                student.Photo = File.ReadAllBytes(imagePath);
            }

            using (StudentContext db = new StudentContext())
            {
                db.Students.Add(student);

                db.SaveChanges();
            }

            MessageBox.Show("Студент успешно добавлен!");

            this.Close();
        }
        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}