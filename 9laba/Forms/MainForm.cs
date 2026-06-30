using _9laba.Models;
using StudentsPhoto.Models;
using System;
using System.Data.Entity;
using System.Drawing;
using System.Windows.Forms;

namespace _9laba.Forms
{
    public class MainForm : Form
    {
        private DataGridView dataGridView;
        private Button buttonAdd;

        private StudentContext db;

        public MainForm()
        {
            InitializeComponent();

            db = new StudentContext();

            Load += MainForm_Load;
        }

        private void InitializeComponent()
        {
            this.Text = "Студенты";

            this.StartPosition = FormStartPosition.CenterScreen;

            this.Width = 900;

            this.Height = 500;



            dataGridView = new DataGridView();

            dataGridView.Location = new Point(20, 20);

            dataGridView.Width = 840;

            dataGridView.Height = 350;

            dataGridView.ReadOnly = true;

            dataGridView.AllowUserToAddRows = false;

            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;



            buttonAdd = new Button();

            buttonAdd.Text = "Добавить";

            buttonAdd.Location = new Point(20, 390);

            buttonAdd.Width = 150;

            buttonAdd.Height = 40;

            buttonAdd.Click += ButtonAdd_Click;



            Controls.Add(dataGridView);

            Controls.Add(buttonAdd);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void LoadStudents()
        {
            db.Students.Load();

            dataGridView.DataSource = db.Students.Local.ToBindingList();

            if (dataGridView.Columns["Photo"] != null)
                dataGridView.Columns["Photo"].Visible = false;
        }

        private void ButtonAdd_Click(object sender, EventArgs e)
        {
            AddStudentForm form = new AddStudentForm();

            form.ShowDialog();

            db.Students.Load();

            dataGridView.DataSource = null;

            dataGridView.DataSource = db.Students.Local.ToBindingList();

            if (dataGridView.Columns["Photo"] != null)
                dataGridView.Columns["Photo"].Visible = false;
        }
    }
}