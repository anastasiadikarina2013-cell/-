using System;
using System.Windows.Forms;
using Лабораторные_по_ОТП.Enums;
using Лабораторные_по_ОТП.Models;

namespace Лабораторные_по_ОТП
{
    public partial class EmployeeEditForm : Form
    {
        public Employee Employee { get; private set; }
        private TextBox txtFullName;
        private ComboBox cmbRole;
        private Button btnOk, btnCancel;

        public EmployeeEditForm(Employee employee = null)
        {
            InitializeComponent();
            SetupControls();
            cmbRole.DataSource = Enum.GetValues(typeof(EmployeeRole));
            if (employee != null)
            {
                txtFullName.Text = employee.FullName;
                cmbRole.SelectedItem = employee.Role;
            }
        }

        private void SetupControls()
        {
            this.Text = "Сотрудник";
            this.Width = 300;
            this.Height = 220;

            var lblName = new Label { Text = "ФИО:", Top = 10, Left = 10, Width = 100 };
            txtFullName = new TextBox { Top = 10, Left = 120, Width = 140 };

            var lblRole = new Label { Text = "Роль:", Top = 45, Left = 10, Width = 100 };
            cmbRole = new ComboBox { Top = 45, Left = 120, Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };

            btnOk = new Button { Text = "Сохранить", Top = 90, Left = 10 };
            btnCancel = new Button { Text = "Отмена", Top = 90, Left = 100 };

            btnOk.Click += BtnOk_Click;
            btnCancel.Click += BtnCancel_Click;

            this.Controls.AddRange(new Control[] { lblName, txtFullName, lblRole, cmbRole, btnOk, btnCancel });
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) || cmbRole.SelectedItem == null)
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }
            Employee = Employee.Create(txtFullName.Text, (EmployeeRole)cmbRole.SelectedItem);
            DialogResult = DialogResult.OK;
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}