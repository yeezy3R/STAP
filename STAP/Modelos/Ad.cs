using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.Collections.Generic;

namespace STAP.Modelos
{
    [BsonIgnoreExtraElements]
    public class Ad
    {
        public const string TipoTroca = "Troca";
        public const string TipoVenda = "Venda";

        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = "";

        public string Titulo { get; set; } = "";
        public string Categoria { get; set; } = "";
        public string Descricao { get; set; } = "";
        public string Localidade { get; set; } = "";

        /// <summary>Imagens em JPEG base64 (anúncios antigos podem ter caminhos locais).</summary>
        public List<string> Imagens { get; set; } = new();

        /// <summary>Miniatura pequena da primeira imagem, usada nas listas.</summary>
        [BsonIgnoreIfNull]
        public string? Miniatura { get; set; }

        public string NomeAnunciante { get; set; } = "";
        public string Email { get; set; } = "";
        public string Telefone { get; set; } = "";
        public string TipoAnuncio { get; set; } = "";

        /// <summary>Preço (venda) ou valor estimado (troca). Opcional na troca.</summary>
        [BsonIgnoreIfNull]
        [BsonRepresentation(BsonType.Decimal128)]
        public decimal? Preco { get; set; }

        public string UserId { get; set; } = "";

        [BsonIgnoreIfNull]
        public DateTime? CriadoEm { get; set; }

        [BsonIgnore]
        public DateTime DataPublicacao =>
            CriadoEm ?? (ObjectId.TryParse(Id, out ObjectId oid) ? oid.CreationTime : DateTime.UtcNow);

        [BsonIgnore]
        public bool EVenda => TipoAnuncio == TipoVenda;

        [BsonIgnore]
        public bool ETroca => TipoAnuncio == TipoTroca || TipoAnuncio == "Vender/Troca";

        [BsonIgnore]
        public string PrecoTexto => Preco.HasValue ? FormatarPreco(Preco.Value) : "";

        public static string FormatarPreco(decimal valor) =>
            valor.ToString(valor == Math.Floor(valor) ? "0" : "0.00", System.Globalization.CultureInfo.GetCultureInfo("pt-PT")) + " €";

        /// <summary>Texto curto para o selo do cartão: preço, "Troca" ou ambos.</summary>
        [BsonIgnore]
        public string Selo => TipoAnuncio switch
        {
            TipoVenda => Preco.HasValue ? PrecoTexto : "Venda",
            TipoTroca => Preco.HasValue ? "Troca · ~" + PrecoTexto : "Troca",
            _ => "Troca / Venda"
        };
    }
}
