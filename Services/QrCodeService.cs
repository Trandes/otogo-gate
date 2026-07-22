using QRCoder;
using System.IO;
using System.Windows.Media.Imaging;

namespace ControleAcessoQR.Services
{
    public class QrCodeService
    {
        public BitmapImage GerarQrCode(string texto)
        {
            QRCodeGenerator generator = new QRCodeGenerator();
            QRCodeData data = generator.CreateQrCode(texto, QRCodeGenerator.ECCLevel.Q);

            PngByteQRCode qrCode = new PngByteQRCode(data);
            byte[] qrCodeBytes = qrCode.GetGraphic(20);

            using MemoryStream ms = new MemoryStream(qrCodeBytes);

            BitmapImage image = new BitmapImage();
            image.BeginInit();
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.StreamSource = ms;
            image.EndInit();
            image.Freeze();

            return image;
        }
    }
}