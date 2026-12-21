
using DryCleaning.Data;
using DryCleaning.Forms;
using DryCleaning.Services;

namespace DryCleaning;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        string databasePath = Path.Combine(
            AppContext.BaseDirectory,
            "cleaning.db"
        );

        var repository = new OrderRepository(databasePath);
        repository.InitializeDatabase();

        var validator = new OrderValidator();
        var orderService = new OrderService(repository, validator);

        Application.Run(new MainForm(orderService));
    }
}
