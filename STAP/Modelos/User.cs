using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.Collections.Generic;

namespace STAP.Modelos
{
    [BsonIgnoreExtraElements]
    public class User
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = "";

        public string Nome { get; set; } = "";
        public string PasswordHash { get; set; } = "";

        [BsonIgnoreIfNull]
        public string? NomeCompleto { get; set; }

        [BsonIgnoreIfNull]
        public string? Email { get; set; }

        [BsonIgnoreIfNull]
        public string? Telefone { get; set; }

        [BsonIgnoreIfNull]
        public string? Localidade { get; set; }

        [BsonIgnoreIfNull]
        public string? Bio { get; set; }

        /// <summary>Ids dos anúncios guardados como favoritos.</summary>
        public List<string> Favoritos { get; set; } = new();

        [BsonIgnore]
        public DateTime MembroDesde =>
            ObjectId.TryParse(Id, out ObjectId oid) ? oid.CreationTime.ToLocalTime() : DateTime.Now;

        [BsonIgnore]
        public string NomeVisivel => string.IsNullOrWhiteSpace(NomeCompleto) ? Nome : NomeCompleto!;

        [BsonIgnore]
        public string Iniciais
        {
            get
            {
                string[] partes = NomeVisivel.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (partes.Length == 0)
                {
                    return "?";
                }

                string iniciais = partes.Length == 1
                    ? partes[0][..Math.Min(2, partes[0].Length)]
                    : $"{partes[0][0]}{partes[^1][0]}";
                return iniciais.ToUpperInvariant();
            }
        }
    }
}
