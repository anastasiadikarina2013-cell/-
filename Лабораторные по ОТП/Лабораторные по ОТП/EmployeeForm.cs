using System;
using System.Windows.Forms;
using Лабораторные_по_ОТП.Models;
using Лабораторные_по_ОТП.Repositories;

namespace Лабораторные_по_ОТП
{
    public partial class EmployeeForm : Form
    {
        private readonly IEmployeeRepository _empRepo;
        private DataGridView dataGridViewEmployees;
        private Button btnAdd, btnEdit, btnDelete;

        public EmployeeForm(IEmployeeRepository empRepo)
        {
            InitializeComponent();
            _empRepo = empRepo;
            SetupControls();
            LoadData();
        }

        private void SetupControls()
        {
            this.Text = "Справочник сотрудников";
            this.Width = 600;
            this.Height = 400;

            dataGridViewEmployees = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AllowUserToAddRows = false
            };
            this.Controls.Add(dataGridViewEmployees);

            var panel = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 40 };
            btnAdd = new Button { Text = "Добавить" };
            btnEdit = new Button { Text = "Редактировать" };
            btnDelete = new Button { Text = "Удалить" };

            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;

            panel.Controls.Add(btnAdd);
            panel.Controls.Add(btnEdit);
            panel.Controls.Add(btnDelete);
            this.Controls.Add(panel);
        }

        private void LoadData()
        {
            dataGridViewEmployees.DataSource = null;
            dataGridViewEmployees.DataSource = _empRepo.GetAll();
            if (dataGridViewEmployees.Columns["Id"] != null)
                dataGridViewEmployees.Columns["Id"].Visible = false;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (var editForm = new EmployeeEditForm())
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    _empRepo.Add(editForm.Employee);
                    LoadData();
                }
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewEmployees.CurrentRow == null) return;
            var emp = (Employee)dataGridViewEmployees.CurrentRow.DataBoundItem;
            using (var editForm = new EmployeeEditForm(emp))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    _empRepo.Update(editForm.Employee);
                    LoadData();
                }
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewEmployees.CurrentRow == null) return;
            var emp = (Employee)dataGridViewEmployees.CurrentRow.DataBoundItem;
            if (MessageBox.Show("Удалить сотрудника?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _empRepo.Delete(emp.Id);
                LoadData();
            }
        }
    }
}