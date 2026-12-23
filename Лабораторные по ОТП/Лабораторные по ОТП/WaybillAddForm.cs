using System;
using System.Linq;
using System.Windows.Forms;
using Лабораторные_по_ОТП.Enums;
using Лабораторные_по_ОТП.Models;
using Лабораторные_по_ОТП.Repositories;

namespace Лабораторные_по_ОТП
{
    public partial class WaybillAddForm : Form
    {
        public Waybill Waybill { get; private set; }
        private readonly IBusRepository _busRepo;
        private readonly IRouteRepository _routeRepo;
        private readonly IEmployeeRepository _empRepo;

        private ComboBox cmbBus, cmbRoute, cmbDriver, cmbShift;
        private DateTimePicker dtpDate;
        private Button btnOk, btnCancel;

        public WaybillAddForm(IBusRepository busRepo, IRouteRepository routeRepo, IEmployeeRepository empRepo)
        {
            InitializeComponent();
            _busRepo = busRepo;
            _routeRepo = routeRepo;
            _empRepo = empRepo;
            SetupControls();
            LoadComboBoxes();
        }

        private void SetupControls()
        {
            this.Text = "Добавить путевой лист";
            this.Width = 350;
            this.Height = 280;

            var lblBus = new Label { Text = "Автобус:", Top = 10, Left = 10, Width = 100 };
            cmbBus = new ComboBox { Top = 10, Left = 120, Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };

            var lblRoute = new Label { Text = "Маршрут:", Top = 45, Left = 10, Width = 100 };
            cmbRoute = new ComboBox { Top = 45, Left = 120, Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };

            var lblDriver = new Label { Text = "Водитель:", Top = 80, Left = 10, Width = 100 };
            cmbDriver = new ComboBox { Top = 80, Left = 120, Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };

            var lblDate = new Label { Text = "Дата:", Top = 115, Left = 10, Width = 100 };
            dtpDate = new DateTimePicker { Top = 115, Left = 120, Width = 180 };

            var lblShift = new Label { Text = "Смена:", Top = 150, Left = 10, Width = 100 };
            cmbShift = new ComboBox { Top = 150, Left = 120, Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };

            btnOk = new Button { Text = "Сохранить", Top = 190, Left = 10 };
            btnCancel = new Button { Text = "Отмена", Top = 190, Left = 100 };

            btnOk.Click += BtnOk_Click;
            btnCancel.Click += BtnCancel_Click;

            this.Controls.AddRange(new Control[] { lblBus, cmbBus, lblRoute, cmbRoute, lblDriver, cmbDriver, lblDate, dtpDate, lblShift, cmbShift, btnOk, btnCancel });
        }

        private void LoadComboBoxes()
        {
            cmbBus.DataSource = _busRepo.GetAll().ToList();
            cmbBus.DisplayMember = "BoardNumber";
            cmbRoute.DataSource = _routeRepo.GetAll().ToList();
            cmbRoute.DisplayMember = "RouteNumber";
            cmbDriver.DataSource = _empRepo.GetAll().Where(e => e.Role == EmployeeRole.Driver).ToList();
            cmbDriver.DisplayMember = "FullName";
            cmbShift.DataSource = Enum.GetValues(typeof(WorkShift));
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            if (cmbBus.SelectedItem == null || cmbRoute.SelectedItem == null || cmbDriver.SelectedItem == null || cmbShift.SelectedItem == null)
            {
                MessageBox.Show("Выберите все значения!");
                return;
            }
            var bus = (Bus)cmbBus.SelectedItem;
            var route = (Route)cmbRoute.SelectedItem;
            var driver = (Employee)cmbDriver.SelectedItem;
            var shift = (WorkShift)cmbShift.SelectedItem;
            Waybill = Waybill.Create(bus.Id, route.Id, driver.Id, dtpDate.Value, shift);
            DialogResult = DialogResult.OK;
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void WaybillAddForm_Load(object sender, EventArgs e)
        {

        }
    }
}