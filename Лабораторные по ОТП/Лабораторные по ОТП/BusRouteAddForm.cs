using System;
using System.Windows.Forms;
using Лабораторные_по_ОТП.Models;
using Лабораторные_по_ОТП.Repositories;

namespace Лабораторные_по_ОТП
{
    public partial class BusRouteAddForm : Form
    {
        public BusRouteAssignment Assignment { get; private set; }
        private ComboBox cmbBus, cmbRoute;
        private Button btnOk, btnCancel;

        public BusRouteAddForm(IBusRepository busRepo, IRouteRepository routeRepo)
        {
            InitializeComponent();
            SetupControls();
            cmbBus.DataSource = busRepo.GetAll();
            cmbBus.DisplayMember = "BoardNumber";
            cmbRoute.DataSource = routeRepo.GetAll();
            cmbRoute.DisplayMember = "RouteNumber";
        }

        private void SetupControls()
        {
            this.Text = "Добавить закрепление";
            this.Width = 300;
            this.Height = 180;

            var lblBus = new Label { Text = "Автобус:", Top = 10, Left = 10, Width = 100 };
            cmbBus = new ComboBox { Top = 10, Left = 120, Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };

            var lblRoute = new Label { Text = "Маршрут:", Top = 45, Left = 10, Width = 100 };
            cmbRoute = new ComboBox { Top = 45, Left = 120, Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };

            btnOk = new Button { Text = "Сохранить", Top = 90, Left = 10 };
            btnCancel = new Button { Text = "Отмена", Top = 90, Left = 100 };

            btnOk.Click += BtnOk_Click;
            btnCancel.Click += BtnCancel_Click;

            this.Controls.AddRange(new Control[] { lblBus, cmbBus, lblRoute, cmbRoute, btnOk, btnCancel });
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            if (cmbBus.SelectedItem == null || cmbRoute.SelectedItem == null)
            {
                MessageBox.Show("Выберите автобус и маршрут!");
                return;
            }
            var bus = (Bus)cmbBus.SelectedItem;
            var route = (Route)cmbRoute.SelectedItem;
            Assignment = BusRouteAssignment.Create(bus.Id, route.Id);
            DialogResult = DialogResult.OK;
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}