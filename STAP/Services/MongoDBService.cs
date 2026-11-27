using MongoDB.Bson;
using MongoDB.Driver;
using STAP.Modelos;
using System.Text.RegularExpressions;

namespace STAP.Services
{
    public class MongoDBService
    {
        private readonly IMongoCollection<Ad> _ads = Database.Db.GetCollection<Ad>("Ads");

        public async Task CreateAdAsync(Ad ad)
        {
            ad.CriadoEm ??= DateTime.UtcNow;
            await _ads.InsertOneAsync(ad);
        }

        public async Task UpdateAdAsync(Ad ad)
        {
            await _ads.ReplaceOneAsync(a => a.Id == ad.Id && a.UserId == ad.UserId, ad);
        }

        public async Task<bool> DeleteAdAsync(string id, string userId)
        {
            DeleteResult result = await _ads.DeleteOneAsync(a => a.Id == id && a.UserId == userId);
            return result.DeletedCount > 0;
        }

        public async Task<Ad?> GetAdAsync(string id)
        {
            return await _ads.Find(a => a.Id == id).FirstOrDefaultAsync();
        }

        /// <summary>Lista para cartões (sem as imagens grandes).</summary>
        public async Task<List<Ad>> SearchAdsAsync(string? texto, string? categoria, int limite = 60)
        {
            var (itens, _) = await PesquisarAsync(new FiltroAnuncios { Texto = texto, Categoria = categoria }, 0, limite);
            return itens;
        }

        /// <summary>Pesquisa com filtros, ordenação e paginação. Devolve a página e o total.</summary>
        public async Task<(List<Ad> Itens, long Total)> PesquisarAsync(FiltroAnuncios filtro, int saltar, int limite)
        {
            FilterDefinition<Ad> f = ConstruirFiltro(filtro);
            Task<long> total = _ads.CountDocumentsAsync(f);

            BsonDocument ordem = filtro.Ordem switch
            {
                OrdemAnuncios.MaisAntigos => new BsonDocument("_id", 1),
                OrdemAnuncios.PrecoAsc => new BsonDocument { { "_semPreco", 1 }, { "Preco", 1 }, { "_id", -1 } },
                OrdemAnuncios.PrecoDesc => new BsonDocument { { "_semPreco", 1 }, { "Preco", -1 }, { "_id", -1 } },
                _ => new BsonDocument("_id", -1)
            };

            // Anúncios sem preço ficam sempre no fim quando se ordena por preço
            BsonDocument semPreco = new("$addFields", new BsonDocument("_semPreco",
                new BsonDocument("$cond", new BsonArray { new BsonDocument("$eq", new BsonArray { new BsonDocument("$ifNull", new BsonArray { "$Preco", BsonNull.Value }), BsonNull.Value }), 1, 0 })));

            List<Ad> ads = await _ads.Aggregate()
                .Match(f)
                .Project<Ad>(Builders<Ad>.Projection.Exclude(a => a.Imagens))
                .AppendStage<Ad>(semPreco)
                .Sort(ordem)
                .Skip(Math.Max(0, saltar))
                .Limit(limite)
                .ToListAsync();

            await CompletarMiniaturasAsync(ads);
            return (ads, await total);
        }

        private static FilterDefinition<Ad> ConstruirFiltro(FiltroAnuncios filtro)
        {
            var f = Builders<Ad>.Filter;
            FilterDefinition<Ad> resultado = f.Empty;

            if (!string.IsNullOrWhiteSpace(filtro.Texto))
            {
                BsonRegularExpression regex = new(Regex.Escape(filtro.Texto.Trim()), "i");
                resultado &= f.Or(f.Regex(a => a.Titulo, regex), f.Regex(a => a.Descricao, regex), f.Regex(a => a.Localidade, regex));
            }

            if (!string.IsNullOrWhiteSpace(filtro.Categoria))
            {
                resultado &= f.In(a => a.Categoria, Categorias.Variantes(filtro.Categoria));
            }

            if (filtro.Tipo == Ad.TipoVenda)
            {
                resultado &= f.In(a => a.TipoAnuncio, new[] { Ad.TipoVenda, "Vender/Troca" });
            }
            else if (filtro.Tipo == Ad.TipoTroca)
            {
                resultado &= f.In(a => a.TipoAnuncio, new[] { Ad.TipoTroca, "Vender/Troca" });
            }

            if (filtro.PrecoMin.HasValue)
            {
                resultado &= f.Gte(a => a.Preco, filtro.PrecoMin.Value);
            }

            if (filtro.PrecoMax.HasValue)
            {
                resultado &= f.Lte(a => a.Preco, filtro.PrecoMax.Value);
            }

            if (!string.IsNullOrWhiteSpace(filtro.Localidade))
            {
                resultado &= f.Regex(a => a.Localidade, new BsonRegularExpression(Regex.Escape(filtro.Localidade.Trim()), "i"));
            }

            if (filtro.SoIds != null)
            {
                resultado &= f.In(a => a.Id, filtro.SoIds.Where(id => ObjectId.TryParse(id, out _)));
            }

            return resultado;
        }

        public async Task<List<Ad>> GetAdsByIdsAsync(IEnumerable<string> ids)
        {
            List<string> validos = ids.Where(id => ObjectId.TryParse(id, out _)).ToList();
            if (validos.Count == 0)
            {
                return new();
            }

            return await ListarAsync(Builders<Ad>.Filter.In(a => a.Id, validos), 200);
        }

        public async Task<List<Ad>> GetAdsByUserAsync(string userId)
        {
            return await ListarAsync(Builders<Ad>.Filter.Eq(a => a.UserId, userId), 200);
        }

        public async Task<long> CountByUserAsync(string userId)
        {
            return await _ads.CountDocumentsAsync(a => a.UserId == userId);
        }

        private async Task<List<Ad>> ListarAsync(FilterDefinition<Ad> filtro, int limite)
        {
            List<Ad> ads = await _ads.Find(filtro)
                .Sort(Builders<Ad>.Sort.Descending("_id"))
                .Limit(limite)
                .Project<Ad>(Builders<Ad>.Projection.Exclude(a => a.Imagens))
                .ToListAsync();

            await CompletarMiniaturasAsync(ads);
            return ads;
        }

        /// <summary>Anúncios antigos não têm miniatura: vai buscar só a primeira imagem deles.</summary>
        private async Task CompletarMiniaturasAsync(List<Ad> ads)
        {
            List<string> semMiniatura = ads.Where(a => string.IsNullOrEmpty(a.Miniatura)).Select(a => a.Id).ToList();
            if (semMiniatura.Count > 0)
            {
                List<Ad> primeiras = await _ads.Find(Builders<Ad>.Filter.In(a => a.Id, semMiniatura))
                    .Project<Ad>(Builders<Ad>.Projection.Include(a => a.Id).Slice(a => a.Imagens, 1))
                    .ToListAsync();
                foreach (Ad parcial in primeiras)
                {
                    Ad? alvo = ads.FirstOrDefault(a => a.Id == parcial.Id);
                    if (alvo != null)
                    {
                        alvo.Miniatura = parcial.Imagens?.FirstOrDefault();
                    }
                }
            }

            foreach (Ad ad in ads)
            {
                ad.Imagens ??= new();
            }
        }
    }

    public enum OrdemAnuncios { MaisRecentes, MaisAntigos, PrecoAsc, PrecoDesc }

    public sealed class FiltroAnuncios
    {
        public string? Texto { get; set; }
        public string? Categoria { get; set; }
        /// <summary>null = todos, ou Ad.TipoVenda / Ad.TipoTroca.</summary>
        public string? Tipo { get; set; }
        public decimal? PrecoMin { get; set; }
        public decimal? PrecoMax { get; set; }
        public string? Localidade { get; set; }
        /// <summary>Se definido, só estes anúncios (p. ex. favoritos).</summary>
        public IReadOnlyCollection<string>? SoIds { get; set; }
        public OrdemAnuncios Ordem { get; set; }

        public bool TemFiltros =>
            !string.IsNullOrWhiteSpace(Texto) || Categoria != null || Tipo != null || PrecoMin.HasValue
            || PrecoMax.HasValue || !string.IsNullOrWhiteSpace(Localidade) || SoIds != null;
    }

    internal static class Categorias
    {
        public static readonly string[] Todas = { "Tecnologia", "Materiais Escolares", "Roupa", "Objetos Diversificados" };

        /// <summary>Inclui grafias antigas guardadas na base de dados.</summary>
        public static string[] Variantes(string categoria) => categoria switch
        {
            "Materiais Escolares" => new[] { "Materiais Escolares", "Materias Escolares" },
            _ => new[] { categoria }
        };

        public static string Normalizar(string? categoria) =>
            categoria == "Materias Escolares" ? "Materiais Escolares" : categoria ?? "";
    }
}
