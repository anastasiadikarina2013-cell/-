using System;
using System.Windows.Forms;
using Лабораторные_по_ОТП.Models;

namespace Лабораторные_по_ОТП
{
    public partial class RouteEditForm : Form
    {
        public Route Route { get; private set; }
        private TextBox txtRouteNumber, txtName;
        private Button btnOk, btnCancel;

        public RouteEditForm(Route route = null)
        {
            InitializeComponent();
            SetupControls();
            if (route != null)
            {
                txtRouteNumber.Text = route.RouteNumber;
                txtName.Text = route.Name;
            }
        }

        private void SetupControls()
        {
            this.Text = "Маршрут";
            this.Width = 300;
            this.Height = 200;

            var lblNumber = new Label { Text = "Номер маршрута:", Top = 10, Left = 10, Width = 120 };
            txtRouteNumber = new TextBox { Top = 10, Left = 140, Width = 120 };

            var lblName = new Label { Text = "Название:", Top = 40, Left = 10, Width = 120 };
            txtName = new TextBox { Top = 40, Left = 140, Width = 120 };

            btnOk = new Button { Text = "Сохранить", Top = 80, Left = 10 };
            btnCancel = new Button { Text = "Отмена", Top = 80, Left = 100 };

            btnOk.Click += BtnOk_Click;
            btnCancel.Click += BtnCancel_Click;

            this.Controls.AddRange(new Control[] { lblNumber, txtRouteNumber, lblName, txtName, btnOk, btnCancel });
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRouteNumber.Text) || string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }
            Route = Route.Create(txtRouteNumber.Text, txtName.Text);
            DialogResult = DialogResult.OK;
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}