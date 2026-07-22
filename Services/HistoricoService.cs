using System.IO;
using System.Text.Json;
using ControleAcessoQR.Models;

namespace ControleAcessoQR.Services
{
    public class HistoricoService
    {
        private readonly string pastaDados;
        private readonly string caminho;

        public HistoricoService()
        {
            pastaDados = @"C:\OtogoGate\Data";

            if (!Directory.Exists(pastaDados))
            {
                Directory.CreateDirectory(pastaDados);
            }

            caminho = Path.Combine(pastaDados, "historico.json");
        }

        public List<Movimentacao> Carregar()
        {
            if (!File.Exists(caminho))
                return new List<Movimentacao>();

            string json = File.ReadAllText(caminho);
            return JsonSerializer.Deserialize<List<Movimentacao>>(json) ?? new List<Movimentacao>();
        }

        public void Salvar(List<Movimentacao> movimentacoes)
        {
            string json = JsonSerializer.Serialize(movimentacoes, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(caminho, json);
        }

        public void Adicionar(Movimentacao movimentacao)
        {
            var lista = Carregar();
            lista.Add(movimentacao);
            Salvar(lista);
        }

    }
}