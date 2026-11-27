using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace STAP.Services
{
    /// <summary>
    /// As imagens dos anúncios são guardadas na base de dados como JPEG em base64,
    /// para aparecerem em qualquer computador (antes era guardado só o caminho local).
    /// </summary>
    internal static class ImageHelper
    {
        public const int MaxLado = 1280;
        public const int MiniaturaLargura = 400;
        public const int MiniaturaAltura = 260;

        public static string FicheiroParaBase64(string caminho)
        {
            using Image original = CarregarSemBloquear(caminho);
            using Bitmap reduzida = Redimensionar(original, MaxLado);
            return ParaBase64(reduzida, 82L);
        }

        public static string CriarMiniatura(string base64)
        {
            using Image? imagem = DeBase64(base64);
            if (imagem == null)
            {
                return "";
            }

            using Bitmap thumb = Recortar(imagem, MiniaturaLargura, MiniaturaAltura);
            return ParaBase64(thumb, 75L);
        }

        /// <summary>Aceita base64 ou, para anúncios antigos, um caminho de ficheiro.</summary>
        public static Image? Carregar(string? valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
            {
                return null;
            }

            try
            {
                if (valor.Length < 400 && File.Exists(valor))
                {
                    return CarregarSemBloquear(valor);
                }
            }
            catch
            {
                return null;
            }

            return DeBase64(valor);
        }

        public static Image? DeBase64(string base64)
        {
            try
            {
                byte[] bytes = Convert.FromBase64String(base64);
                using MemoryStream ms = new(bytes);
                using Image tmp = Image.FromStream(ms);
                return new Bitmap(tmp);
            }
            catch
            {
                return null;
            }
        }

        public static Bitmap Recortar(Image imagem, int largura, int altura)
        {
            Bitmap destino = new(largura, altura);
            using Graphics g = Graphics.FromImage(destino);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.SmoothingMode = SmoothingMode.HighQuality;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            float escala = Math.Max((float)largura / imagem.Width, (float)altura / imagem.Height);
            float w = imagem.Width * escala;
            float h = imagem.Height * escala;
            g.DrawImage(imagem, (largura - w) / 2F, (altura - h) / 2F, w, h);
            return destino;
        }

        private static Image CarregarSemBloquear(string caminho)
        {
            // Image.FromFile mantém o ficheiro bloqueado; assim não.
            byte[] bytes = File.ReadAllBytes(caminho);
            using MemoryStream ms = new(bytes);
            using Image tmp = Image.FromStream(ms);
            Bitmap copia = new(tmp);
            CorrigirOrientacao(tmp, copia);
            return copia;
        }

        private static void CorrigirOrientacao(Image origem, Image destino)
        {
            const int orientationId = 0x0112;
            if (!origem.PropertyIdList.Contains(orientationId))
            {
                return;
            }

            int orientacao = origem.GetPropertyItem(orientationId)?.Value?[0] ?? 1;
            RotateFlipType rot = orientacao switch
            {
                3 => RotateFlipType.Rotate180FlipNone,
                6 => RotateFlipType.Rotate90FlipNone,
                8 => RotateFlipType.Rotate270FlipNone,
                _ => RotateFlipType.RotateNoneFlipNone
            };
            if (rot != RotateFlipType.RotateNoneFlipNone)
            {
                destino.RotateFlip(rot);
            }
        }

        private static Bitmap Redimensionar(Image imagem, int maxLado)
        {
            float escala = Math.Min(1F, (float)maxLado / Math.Max(imagem.Width, imagem.Height));
            int w = Math.Max(1, (int)(imagem.Width * escala));
            int h = Math.Max(1, (int)(imagem.Height * escala));
            Bitmap destino = new(w, h);
            using Graphics g = Graphics.FromImage(destino);
            g.Clear(Color.White);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.DrawImage(imagem, 0, 0, w, h);
            return destino;
        }

        private static string ParaBase64(Image imagem, long qualidade)
        {
            ImageCodecInfo jpeg = ImageCodecInfo.GetImageEncoders().First(c => c.FormatID == ImageFormat.Jpeg.Guid);
            using EncoderParameters parametros = new(1);
            parametros.Param[0] = new EncoderParameter(Encoder.Quality, qualidade);
            using MemoryStream ms = new();
            imagem.Save(ms, jpeg, parametros);
            return Convert.ToBase64String(ms.ToArray());
        }
    }
}
