using System.Text.Json;
using System.IO;
using ControleAcessoQR.Models;

namespace ControleAcessoQR.Services
{
    public class JsonService
    {
        private readonly string pastaDados;
        private readonly string caminhoArquivo;

        public JsonService()
        {
            pastaDados = @"C:\OtogoGate\Data";

            if (!Directory.Exists(pastaDados))
            {
                Directory.CreateDirectory(pastaDados);
            }

            caminhoArquivo = Path.Combine(pastaDados, "pessoas.json");
        }

        public List<Pessoa> Carregar()
        {
            if (!File.Exists(caminhoArquivo))
                return new List<Pessoa>();

            string json = File.ReadAllText(caminhoArquivo);
            return JsonSerializer.Deserialize<List<Pessoa>>(json) ?? new List<Pessoa>();
        }

        public void Salvar(List<Pessoa> pessoas)
        {
            string json = JsonSerializer.Serialize(pessoas, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(caminhoArquivo, json);
        }
    }
}