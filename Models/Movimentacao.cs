namespace ControleAcessoQR.Models
{
    public class Movimentacao
    {
        public string NomeCompleto { get; set; } = "";
        public string CodigoEstudante { get; set; } = "";
        public string CodigoUnico { get; set; } = "";
        public string Acao { get; set; } = "";
        public DateTime DataHora { get; set; } = DateTime.Now;
    }
}