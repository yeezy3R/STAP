using STAP.Modelos;

namespace STAP.Services
{
    /// <summary>Utilizador com sessão iniciada (em memória).</summary>
    internal static class Sessao
    {
        public static User? Utilizador { get; private set; }

        public static bool Autenticado => Utilizador != null;

        public static string UserId => Utilizador?.Id ?? "";

        public static event Action? Alterada;

        public static void Iniciar(User user)
        {
            Utilizador = user;
            LembrarUtilizador(user.Nome);
            Alterada?.Invoke();
        }

        public static void Atualizar(User user)
        {
            Utilizador = user;
            Alterada?.Invoke();
        }

        public static void Terminar()
        {
            Utilizador = null;
            Alterada?.Invoke();
        }

        private static string FicheiroUltimoUtilizador =>
            Path.Combine(Configuracao.PastaDados, "ultimo_utilizador.txt");

        public static string UltimoUtilizador()
        {
            try
            {
                return File.Exists(FicheiroUltimoUtilizador) ? File.ReadAllText(FicheiroUltimoUtilizador).Trim() : "";
            }
            catch
            {
                return "";
            }
        }

        private static void LembrarUtilizador(string? nome)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(FicheiroUltimoUtilizador)!);
                File.WriteAllText(FicheiroUltimoUtilizador, nome ?? "");
            }
            catch
            {
                // Não é crítico.
            }
        }
    }
}
