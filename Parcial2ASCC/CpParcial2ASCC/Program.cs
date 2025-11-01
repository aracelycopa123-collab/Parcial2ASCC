using CadParcial2ASCC;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;

namespace CpParcial2ASCC
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Crear colección de servicios (Inyección de dependencias)
            var services = new ServiceCollection();

            var connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=Parcial2ASCC;Trusted_Connection=True;MultipleActiveResultSets=true";


            // Registrar el DbContext
            services.AddDbContext<Parcial2Context>(options =>
                options.UseSqlServer(connectionString));

            // Registrar el formulario principal (Form1)
            services.AddTransient<Form1>();

            // Construir el proveedor de servicios
            var serviceProvider = services.BuildServiceProvider();

            // Configuración del entorno de la aplicación
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Obtener la instancia del formulario y ejecutarlo
            var mainForm = serviceProvider.GetRequiredService<Form1>();
            Application.Run(mainForm);
        }
    }
}
