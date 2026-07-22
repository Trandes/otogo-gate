namespace ControleAcessoQR.Models
{
    public class Pessoa
    {
        public string NomeCompleto { get; set; } = "";
        public string CodigoEstudante { get; set; } = "";
        public string CodigoUnico { get; set; } = "";
        public string Status { get; set; } = "Fora";
        public DateTime UltimaAtualizacao { get; set; } = DateTime.Now;
    }
}