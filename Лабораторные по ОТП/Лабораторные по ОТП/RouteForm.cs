using System;
using System.Windows.Forms;
using Лабораторные_по_ОТП.Models;
using Лабораторные_по_ОТП.Repositories;

namespace Лабораторные_по_ОТП
{
    public partial class RouteForm : Form
    {
        private readonly IRouteRepository _routeRepo;
        private DataGridView dataGridViewRoutes;
        private Button btnAdd, btnEdit, btnDelete;

        public RouteForm(IRouteRepository routeRepo)
        {
            InitializeComponent();
            _routeRepo = routeRepo;
            SetupControls();
            LoadData();
        }

        private void SetupControls()
        {
            this.Text = "Справочник маршрутов";
            this.Width = 600;
            this.Height = 400;

            dataGridViewRoutes = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AllowUserToAddRows = false
            };
            this.Controls.Add(dataGridViewRoutes);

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
            dataGridViewRoutes.DataSource = null;
            dataGridViewRoutes.DataSource = _routeRepo.GetAll();
            if (dataGridViewRoutes.Columns["Id"] != null)
                dataGridViewRoutes.Columns["Id"].Visible = false;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (var editForm = new RouteEditForm())
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    _routeRepo.Add(editForm.Route);
                    LoadData();
                }
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewRoutes.CurrentRow == null) return;
            var route = (Route)dataGridViewRoutes.CurrentRow.DataBoundItem;
            using (var editForm = new RouteEditForm(route))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    _routeRepo.Update(editForm.Route);
                    LoadData();
                }
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewRoutes.CurrentRow == null) return;
            var route = (Route)dataGridViewRoutes.CurrentRow.DataBoundItem;
            if (MessageBox.Show("Удалить маршрут?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _routeRepo.Delete(route.Id);
                LoadData();
            }
        }
    }
}