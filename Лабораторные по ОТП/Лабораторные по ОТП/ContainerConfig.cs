using Unity;
using Unity.Lifetime;
using Лабораторные_по_ОТП.Data;
using Лабораторные_по_ОТП.Reports;
using Лабораторные_по_ОТП.Repositories;
using Лабораторные_по_ОТП.Repositories.Db;

namespace Лабораторные_по_ОТП
{
    public static class ContainerConfig
    {
        public static IUnityContainer Configure()
        {
            var container = new UnityContainer();

            container.RegisterType<DataContext>(new ContainerControlledLifetimeManager()); 
            container.RegisterType<IBusRepository, BusRepository>();
            container.RegisterType<IRouteRepository, RouteRepository>();
            container.RegisterType<IEmployeeRepository, EmployeeRepository>();
            container.RegisterType<IWaybillRepository, WaybillRepository>();
            container.RegisterType<IBusRouteRepository, BusRouteRepository>();
            container.RegisterType<WordReport>();
            container.RegisterType<ExcelReport>();
            container.RegisterType<PdfReport>();
            container.RegisterType<ReportForm>();

            return container;
        }
    }
}