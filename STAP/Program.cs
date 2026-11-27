using STAP.Services;

namespace STAP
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

            // Em vez de a app fechar com um erro inesperado, mostra uma mensagem amigável
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (_, e) =>
                MessageBox.Show("Ocorreu um erro inesperado:\n\n" + e.Exception.Message, "STAP", MessageBoxButtons.OK, MessageBoxIcon.Error);

            if (Configuracao.MongoUri == null)
            {
                MessageBox.Show(Configuracao.MensagemSemConfiguracao, "STAP", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AppTheme.CarregarPreferencia();
            Application.Run(new MainPage());
        }
    }
}
