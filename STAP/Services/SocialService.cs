using MongoDB.Driver;
using STAP.Modelos;

namespace STAP.Services
{
    /// <summary>Mensagens entre utilizadores (conversas por anúncio).</summary>
    public class MensagensService
    {
        private readonly IMongoCollection<Conversa> _conversas = Database.Db.GetCollection<Conversa>("Conversas");
        private readonly IMongoCollection<Mensagem> _mensagens = Database.Db.GetCollection<Mensagem>("Mensagens");

        /// <summary>Devolve a conversa entre o interessado e o dono do anúncio, criando-a se não existir.</summary>
        public async Task<Conversa> ObterOuCriarAsync(Ad ad, User comprador)
        {
            string id = Conversa.CriarId(ad.Id, comprador.Id);
            var update = Builders<Conversa>.Update
                .SetOnInsert(c => c.AdId, ad.Id)
                .SetOnInsert(c => c.CompradorId, comprador.Id)
                .SetOnInsert(c => c.VendedorId, ad.UserId)
                .SetOnInsert(c => c.UltimaMensagem, "")
                .SetOnInsert(c => c.UltimaData, DateTime.UtcNow)
                .SetOnInsert(c => c.NaoLidasComprador, 0)
                .SetOnInsert(c => c.NaoLidasVendedor, 0)
                .Set(c => c.AdTitulo, ad.Titulo)
                .Set(c => c.CompradorNome, comprador.NomeVisivel)
                .Set(c => c.VendedorNome, string.IsNullOrWhiteSpace(ad.NomeAnunciante) ? "Anunciante" : ad.NomeAnunciante);

            return await _conversas.FindOneAndUpdateAsync<Conversa>(c => c.Id == id, update,
                new FindOneAndUpdateOptions<Conversa> { IsUpsert = true, ReturnDocument = ReturnDocument.After });
        }

        public async Task<Conversa?> ObterAsync(string conversaId)
        {
            return await _conversas.Find(c => c.Id == conversaId).FirstOrDefaultAsync();
        }

        public async Task<List<Conversa>> ListarConversasAsync(string userId)
        {
            return await _conversas.Find(c => c.CompradorId == userId || c.VendedorId == userId)
                .SortByDescending(c => c.UltimaData)
                .Limit(100)
                .ToListAsync();
        }

        public async Task<List<Mensagem>> ListarMensagensAsync(string conversaId, DateTime? depoisDe = null)
        {
            var f = Builders<Mensagem>.Filter.Eq(m => m.ConversaId, conversaId);
            if (depoisDe.HasValue)
            {
                f &= Builders<Mensagem>.Filter.Gt(m => m.Data, depoisDe.Value);
            }

            return await _mensagens.Find(f).SortBy(m => m.Data).Limit(500).ToListAsync();
        }

        public async Task<Mensagem> EnviarAsync(Conversa conversa, string autorId, string texto, string tipo = Mensagem.TipoTexto)
        {
            Mensagem msg = new() { Id = null!, ConversaId = conversa.Id, AutorId = autorId, Texto = texto.Trim(), Tipo = tipo, Data = DateTime.UtcNow };
            await _mensagens.InsertOneAsync(msg);

            bool autorEComprador = autorId == conversa.CompradorId;
            var update = Builders<Conversa>.Update
                .Set(c => c.UltimaMensagem, msg.Texto.Length > 120 ? msg.Texto[..120] + "…" : msg.Texto)
                .Set(c => c.UltimaData, msg.Data);
            update = autorEComprador
                ? update.Inc(c => c.NaoLidasVendedor, 1).Set(c => c.NaoLidasComprador, 0)
                : update.Inc(c => c.NaoLidasComprador, 1).Set(c => c.NaoLidasVendedor, 0);
            await _conversas.UpdateOneAsync(c => c.Id == conversa.Id, update);
            return msg;
        }

        public async Task MarcarLidaAsync(Conversa conversa, string userId)
        {
            UpdateDefinition<Conversa> update = userId == conversa.CompradorId
                ? Builders<Conversa>.Update.Set(c => c.NaoLidasComprador, 0)
                : Builders<Conversa>.Update.Set(c => c.NaoLidasVendedor, 0);
            await _conversas.UpdateOneAsync(c => c.Id == conversa.Id, update);
        }

        public async Task<int> ContarNaoLidasAsync(string userId)
        {
            List<Conversa> lista = await _conversas
                .Find(c => (c.CompradorId == userId && c.NaoLidasComprador > 0) || (c.VendedorId == userId && c.NaoLidasVendedor > 0))
                .ToListAsync();
            return lista.Sum(c => c.NaoLidasPara(userId));
        }

        /// <summary>True se os dois utilizadores já trocaram mensagens sobre algum anúncio.</summary>
        public async Task<bool> ExisteConversaEntreAsync(string a, string b)
        {
            long n = await _conversas.CountDocumentsAsync(c =>
                ((c.CompradorId == a && c.VendedorId == b) || (c.CompradorId == b && c.VendedorId == a)) && c.UltimaMensagem != "");
            return n > 0;
        }
    }

    /// <summary>Propostas de troca (um anúncio meu em troca de um anúncio de outra pessoa).</summary>
    public class PropostasService
    {
        private readonly IMongoCollection<Proposta> _propostas = Database.Db.GetCollection<Proposta>("Propostas");

        public async Task CriarAsync(Proposta proposta)
        {
            proposta.Id = null!;
            proposta.Data = DateTime.UtcNow;
            proposta.Estado = Proposta.Pendente;
            await _propostas.InsertOneAsync(proposta);
        }

        public async Task<bool> ExistePendenteAsync(string deId, string adAlvoId, string adOferecidoId)
        {
            long n = await _propostas.CountDocumentsAsync(p =>
                p.DeId == deId && p.AdAlvoId == adAlvoId && p.AdOferecidoId == adOferecidoId && p.Estado == Proposta.Pendente);
            return n > 0;
        }

        public async Task<List<Proposta>> ListarAsync(string userId)
        {
            return await _propostas.Find(p => p.ParaId == userId || p.DeId == userId)
                .SortByDescending(p => p.Data)
                .Limit(100)
                .ToListAsync();
        }

        public async Task<long> ContarPendentesRecebidasAsync(string userId)
        {
            return await _propostas.CountDocumentsAsync(p => p.ParaId == userId && p.Estado == Proposta.Pendente);
        }

        /// <summary>Muda o estado. Só o destinatário pode aceitar/recusar e só o autor pode cancelar.</summary>
        public async Task<bool> DefinirEstadoAsync(string propostaId, string userId, string estado)
        {
            var f = Builders<Proposta>.Filter;
            FilterDefinition<Proposta> filtro = f.Eq(p => p.Id, propostaId) & f.Eq(p => p.Estado, Proposta.Pendente)
                & (estado == Proposta.Cancelada ? f.Eq(p => p.DeId, userId) : f.Eq(p => p.ParaId, userId));
            UpdateResult r = await _propostas.UpdateOneAsync(filtro, Builders<Proposta>.Update.Set(p => p.Estado, estado));
            return r.ModifiedCount > 0;
        }

        public async Task<bool> ExisteAceiteEntreAsync(string a, string b)
        {
            long n = await _propostas.CountDocumentsAsync(p =>
                ((p.DeId == a && p.ParaId == b) || (p.DeId == b && p.ParaId == a)) && p.Estado == Proposta.Aceite);
            return n > 0;
        }
    }

    /// <summary>Avaliações (1 a 5 estrelas) dos vendedores.</summary>
    public class AvaliacoesService
    {
        private readonly IMongoCollection<Avaliacao> _avaliacoes = Database.Db.GetCollection<Avaliacao>("Avaliacoes");

        public async Task GuardarAsync(Avaliacao a)
        {
            a.Id = a.VendedorId + "_" + a.AutorId;
            a.Data = DateTime.UtcNow;
            a.Estrelas = Math.Clamp(a.Estrelas, 1, 5);
            await _avaliacoes.ReplaceOneAsync(x => x.Id == a.Id, a, new ReplaceOptions { IsUpsert = true });
        }

        public async Task<Avaliacao?> ObterAsync(string vendedorId, string autorId)
        {
            string id = vendedorId + "_" + autorId;
            return await _avaliacoes.Find(x => x.Id == id).FirstOrDefaultAsync();
        }

        public async Task<List<Avaliacao>> ListarAsync(string vendedorId)
        {
            return await _avaliacoes.Find(x => x.VendedorId == vendedorId).SortByDescending(x => x.Data).Limit(50).ToListAsync();
        }

        public async Task<ResumoAvaliacoes> ResumoAsync(string vendedorId)
        {
            List<Avaliacao> lista = await _avaliacoes.Find(x => x.VendedorId == vendedorId).ToListAsync();
            return lista.Count == 0 ? new ResumoAvaliacoes(0, 0) : new ResumoAvaliacoes(lista.Average(x => x.Estrelas), lista.Count);
        }

        /// <summary>Só pode avaliar quem já falou com o vendedor ou teve uma troca aceite.</summary>
        public static async Task<bool> PodeAvaliarAsync(string autorId, string vendedorId)
        {
            if (string.IsNullOrEmpty(autorId) || string.IsNullOrEmpty(vendedorId) || autorId == vendedorId)
            {
                return false;
            }

            return await new MensagensService().ExisteConversaEntreAsync(autorId, vendedorId)
                || await new PropostasService().ExisteAceiteEntreAsync(autorId, vendedorId);
        }
    }
}
