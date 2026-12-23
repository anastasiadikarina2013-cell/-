using System;
using System.Windows.Forms;
using Лабораторные_по_ОТП.Repositories;

namespace Лабораторные_по_ОТП
{
    public partial class WaybillForm : Form
    {
        private readonly IWaybillRepository _waybillRepo;
        private readonly IBusRepository _busRepo;
        private readonly IRouteRepository _routeRepo;
        private readonly IEmployeeRepository _empRepo;
        private DataGridView dataGridViewWaybills;
        private Button btnAdd;

        public WaybillForm(IWaybillRepository waybillRepo, IBusRepository busRepo,
            IRouteRepository routeRepo, IEmployeeRepository empRepo)
        {
            InitializeComponent();
            _waybillRepo = waybillRepo;
            _busRepo = busRepo;
            _routeRepo = routeRepo;
            _empRepo = empRepo;
            SetupControls();
            LoadData();
        }

        private void SetupControls()
        {
            this.Text = "Путевые листы";
            this.Width = 700;
            this.Height = 400;

            dataGridViewWaybills = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AllowUserToAddRows = false
            };
            this.Controls.Add(dataGridViewWaybills);

            var panel = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 40 };
            btnAdd = new Button { Text = "Добавить" };
            btnAdd.Click += BtnAdd_Click;
            panel.Controls.Add(btnAdd);
            this.Controls.Add(panel);
        }

        private void LoadData()
        {
            dataGridViewWaybills.DataSource = null;
            dataGridViewWaybills.DataSource = _waybillRepo.GetAll();
            if (dataGridViewWaybills.Columns["Id"] != null)
                dataGridViewWaybills.Columns["Id"].Visible = false;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (var addForm = new WaybillAddForm(_busRepo, _routeRepo, _empRepo))
            {
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    _waybillRepo.Add(addForm.Waybill);
                    LoadData();
                }
            }
        }

        private void WaybillForm_Load(object sender, EventArgs e)
        {

        }
    }
}