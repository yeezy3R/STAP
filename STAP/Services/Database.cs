using MongoDB.Driver;

namespace STAP.Services
{
    /// <summary>
    /// Ligação única ao MongoDB, partilhada por toda a aplicação.
    /// A connection string vem de <see cref="Configuracao"/> (appsettings.json ou STAP_MONGO_URI),
    /// nunca do código.
    /// </summary>
    internal static class Database
    {
        private static readonly Lazy<IMongoDatabase> LazyDb = new(() =>
        {
            string uri = Configuracao.MongoUri
                ?? throw new InvalidOperationException(Configuracao.MensagemSemConfiguracao);

            MongoClientSettings settings = MongoClientSettings.FromConnectionString(uri);
            settings.ServerSelectionTimeout = TimeSpan.FromSeconds(10);
            settings.ConnectTimeout = TimeSpan.FromSeconds(10);
            MongoUrl url = new(uri);
            return new MongoClient(settings).GetDatabase(string.IsNullOrEmpty(url.DatabaseName) ? "STAP" : url.DatabaseName);
        });

        public static IMongoDatabase Db => LazyDb.Value;
    }
}
