using System;
using System.IO;
using System.Windows.Forms;
using Microsoft.Extensions.Configuration;
using Serilog;
using Unity;

namespace Лабораторные_по_ОТП
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .Build();

            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(configuration)
                .CreateLogger();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var container = ContainerConfig.Configure();
            var mainForm = container.Resolve<MainForm>();
            Application.Run(mainForm);
        }
    }
}