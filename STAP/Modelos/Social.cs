using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace STAP.Modelos
{
    /// <summary>Conversa entre um interessado e o dono de um anúncio (uma por anúncio e interessado).</summary>
    [BsonIgnoreExtraElements]
    public class Conversa
    {
        /// <summary>Id determinístico: {AdId}_{CompradorId}.</summary>
        [BsonId]
        public string Id { get; set; } = "";

        public string AdId { get; set; } = "";
        public string AdTitulo { get; set; } = "";
        public string CompradorId { get; set; } = "";
        public string CompradorNome { get; set; } = "";
        public string VendedorId { get; set; } = "";
        public string VendedorNome { get; set; } = "";
        public string UltimaMensagem { get; set; } = "";
        public DateTime UltimaData { get; set; } = DateTime.UtcNow;
        public int NaoLidasComprador { get; set; }
        public int NaoLidasVendedor { get; set; }

        public static string CriarId(string adId, string compradorId) => adId + "_" + compradorId;

        public string OutroId(string eu) => eu == CompradorId ? VendedorId : CompradorId;

        public string OutroNome(string eu) => eu == CompradorId ? VendedorNome : CompradorNome;

        public int NaoLidasPara(string eu) => eu == CompradorId ? NaoLidasComprador : NaoLidasVendedor;
    }

    [BsonIgnoreExtraElements]
    public class Mensagem
    {
        public const string TipoTexto = "texto";
        public const string TipoProposta = "proposta";
        public const string TipoSistema = "sistema";

        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = "";

        public string ConversaId { get; set; } = "";
        public string AutorId { get; set; } = "";
        public string Texto { get; set; } = "";
        public string Tipo { get; set; } = TipoTexto;
        public DateTime Data { get; set; } = DateTime.UtcNow;
    }

    [BsonIgnoreExtraElements]
    public class Proposta
    {
        public const string Pendente = "Pendente";
        public const string Aceite = "Aceite";
        public const string Recusada = "Recusada";
        public const string Cancelada = "Cancelada";

        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = "";

        public string AdAlvoId { get; set; } = "";
        public string AdAlvoTitulo { get; set; } = "";
        public string AdOferecidoId { get; set; } = "";
        public string AdOferecidoTitulo { get; set; } = "";
        public string DeId { get; set; } = "";
        public string DeNome { get; set; } = "";
        public string ParaId { get; set; } = "";
        public string ParaNome { get; set; } = "";
        public string Mensagem { get; set; } = "";
        public string Estado { get; set; } = Pendente;
        public DateTime Data { get; set; } = DateTime.UtcNow;
    }

    /// <summary>Avaliação de um vendedor (uma por autor e vendedor; pode ser atualizada).</summary>
    [BsonIgnoreExtraElements]
    public class Avaliacao
    {
        /// <summary>Id determinístico: {VendedorId}_{AutorId}.</summary>
        [BsonId]
        public string Id { get; set; } = "";

        public string VendedorId { get; set; } = "";
        public string AutorId { get; set; } = "";
        public string AutorNome { get; set; } = "";
        public int Estrelas { get; set; }
        public string Comentario { get; set; } = "";
        public DateTime Data { get; set; } = DateTime.UtcNow;
    }

    public readonly record struct ResumoAvaliacoes(double Media, int Total)
    {
        public string Texto => Total == 0
            ? "Sem avaliações"
            : $"{Media.ToString("0.0", System.Globalization.CultureInfo.GetCultureInfo("pt-PT"))} · {Total} avaliaç{(Total == 1 ? "ão" : "ões")}";
    }
}
