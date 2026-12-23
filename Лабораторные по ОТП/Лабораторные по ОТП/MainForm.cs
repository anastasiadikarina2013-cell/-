using System;
using System.Windows.Forms;
using Лабораторные_по_ОТП.Reports;
using Лабораторные_по_ОТП.Repositories;

namespace Лабораторные_по_ОТП
{
    public partial class MainForm : Form
    {
        private readonly IBusRepository _busRepo;
        private readonly IRouteRepository _routeRepo;
        private readonly IEmployeeRepository _empRepo;
        private readonly IWaybillRepository _waybillRepo;
        private readonly IBusRouteRepository _busRouteRepo;

        public MainForm(IBusRepository busRepo, IRouteRepository routeRepo,
            IEmployeeRepository empRepo, IWaybillRepository waybillRepo,
            IBusRouteRepository busRouteRepo)
        {
            InitializeComponent();
            _busRepo = busRepo;
            _routeRepo = routeRepo;
            _empRepo = empRepo;
            _waybillRepo = waybillRepo;
            _busRouteRepo = busRouteRepo;

            BuildMenu();
        }

        private void BuildMenu()
        {
            var menuStrip = new MenuStrip();

            var справочники = new ToolStripMenuItem("Справочники");
            var автобусы = new ToolStripMenuItem("Автобусы");
            автобусы.Click += (s, e) => new BusForm(_busRepo).ShowDialog();
            var маршруты = new ToolStripMenuItem("Маршруты");
            маршруты.Click += (s, e) => new RouteForm(_routeRepo).ShowDialog();
            var сотрудники = new ToolStripMenuItem("Сотрудники");
            сотрудники.Click += (s, e) => new EmployeeForm(_empRepo).ShowDialog();
            справочники.DropDownItems.AddRange(new ToolStripItem[] { автобусы, маршруты, сотрудники });

            var операции = new ToolStripMenuItem("Операции");
            var путевые = new ToolStripMenuItem("Путевые листы");
            путевые.Click += (s, e) => new WaybillForm(_waybillRepo, _busRepo, _routeRepo, _empRepo).ShowDialog();
            var закрепления = new ToolStripMenuItem("Закрепления");
            закрепления.Click += (s, e) => new BusRouteForm(_busRouteRepo, _busRepo, _routeRepo).ShowDialog();
            операции.DropDownItems.AddRange(new ToolStripItem[] { путевые, закрепления });

            var отчеты = new ToolStripMenuItem("Отчеты");
            var сформировать = new ToolStripMenuItem("Сформировать отчёт");
            сформировать.Click += (s, e) =>
            {
                var form = new ReportForm(
                    new WordReport(_busRepo, _routeRepo, _empRepo),
                    new ExcelReport(_waybillRepo, _busRepo),
                    new PdfReport(_waybillRepo));
                form.ShowDialog();
            };
            отчеты.DropDownItems.Add(сформировать);

            menuStrip.Items.AddRange(new ToolStripItem[] { справочники, операции, отчеты });
            this.MainMenuStrip = menuStrip;
            this.Controls.Add(menuStrip);
        }
    }
}