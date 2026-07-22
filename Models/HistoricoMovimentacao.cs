using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControleAcesso1QR.Models
{
    internal class HistoricoMovimentacao
    {
    }
    namespace ControleAcessoQR.Models
    {
        public class HistoricoMovimentacao
        {
            public string NomeCompleto { get; set; }

            public string CodigoEstudante { get; set; }

            public string Acao { get; set; }

            public DateTime DataHora { get; set; }

            public string DataHoraFormatada
            {
                get
                {
                    return DataHora.ToString("dd/MM/yyyy HH:mm:ss");
                }
            }
        }
    }
}
