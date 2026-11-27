using System.Text.Json;

namespace STAP.Services
{
    /// <summary>
    /// Lê a configuração da aplicação sem guardar segredos no código.
    /// Ordem de procura da connection string do MongoDB:
    ///   1. variável de ambiente STAP_MONGO_URI
    ///   2. appsettings.json ao lado do STAP.exe
    ///   3. %AppData%\STAP\appsettings.json
    /// O ficheiro tem o formato: { "MongoUri": "mongodb+srv://..." }
    /// </summary>
    internal static class Configuracao
    {
        public const string NomeFicheiro = "appsettings.json";

        public static string PastaDados =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "STAP");

        private static readonly Lazy<string?> LazyUri = new(LerMongoUri);

        public static string? MongoUri => LazyUri.Value;

        public static string MensagemSemConfiguracao =>
            "Falta a configuração da base de dados.\n\n" +
            $"Cria o ficheiro \"{NomeFicheiro}\" ao lado do STAP.exe (ou em {PastaDados}) com:\n\n" +
            "{ \"MongoUri\": \"mongodb+srv://utilizador:palavra-passe@servidor/STAP\" }\n\n" +
            "Também podes definir a variável de ambiente STAP_MONGO_URI.";

        private static string? LerMongoUri()
        {
            string? env = Environment.GetEnvironmentVariable("STAP_MONGO_URI");
            if (!string.IsNullOrWhiteSpace(env))
            {
                return env.Trim();
            }

            foreach (string pasta in new[] { AppContext.BaseDirectory, PastaDados })
            {
                string? uri = LerDeFicheiro(Path.Combine(pasta, NomeFicheiro));
                if (uri != null)
                {
                    return uri;
                }
            }

            return null;
        }

        private static string? LerDeFicheiro(string caminho)
        {
            try
            {
                if (!File.Exists(caminho))
                {
                    return null;
                }

                using JsonDocument doc = JsonDocument.Parse(File.ReadAllText(caminho), new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true });
                return doc.RootElement.TryGetProperty("MongoUri", out JsonElement valor) && valor.GetString() is { Length: > 0 } uri
                    ? uri.Trim()
                    : null;
            }
            catch
            {
                return null;
            }
        }

        // ---------- Preferências locais (tema, etc.) ----------

        public static string? LerPreferencia(string nome)
        {
            try
            {
                string caminho = Path.Combine(PastaDados, nome + ".txt");
                return File.Exists(caminho) ? File.ReadAllText(caminho).Trim() : null;
            }
            catch
            {
                return null;
            }
        }

        public static void GuardarPreferencia(string nome, string valor)
        {
            try
            {
                Directory.CreateDirectory(PastaDados);
                File.WriteAllText(Path.Combine(PastaDados, nome + ".txt"), valor);
            }
            catch
            {
                // Não é crítico.
            }
        }
    }
}
