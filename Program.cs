using CasaDako.Database;
using CasaDako.Forms;

namespace CasaDako;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (s, e) => MessageBox.Show("Something went wrong:\n\n" + e.Exception.Message, "Casa Dako", MessageBoxButtons.OK, MessageBoxIcon.Error);
        AppDomain.CurrentDomain.UnhandledException += (s, e) => MessageBox.Show("Unexpected error:\n\n" + (e.ExceptionObject as Exception)?.Message, "Casa Dako", MessageBoxButtons.OK, MessageBoxIcon.Error);
        try { _ = MongoContext.Instance; }
        catch (Exception ex)
        {
            MessageBox.Show("Could not connect to MongoDB.\nMake sure MongoDB is running and appsettings.json is correct.\n\n" + ex.Message,
                "Casa Dako - Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        Application.Run(new LandingForm());
    }
}
