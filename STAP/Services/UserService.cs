using MongoDB.Driver;
using STAP.Modelos;
using System.Security.Cryptography;
using System.Text;

namespace STAP.Services
{
    public class UserService
    {
        private readonly IMongoCollection<User> _users;

        public UserService()
        {
            var client = new MongoClient("mongodb+srv://sunlightDB:y519AW1S2eiVAMsq@stap.afuxida.mongodb.net/STAP?retryWrites=true&w=majority&appName=STAP");
            var db = client.GetDatabase("STAP");
            _users = db.GetCollection<User>("Users");
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToHexString(bytes);
            }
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


        public async Task<User> LoginAsync(string nome, string password)
        {
            string hash = HashPassword(password);

            return await _users.Find(u => u.Nome == nome && u.PasswordHash == hash)
                               .FirstOrDefaultAsync();
        }
    }
}
