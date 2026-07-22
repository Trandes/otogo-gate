using System;
using System.IO;

namespace ControleAcessoQR.Services
{
    public class BackupService
    {
        private readonly string pastaDados;
        private readonly string pastaBackup;

        public BackupService()
        {
            pastaDados = @"C:\OtogoGate\Data";
            pastaBackup = @"C:\OtogoGate\Backup";

            if (!Directory.Exists(pastaBackup))
            {
                Directory.CreateDirectory(pastaBackup);
            }
        }

        public void CriarBackup()
        {
            string dataHora = DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss");

            string pessoasOrigem = Path.Combine(pastaDados, "pessoas.json");
            string historicoOrigem = Path.Combine(pastaDados, "historico.json");

            string pessoasDestino = Path.Combine(
                pastaBackup,
                $"pessoas_backup_{dataHora}.json");

            string historicoDestino = Path.Combine(
                pastaBackup,
                $"historico_backup_{dataHora}.json");

            if (File.Exists(pessoasOrigem))
            {
                File.Copy(pessoasOrigem, pessoasDestino, true);
            }

            if (File.Exists(historicoOrigem))
            {
                File.Copy(historicoOrigem, historicoDestino, true);
            }
        }
    }
}