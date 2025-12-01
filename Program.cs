
using Mecanica_DBFirst.Vistas;

namespace Mecanica_DBFirst
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new frm_login());
        }
    }
}
//Scaffold-DbContext "Server=localhost;Port=3306;Database=mecanica_dbfirst;Uid=root;Pwd=;" Pomelo.EntityFrameworkCore.MySql -OutputDir Modelos -Force