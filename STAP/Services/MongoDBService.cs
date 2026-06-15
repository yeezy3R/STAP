using MongoDB.Driver;
using STAP.Modelos;

namespace STAP.Services
{
    public class MongoDBService
    {
        private readonly IMongoCollection<Ad> _ads;

        public MongoDBService()
        {
            var client = new MongoClient("mongodb+srv://sunlightDB:y519AW1S2eiVAMsq@stap.afuxida.mongodb.net/STAP");
            var db = client.GetDatabase("STAP");
            _ads = db.GetCollection<Ad>("Ads");
        }

        public async Task CreateAdAsync(Ad ad)
        {
            await _ads.InsertOneAsync(ad);
        }
    }
}
