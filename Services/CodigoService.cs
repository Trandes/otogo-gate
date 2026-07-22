namespace ControleAcessoQR.Services
{
    public class CodigoService
    {
        public string GerarCodigoAleatorio(int tamanho = 8)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            Random random = new Random();

            return new string(Enumerable.Repeat(chars, tamanho)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }
    }
}