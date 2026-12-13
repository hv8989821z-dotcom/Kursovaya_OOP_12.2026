using System.Windows;
using BeltWarehouse.Data;
using BeltWarehouse.Views;

namespace BeltWarehouse
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Создаем базу данных, если она еще не существует
            using (var context = new AppDbContext())
            {
                context.Database.EnsureCreated();
            }

            // Запускаем главное окно вручную
            var mainWindow = new MainWindow();
            mainWindow.Show();
        }
    }
}