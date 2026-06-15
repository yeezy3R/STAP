using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.Collections.Generic;

namespace STAP.Modelos
{
    public class Ad
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string Titulo { get; set; }
        public string Categoria { get; set; }
        public string Descricao { get; set; }
        public string Localidade { get; set; }
        public List<string> Imagens { get; set; }
        public string NomeAnunciante { get; set; }
        public string Email { get; set; }
        public string Telefone { get; set; }
        public string TipoAnuncio { get; set; }
        public string UserId { get; set; }
    }
}
