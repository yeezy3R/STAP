using MongoDB.Driver;
using STAP.Modelos;
using System.Security.Cryptography;
using System.Text;

namespace STAP.Services
{
    public class UserService
    {
        private readonly IMongoCollection<User> _users = Database.Db.GetCollection<User>("Users");

        private const int Iteracoes = 100_000;

        // Formato novo: pbkdf2$iterações$salt$hash (com sal aleatório por utilizador)
        private static string HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iteracoes, HashAlgorithmName.SHA256, 32);
            return $"pbkdf2${Iteracoes}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
        }

        // Formato antigo (SHA-256 sem sal), mantido só para converter contas existentes
        private static string LegacyHash(string password)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes);
        }

        private static bool Verificar(string password, string guardado, out bool precisaAtualizar)
        {
            precisaAtualizar = false;
            if (string.IsNullOrEmpty(guardado))
            {
                return false;
            }

            if (guardado.StartsWith("pbkdf2$", StringComparison.Ordinal))
            {
                string[] partes = guardado.Split('$');
                if (partes.Length != 4 || !int.TryParse(partes[1], out int iter))
                {
                    return false;
                }

                byte[] salt = Convert.FromBase64String(partes[2]);
                byte[] esperado = Convert.FromBase64String(partes[3]);
                byte[] atual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iter, HashAlgorithmName.SHA256, esperado.Length);
                return CryptographicOperations.FixedTimeEquals(atual, esperado);
            }

            bool ok = string.Equals(LegacyHash(password), guardado, StringComparison.OrdinalIgnoreCase);
            precisaAtualizar = ok;
            return ok;
        }

        public async Task<bool> RegisterAsync(string nome, string password)
        {
            var existe = await _users.Find(u => u.Nome == nome).FirstOrDefaultAsync();
            if (existe != null)
                return false;

            User user = new User
            {
                Nome = nome,
                PasswordHash = HashPassword(password)
            };

            await _users.InsertOneAsync(user);
            return true;
        }

        public async Task<User?> LoginAsync(string nome, string password)
        {
            User? user = await _users.Find(u => u.Nome == nome).FirstOrDefaultAsync();
            if (user == null || !Verificar(password, user.PasswordHash, out bool precisaAtualizar))
            {
                return null;
            }

            if (precisaAtualizar)
            {
                // Converte silenciosamente a password antiga para o formato seguro
                user.PasswordHash = HashPassword(password);
                await _users.UpdateOneAsync(u => u.Id == user.Id, Builders<User>.Update.Set(u => u.PasswordHash, user.PasswordHash));
            }

            return user;
        }

        public async Task<User?> GetByIdAsync(string id)
        {
            return await _users.Find(u => u.Id == id).FirstOrDefaultAsync();
        }

        public async Task AtualizarPerfilAsync(User user)
        {
            var update = Builders<User>.Update
                .Set(u => u.NomeCompleto, Vazio(user.NomeCompleto))
                .Set(u => u.Email, Vazio(user.Email))
                .Set(u => u.Telefone, Vazio(user.Telefone))
                .Set(u => u.Localidade, Vazio(user.Localidade))
                .Set(u => u.Bio, Vazio(user.Bio));
            await _users.UpdateOneAsync(u => u.Id == user.Id, update);
        }

        public async Task<bool> MudarPasswordAsync(string userId, string atual, string nova)
        {
            User? user = await GetByIdAsync(userId);
            if (user == null || !Verificar(atual, user.PasswordHash, out _))
            {
                return false;
            }

            await _users.UpdateOneAsync(u => u.Id == userId, Builders<User>.Update.Set(u => u.PasswordHash, HashPassword(nova)));
            return true;
        }

        /// <summary>Adiciona ou remove um anúncio dos favoritos.</summary>
        public async Task DefinirFavoritoAsync(string userId, string adId, bool favorito)
        {
            UpdateDefinition<User> update = favorito
                ? Builders<User>.Update.AddToSet(u => u.Favoritos, adId)
                : Builders<User>.Update.Pull(u => u.Favoritos, adId);
            await _users.UpdateOneAsync(u => u.Id == userId, update);
        }

        private static string? Vazio(string? valor) => string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
    }
}
