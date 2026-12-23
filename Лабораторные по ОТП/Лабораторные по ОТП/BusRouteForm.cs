using System;
using System.Windows.Forms;
using Лабораторные_по_ОТП.Models;
using Лабораторные_по_ОТП.Repositories;

namespace Лабораторные_по_ОТП
{
    public partial class BusRouteForm : Form
    {
        private readonly IBusRouteRepository _busRouteRepo;
        private readonly IBusRepository _busRepo;
        private readonly IRouteRepository _routeRepo;
        private DataGridView dataGridViewBusRoutes;
        private Button btnAdd, btnDelete;

        public BusRouteForm(IBusRouteRepository busRouteRepo, IBusRepository busRepo, IRouteRepository routeRepo)
        {
            InitializeComponent();
            _busRouteRepo = busRouteRepo;
            _busRepo = busRepo;
            _routeRepo = routeRepo;
            SetupControls();
            LoadData();
        }

        private void SetupControls()
        {
            this.Text = "Закрепления автобусов за маршрутами";
            this.Width = 600;
            this.Height = 400;

            dataGridViewBusRoutes = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AllowUserToAddRows = false
            };
            this.Controls.Add(dataGridViewBusRoutes);

            var panel = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 40 };
            btnAdd = new Button { Text = "Добавить" };
            btnDelete = new Button { Text = "Удалить" };
            btnAdd.Click += BtnAdd_Click;
            btnDelete.Click += BtnDelete_Click;
            panel.Controls.Add(btnAdd);
            panel.Controls.Add(btnDelete);
            this.Controls.Add(panel);
        }

        private void LoadData()
        {
            dataGridViewBusRoutes.DataSource = null;
            dataGridViewBusRoutes.DataSource = _busRouteRepo.GetAll();
            if (dataGridViewBusRoutes.Columns["Id"] != null)
                dataGridViewBusRoutes.Columns["Id"].Visible = false;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (var addForm = new BusRouteAddForm(_busRepo, _routeRepo))
            {
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    _busRouteRepo.Add(addForm.Assignment);
                    LoadData();
                }
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewBusRoutes.CurrentRow == null) return;
            var assignment = (BusRouteAssignment)dataGridViewBusRoutes.CurrentRow.DataBoundItem;
            if (MessageBox.Show("Удалить закрепление?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _busRouteRepo.Delete(assignment.Id);
                LoadData();
            }
        }
    }
}