using STAP.Controles;
using STAP.Modelos;
using STAP.Services;

namespace STAP
{
    /// <summary>Fluxos partilhados entre ecrãs (login, perfil, abrir anúncio, anunciar).</summary>
    internal static class Navegacao
    {
        public static bool GarantirSessao(IWin32Window owner)
        {
            if (Sessao.Autenticado)
            {
                return true;
            }

            using Login login = new();
            return Mostrar(login, owner) == DialogResult.OK && Sessao.Autenticado;
        }

        public static void AbrirConta(IWin32Window owner)
        {
            if (!Sessao.Autenticado)
            {
                GarantirSessao(owner);
                return;
            }

            using Perfil perfil = new();
            Mostrar(perfil, owner);
        }

        /// <summary>Abre os detalhes. Devolve true se o anúncio foi editado ou eliminado.</summary>
        public static bool AbrirAnuncio(IWin32Window owner, string adId)
        {
            using DetalhesAnuncio detalhes = new(adId);
            Mostrar(detalhes, owner);
            return detalhes.Alterado;
        }

        public static void AbrirMensagens(IWin32Window owner, string? conversaId = null)
        {
            if (!GarantirSessao(owner))
            {
                return;
            }

            using Mensagens mensagens = new(conversaId);
            Mostrar(mensagens, owner);
        }

        /// <summary>
        /// Guarda ou retira um anúncio dos favoritos (pede login se preciso).
        /// Devolve o novo estado, ou null se não foi possível.
        /// </summary>
        public static async Task<bool?> AlternarFavoritoAsync(IWin32Window owner, string adId)
        {
            if (!GarantirSessao(owner))
            {
                return null;
            }

            User u = Sessao.Utilizador!;
            bool novo = !u.Favoritos.Contains(adId);
            try
            {
                await new UserService().DefinirFavoritoAsync(u.Id, adId, novo);
            }
            catch
            {
                Erro(owner, ErroLigacao);
                return null;
            }

            if (novo)
            {
                u.Favoritos.Add(adId);
            }
            else
            {
                u.Favoritos.Remove(adId);
            }
            Sessao.Atualizar(u);
            return novo;
        }

        public static (bool Publicado, string? Pesquisa) AbrirAnunciar(IWin32Window owner)
        {
            if (!GarantirSessao(owner))
            {
                return (false, null);
            }

            using Anunciar anunciar = new();
            Mostrar(anunciar, owner);
            return (anunciar.Publicado, anunciar.PesquisaPedida);
        }

        /// <summary>Mantém o botão redondo da conta atualizado (iniciais quando há sessão).</summary>
        public static void LigarAvatar(Form form, StapButton avatar)
        {
            ToolTip dica = new();
            void Atualizar()
            {
                avatar.AvatarText = Sessao.Utilizador?.Iniciais ?? "";
                dica.SetToolTip(avatar, Sessao.Autenticado ? "O meu perfil" : "Entrar ou criar conta");
            }

            Atualizar();
            Action handler = () =>
            {
                if (!form.IsDisposed)
                {
                    Atualizar();
                }
            };
            Sessao.Alterada += handler;
            form.FormClosed += (_, _) =>
            {
                Sessao.Alterada -= handler;
                dica.Dispose();
            };
        }

        /// <summary>
        /// Abre uma janela no lugar da atual: a janela de trás fica invisível enquanto a nova
        /// está aberta, por isso só se vê uma janela de cada vez. Ao fechar, a anterior
        /// reaparece no sítio onde estava a nova.
        /// </summary>
        public static DialogResult Mostrar(Form dialogo, IWin32Window owner)
        {
            AppTheme.Aplicar(dialogo);
            if (owner is not Form dono || dono.IsDisposed)
            {
                return dialogo.ShowDialog(owner);
            }

            dialogo.StartPosition = FormStartPosition.Manual;
            dialogo.Location = Centrar(dialogo.Size, dono.WindowState == FormWindowState.Normal ? dono.Bounds : Screen.FromControl(dono).WorkingArea);

            double opacidade = dono.Opacity;
            dialogo.Shown += (_, _) =>
            {
                if (!dono.IsDisposed)
                {
                    dono.Opacity = 0;
                }
            };

            try
            {
                return dialogo.ShowDialog(dono);
            }
            finally
            {
                if (!dono.IsDisposed)
                {
                    if (dono.WindowState == FormWindowState.Normal)
                    {
                        dono.Location = Centrar(dono.Size, dialogo.Bounds);
                    }
                    dono.Opacity = opacidade <= 0 ? 1 : opacidade;
                    dono.Activate();
                }
            }
        }

        private static Point Centrar(Size tamanho, Rectangle referencia)
        {
            Rectangle area = Screen.FromRectangle(referencia).WorkingArea;
            int x = referencia.Left + (referencia.Width - tamanho.Width) / 2;
            int y = referencia.Top + (referencia.Height - tamanho.Height) / 2;
            x = Math.Max(area.Left, Math.Min(x, area.Right - tamanho.Width));
            y = Math.Max(area.Top, Math.Min(y, area.Bottom - tamanho.Height));
            return new Point(x, y);
        }

        public static void Erro(IWin32Window owner, string mensagem)
        {
            MessageBox.Show(owner, mensagem, "STAP", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public const string ErroLigacao = "Não foi possível ligar ao servidor. Verifica a ligação à internet e tenta outra vez.";

        public static void LimparCartoes(Control contentor)
        {
            List<Control> antigos = contentor.Controls.Cast<Control>().ToList();
            contentor.Controls.Clear();
            foreach (Control c in antigos)
            {
                c.Dispose();
            }
        }
    }
}
