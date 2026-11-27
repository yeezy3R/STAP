# STAP

**STAP** é uma aplicação de secretária (Windows) para a comunidade escolar **comprar, vender e trocar** objetos usados: tecnologia, materiais escolares, roupa e outros. Os anúncios, as contas, as mensagens e as avaliações ficam guardados no **MongoDB Atlas**.

O visual usa preto (tinta) e dourado, a fonte Segoe UI e cantos arredondados, e tem também **modo escuro**.

---

## Funcionalidades

**Explorar anúncios (não é preciso conta)**
- Pesquisa em tempo real: a lista atualiza enquanto escreves.
- Filtros por categoria, tipo (venda ou troca), preço mínimo e máximo e localidade.
- Ordenação por mais recentes, mais antigos, preço mais baixo ou preço mais alto.
- Paginação com o botão "Carregar mais anúncios" (24 de cada vez) e contador de resultados.
- Página de detalhes com galeria de fotos, descrição, contactos (com botão de copiar) e a avaliação do vendedor.

**Com conta**
- Registo e login, com as palavras-passe guardadas com PBKDF2-SHA256 (sal aleatório e 100 000 iterações).
- Publicar, editar e eliminar anúncios, com até 4 fotos (arrastar e largar). As fotos são comprimidas e é gerada uma miniatura para as listas.
- Preço: obrigatório na **venda** e opcional na **troca** (como "valor estimado").
- **Favoritos**: guardas anúncios e podes filtrar a página principal só por eles.
- **Mensagens**: conversa com o vendedor de cada anúncio. As mensagens novas chegam de 4 em 4 segundos e as não lidas aparecem como contador no ícone.
- **ropostas de troca**: ofereces um anúncio teu em troca de outro. A outra pessoa aceita ou recusa no Perfil.
- **Avaliações**: de 1 a 5 estrelas, com comentário. Só pode avaliar quem já falou com o vendedor ou fez uma troca aceite com ele.
- **Perfil**, com os separadores Anúncios, Favoritos, Propostas, Dados pessoais e Segurança (mudar a palavra-passe).
- **Modo escuro**: o botão da lua no topo da página principal. A escolha fica guardada.

### Atalhos de teclado (página principal)

| Atalho | Ação |
|---|---|
| `Ctrl+F` | Ir para a pesquisa |
| `Ctrl+N` | Novo anúncio |
| `Ctrl+M` | Mensagens |
| `F5` | Atualizar a lista |
| `Esc` | Limpar a pesquisa |
| `Enter` | Pesquisar ou enviar (nos formulários) |

---

## Tecnologias

- C# com **.NET 9** e **Windows Forms** (`net9.0-windows`)
- **MongoDB.Driver 3.9** e MongoDB Atlas
- Controlos visuais próprios (`Controles/StapControls.cs`), que aparecem também no **designer do Visual Studio**

## Requisitos

- Windows 10 ou 11
- [Visual Studio 2022](https://visualstudio.microsoft.com/) (versão 17.12 ou superior), com a carga de trabalho **"Desenvolvimento para desktop com .NET"**, ou então o [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- Uma base de dados MongoDB, por exemplo um cluster gratuito no [MongoDB Atlas](https://www.mongodb.com/atlas)
- Ligação à internet

---

## Configuração

A palavra-passe da base de dados **não está no código**. A aplicação procura a connection string por esta ordem:

1. A variável de ambiente `STAP_MONGO_URI`
2. O ficheiro `appsettings.json` ao lado do `STAP.exe` (é copiado automaticamente a partir de `STAP/appsettings.json`)
3. O ficheiro `%AppData%\STAP\appsettings.json`

### Passos

1. Copia `STAP/appsettings.example.json` para `STAP/appsettings.json`.
2. Põe lá a tua connection string:

   ```json
   {
     "MongoUri": "mongodb+srv://UTILIZADOR:PALAVRA-PASSE@servidor.mongodb.net/STAP?retryWrites=true&w=majority"
   }
   ```

3. No MongoDB Atlas, em **Network Access**, autoriza o teu IP (ou `0.0.0.0/0` só para testes).

> O `appsettings.json` está no `.gitignore`. **Nunca o envies para o Git.** Se uma palavra-passe já foi publicada, muda-a no Atlas (Database Access) e atualiza o ficheiro.

Se faltar a configuração, a aplicação mostra uma mensagem a explicar o que fazer e fecha.

### Base de dados

A base de dados chama-se `STAP` (ou o nome que vier na connection string). As coleções são criadas automaticamente na primeira utilização:

| Coleção | Conteúdo |
|---|---|
| `Users` | Contas (nome, hash da palavra-passe, dados de perfil, favoritos) |
| `Ads` | Anúncios (fotos em JPEG base64, miniatura, preço, tipo) |
| `Conversas` | Uma conversa por anúncio e interessado (id `{AdId}_{CompradorId}`) |
| `Mensagens` | Mensagens de cada conversa |
| `Propostas` | Propostas de troca (Pendente, Aceite, Recusada ou Cancelada) |
| `Avaliacoes` | Avaliações dos vendedores (id `{VendedorId}_{AutorId}`) |

---

## Como executar

**No Visual Studio**
1. Abre o `STAP.sln`.
2. Confirma que o `STAP/appsettings.json` existe (ver Configuração).
3. Carrega em **F5**.

**Na linha de comandos**
```bash
dotnet build STAP.sln -c Release
dotnet run --project STAP
```

### Problema conhecido: Smart App Control

Se aparecer `FileLoadException ... 0x800711C7` ao abrir a app ou o designer, é o **Smart App Control** do Windows a bloquear o `STAP.dll`, porque é compilado por ti e não está assinado. Para resolver, vai a **Segurança do Windows → Controlo de aplicações e browser → Smart App Control → Desligado**. Atenção: depois de desligado, só volta a ligar se reinstalares o Windows.

---

## Estrutura do projeto

```
STAP/
├── Program.cs                 # Arranque: verifica a configuração e carrega o tema
├── AppTheme.cs                # Cores (claro/escuro), fontes, ícones e desenho vetorial
├── Navegacao.cs               # Abrir ecrãs, login, favoritos e mensagens de erro
├── Controles/
│   └── StapControls.cs        # Botões, campos, cartões, estrelas, balões de chat…
├── Modelos/
│   ├── Ad.cs                  # Anúncio
│   ├── User.cs                # Utilizador
│   └── Social.cs              # Conversa, Mensagem, Proposta, Avaliacao
├── Services/
│   ├── Configuracao.cs        # Lê o appsettings.json e as preferências locais
│   ├── Database.cs            # Ligação ao MongoDB
│   ├── MongoDBService.cs      # Anúncios: pesquisa, filtros, ordenação, paginação
│   ├── UserService.cs         # Contas, palavras-passe e favoritos
│   ├── SocialService.cs       # Mensagens, propostas e avaliações
│   ├── ImageHelper.cs         # Compressão de fotos e miniaturas
│   └── Sessao.cs              # Utilizador com sessão iniciada
├── MainPage.cs                # Página principal (pesquisa e filtros)
├── Login.cs / Registro.cs     # Entrar e criar conta
├── Anunciar.cs                # Primeiro passo para anunciar
├── CriaProduto.cs             # Criar ou editar um anúncio
├── DetalhesAnuncio.cs         # Ver um anúncio
├── Perfil.cs                  # O meu perfil
├── Mensagens.cs               # Chat
├── PropostaTroca.cs           # Escolher o anúncio a oferecer numa troca
├── Avaliar.cs                 # Avaliar um vendedor
├── appsettings.example.json   # Modelo de configuração (sem segredos)
└── appsettings.json           # A tua configuração (NÃO vai para o Git)
```

Cada ecrã tem um ficheiro `*.Designer.cs`. Os controlos `Stap*` desenham-se sozinhos, por isso o aspeto final aparece também na pré-visualização do designer.

### Dados guardados no computador

Ficam em `%AppData%\STAP\`:
- `ultimo_utilizador.txt`: o último nome de utilizador, para preencher o login
- `tema.txt`: a escolha de tema (`claro` ou `escuro`)

---

## Notas para quem desenvolve

- Cores novas devem vir dos tokens do `AppTheme` (por exemplo `AppTheme.Muted` ou `AppTheme.Danger`) e não de `Color.FromArgb(...)`. Assim funcionam no modo escuro.
- Nos controlos `Stap*`, cada propriedade pública editável precisa de `[DefaultValue]` ou de `ShouldSerializeX()`. Sem isso, o analisador do designer (WFO1000) dá erro de compilação.
- O projeto ainda inclui os pacotes `Guna.UI2.WinForms`, `Supabase` e `System.Data.OleDb`, que o código atual não usa e podem ser removidos.
