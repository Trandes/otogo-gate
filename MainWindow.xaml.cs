using AForge.Video;
using AForge.Video.DirectShow;
using ControleAcessoQR.Models;
using ControleAcessoQR.Services;
using Microsoft.Win32;
using System;
using System.Diagnostics;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using ZXing;
using ZXing.Windows.Compatibility;
using Bitmap = System.Drawing.Bitmap;
using System.Collections.Generic;


namespace ControleAcessoQR
{

    public partial class MainWindow : Window
    {
        private CodigoService codigoService = new CodigoService();
        private JsonService jsonService = new JsonService();
        private QrCodeService qrService = new QrCodeService();
        private HistoricoService historicoService = new HistoricoService();
        private BackupService backupService = new BackupService();

        private FilterInfoCollection videoDevices;
        private VideoCaptureDevice videoSource;
        private bool qrLidoRecentemente = false;
        private bool temaEscuro = true;

        private DateTime ultimaTentativaLeitura = DateTime.MinValue;
        private void btnAlternarTema_Click(object sender, RoutedEventArgs e)
        {
            temaEscuro = !temaEscuro;

            if (temaEscuro)
            {
                AplicarTemaEscuro();
            }
            else
            {
                AplicarTemaClaro();
            }
        }

        private async void PararCamera()
        {
            try
            {
                if (videoSource != null)
                {
                    if (videoSource.IsRunning)
                    {
                        videoSource.NewFrame -= VideoSource_NewFrame;
                        videoSource.SignalToStop();

                        await Task.Run(() =>
                        {
                            videoSource.WaitForStop();
                        });
                    }

                    videoSource = null;
                    imgCamera.Source = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao parar câmera: " + ex.Message);
            }
        }
        private void AplicarTemaNosCampos(bool escuro)
        {
            var fundoCampo = escuro
                ? new SolidColorBrush(Color.FromRgb(30, 30, 30))
                : new SolidColorBrush(Color.FromRgb(255, 255, 255));

            var textoCampo = escuro
                ? Brushes.White
                : Brushes.Black;

            var bordaCampo = escuro
                ? new SolidColorBrush(Color.FromRgb(60, 60, 60))
                : new SolidColorBrush(Color.FromRgb(210, 210, 210));

            TextBox[] campos =
            {
        txtNome,
        txtCodigoEstudante,
        txtLeituraQR
    };

            foreach (var campo in campos)
            {
                campo.Background = fundoCampo;
                campo.Foreground = textoCampo;
                campo.BorderBrush = bordaCampo;
            }

            lstPessoasDentro.Background = fundoCampo;
            lstPessoasDentro.Foreground = textoCampo;
            lstPessoasDentro.BorderBrush = bordaCampo;

            dgHistorico.Background = Brushes.White;
            dgHistorico.Foreground = Brushes.Black;

            dgPessoasCadastradas.Background = Brushes.White;
            dgPessoasCadastradas.Foreground = Brushes.Black;
        }

        private void AplicarTemaNosBotoes(bool escuro)
        {
            Button[] botoes =
            {
        btnAlternarTema,
        btnGerarQR,
        btnSalvarQR
    };

            foreach (var botao in EncontrarFilhos<Button>(gridPrincipal))
            {
                if (escuro)
                {
                    botao.Background = new SolidColorBrush(Color.FromRgb(30, 30, 30));
                    botao.Foreground = Brushes.White;
                    botao.BorderBrush = new SolidColorBrush(Color.FromRgb(60, 60, 60));
                }
                else
                {
                    botao.Background = Brushes.White;
                    botao.Foreground = Brushes.Black;
                    botao.BorderBrush = new SolidColorBrush(Color.FromRgb(220, 220, 220));
                }
            }
        }

        private void AplicarTemaEscuro()
        {
            janelaPrincipal.Background = new SolidColorBrush(Color.FromRgb(15, 15, 15));

            gridPrincipal.Background = new SolidColorBrush(Color.FromRgb(15, 15, 15));

            txtTitulo.Foreground = Brushes.White;
            txtSubtitulo.Foreground = Brushes.Gray;

            Border[] cards =
            {
        cardCadastro,
        cardQR,
        cardWebcam,
        cardHistorico,
        cardPessoas,
        cardFerramentas
    };

            foreach (var card in cards)
            {
                card.Background = new SolidColorBrush(Color.FromRgb(22, 22, 22));
                card.BorderBrush = new SolidColorBrush(Color.FromRgb(42, 42, 42));
            }

            btnAlternarTema.Content = "Tema claro";
            AplicarTemaNosCampos(true);
            AplicarTemaNosTextos(true);
            AplicarTemaNosBotoes(true);
        }

        private void AplicarTemaClaro()
        {
            janelaPrincipal.Background = new SolidColorBrush(Color.FromRgb(245, 245, 247));

            gridPrincipal.Background = new SolidColorBrush(Color.FromRgb(245, 245, 247));

            txtTitulo.Foreground = Brushes.Black;
            txtSubtitulo.Foreground = Brushes.Gray;

            Border[] cards =
            {
        cardCadastro,
        cardQR,
        cardWebcam,
        cardHistorico,
        cardPessoas,
        cardFerramentas
    };

            foreach (var card in cards)
            {
                card.Background = Brushes.White;
                card.BorderBrush = new SolidColorBrush(Color.FromRgb(220, 220, 220));
            }

            btnAlternarTema.Content = "Tema escuro";
            AplicarTemaNosCampos(false);
            AplicarTemaNosTextos(false);
            AplicarTemaNosBotoes(false);

        }

        private void AplicarTemaNosTextos(bool escuro)
        {
            Brush corTextoPrincipal = escuro ? Brushes.White : Brushes.Black;
            Brush corTextoSecundario = escuro ? Brushes.Gray : new SolidColorBrush(Color.FromRgb(90, 90, 90));

            foreach (var textBlock in EncontrarFilhos<TextBlock>(gridPrincipal))
            {
                if (textBlock.Name == "txtSubtitulo" ||
                    textBlock.Name == "lblCodigoGerado" ||
                    textBlock.Name == "txtStatusHora")
                {
                    textBlock.Foreground = corTextoSecundario;
                }
                else
                {
                    textBlock.Foreground = corTextoPrincipal;


                }
            }
        }

        private static IEnumerable<T> EncontrarFilhos<T>(DependencyObject parent) where T : DependencyObject
        {
            if (parent == null)
                yield break;

            int total = VisualTreeHelper.GetChildrenCount(parent);

            for (int i = 0; i < total; i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(parent, i);

                if (child is T tipo)
                    yield return tipo;

                foreach (T descendant in EncontrarFilhos<T>(child))
                    yield return descendant;
            }
        }       

        private void btnAbrirDados_Click(object sender, RoutedEventArgs e)
        {
            string pasta = @"C:\OtogoGate\Data";

            if (!Directory.Exists(pasta))
            {
                Directory.CreateDirectory(pasta);
            }

            Process.Start("explorer.exe", pasta);
        }

        private void btnAbrirBackup_Click(object sender, RoutedEventArgs e)
        {
            string pasta = @"C:\OtogoGate\Backup";

            if (!Directory.Exists(pasta))
            {
                Directory.CreateDirectory(pasta);
            }

            Process.Start("explorer.exe", pasta);
        }

        private void btnPararCamera_Click(object sender, RoutedEventArgs e)
        {
            PararCamera();
        }

        private async void MostrarStatus(string nome, string acao, bool sucesso)
        {
            panelStatus.Visibility = Visibility.Visible;

            txtStatusNome.Text = nome;
            txtStatusAcao.Text = acao;
            txtStatusHora.Text = DateTime.Now.ToString("HH:mm:ss");

            if (sucesso)
            {
                panelStatus.Background = new SolidColorBrush(Color.FromRgb(20, 60, 40));
                txtStatusAcao.Foreground = new SolidColorBrush(Color.FromRgb(0, 255, 136));
            }
            else
            {
                panelStatus.Background = new SolidColorBrush(Color.FromRgb(60, 20, 20));
                txtStatusAcao.Foreground = new SolidColorBrush(Color.FromRgb(255, 80, 80));
            }

            await Task.Delay(2000);

            panelStatus.Visibility = Visibility.Collapsed;
        }

        private void VideoSource_NewFrame(object sender, NewFrameEventArgs eventArgs)
        {
            try
            {
                Bitmap bitmap = (Bitmap)eventArgs.Frame.Clone();

                Dispatcher.BeginInvoke(new Action(() =>
                {
                    try
                    {
                        imgCamera.Source = BitmapToImageSource((Bitmap)bitmap.Clone());
                    }
                    catch
                    {
                    }
                    finally
                    {
                        bitmap.Dispose();
                    }
                }));
            }
            catch
            {
            }
        }


        private BitmapSource BitmapToImageSource(Bitmap bitmap)
        {
            IntPtr hBitmap = bitmap.GetHbitmap();

            try
            {
                return Imaging.CreateBitmapSourceFromHBitmap(
                    hBitmap,
                    IntPtr.Zero,
                    Int32Rect.Empty,
                    BitmapSizeOptions.FromEmptyOptions());
            }
            finally
            {
                DeleteObject(hBitmap);
                bitmap.Dispose();
            }
        }

        [DllImport("gdi32.dll")]
        public static extern bool DeleteObject(IntPtr hObject);

        protected override void OnClosed(EventArgs e)
        {
            try
            {
                if (videoSource != null)
                {
                    videoSource.NewFrame -= VideoSource_NewFrame;

                    if (videoSource.IsRunning)
                    {
                        videoSource.SignalToStop();
                    }

                    videoSource = null;
                }
            }
            catch
            {
            }

            base.OnClosed(e);
        }

        private void btnAtualizarHistorico_Click(object sender, RoutedEventArgs e)
        {
            AtualizarHistorico();
            MessageBox.Show("Histórico atualizado com sucesso.");

        }

        private void btnLimparHistorico_Click(object sender, RoutedEventArgs e)
        {
            var resultado = MessageBox.Show(
                "Tem certeza que deseja apagar todo o histórico?",
                "Confirmar limpeza",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (resultado == MessageBoxResult.Yes)
            {
                File.WriteAllText("historico.json", "[]");
                AtualizarHistorico();
                MessageBox.Show("Histórico apagado com sucesso.");
            }
        }
        private void btnIniciarCamera_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (videoDevices == null || videoDevices.Count == 0)
                {
                    MessageBox.Show("Nenhuma câmera encontrada.");
                    return;
                }

                if (cbCameras.SelectedIndex < 0)
                {
                    MessageBox.Show("Selecione uma câmera.");
                    return;
                }

                if (videoSource != null && videoSource.IsRunning)
                {
                    MessageBox.Show("A câmera já está ligada.");
                    return;
                }

                videoSource = new VideoCaptureDevice(videoDevices[cbCameras.SelectedIndex].MonikerString);
                videoSource.NewFrame += VideoSource_NewFrame;
                videoSource.Start();

                MostrarStatus("Sistema", "Câmera iniciada", true);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao iniciar câmera: " + ex.Message);
            }
        }
        private void btnSalvarQR_Click(object sender, RoutedEventArgs e)
        {
            if (imgQRCode.Source == null)
            {
                MessageBox.Show("Nenhum QR Code foi gerado ainda.");
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Imagem PNG|*.png",
                FileName = "QRCode.png"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    BitmapSource bitmapSource = (BitmapSource)imgQRCode.Source;

                    PngBitmapEncoder encoder = new PngBitmapEncoder();
                    encoder.Frames.Add(BitmapFrame.Create(bitmapSource));

                    using FileStream stream = new FileStream(saveFileDialog.FileName, FileMode.Create);
                    encoder.Save(stream);

                    MessageBox.Show("QR Code salvo com sucesso.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao salvar QR Code: " + ex.Message);
                }
            }
        }

        public MainWindow()
        {
            InitializeComponent();
            AtualizarListaPessoasDentro();
            AtualizarHistorico();
            

            videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);
            cbCameras.Items.Clear();

foreach (FilterInfo device in videoDevices)
{
    cbCameras.Items.Add(device.Name);
}

if (cbCameras.Items.Count > 0)
{
    cbCameras.SelectedIndex = 0;
}
        }

        private void AtualizarHistorico()
        {
            var historico = historicoService.Carregar()
                .OrderByDescending(h => h.DataHora)
                .ToList();

            dgHistorico.ItemsSource = null;
            dgHistorico.ItemsSource = historico;
        }
        private void btnExportarCsv_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var historico = historicoService.Carregar();

                if (historico.Count == 0)
                {
                    MessageBox.Show("Não há histórico para exportar.");
                    return;
                }

                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = "Arquivo CSV|*.csv",
                    FileName = "historico_acesso.csv"
                };

                if (saveFileDialog.ShowDialog() == true)
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("NomeCompleto,CodigoEstudante,CodigoUnico,Acao,DataHora");

                    foreach (var item in historico)
                    {
                        sb.AppendLine($"\"{item.NomeCompleto}\",\"{item.CodigoEstudante}\",\"{item.CodigoUnico}\",\"{item.Acao}\",\"{item.DataHora:yyyy-MM-dd HH:mm:ss}\"");
                    }

                    File.WriteAllText(saveFileDialog.FileName, sb.ToString(), Encoding.UTF8);

                    MessageBox.Show("Histórico exportado com sucesso.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao exportar histórico: " + ex.Message);
            }
        }
        private void btnLerQrImagem_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Imagens|*.png;*.jpg;*.jpeg;*.bmp"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    using Bitmap bitmap = new Bitmap(openFileDialog.FileName);

                    var reader = new BarcodeReader();
                    var result = reader.Decode(bitmap);

                    if (result != null)
                    {
                        txtLeituraQR.Text = result.Text;
                        MessageBox.Show("QR Code lido com sucesso.");
                    }
                    else
                    {
                        MessageBox.Show("Não foi possível ler o QR Code da imagem.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao ler imagem: " + ex.Message);
                }
            }
        }
        private void AtualizarListaPessoasDentro()
        {
            var pessoas = jsonService.Carregar();

            var pessoasDentro = pessoas
                .Where(p => p.Status == "Dentro")
                .Select(p => $"{p.NomeCompleto} - {p.CodigoEstudante}")
                .ToList();

            lstPessoasDentro.ItemsSource = null;
            lstPessoasDentro.ItemsSource = pessoasDentro;
        }

        private void btnGerarQR_Click(object sender, RoutedEventArgs e)
        {
            string nome = txtNome.Text.Trim();
            string codigoEstudante = txtCodigoEstudante.Text.Trim();

            if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(codigoEstudante))
            {
                MessageBox.Show("Preencha os campos.");
                return;
            }

            var pessoas = jsonService.Carregar();

            var existente = pessoas.FirstOrDefault(p => p.CodigoEstudante == codigoEstudante);

            if (existente != null)
            {
                string conteudoExistente = $"{existente.NomeCompleto}|{existente.CodigoEstudante}|{existente.CodigoUnico}";
                imgQRCode.Source = qrService.GerarQrCode(conteudoExistente);

                lblNomePessoa.Text = existente.NomeCompleto;
                lblCodigoGerado.Text = $"Código: {existente.CodigoUnico}";

                MessageBox.Show("Pessoa já cadastrada.");
                return;
            }

            string codigoUnico = codigoService.GerarCodigoAleatorio();

            Pessoa novaPessoa = new Pessoa
            {
                NomeCompleto = nome,
                CodigoEstudante = codigoEstudante,
                CodigoUnico = codigoUnico,
                Status = "Fora",
                UltimaAtualizacao = DateTime.Now
            };

            pessoas.Add(novaPessoa);
            jsonService.Salvar(pessoas);
            backupService.CriarBackup();

            string conteudoQr = $"{novaPessoa.NomeCompleto}|{novaPessoa.CodigoEstudante}|{novaPessoa.CodigoUnico}";
            imgQRCode.Source = qrService.GerarQrCode(conteudoQr);

            lblNomePessoa.Text = novaPessoa.NomeCompleto;
            lblCodigoGerado.Text = $"Código: {novaPessoa.CodigoUnico}";

            AtualizarListaPessoasDentro();

            MessageBox.Show("Cadastro realizado com sucesso.");
            txtNome.Text = "";
            txtCodigoEstudante.Text = "";
        }

        private void btnRegistrar_Click(object sender, RoutedEventArgs e)
        {
            string leitura = txtLeituraQR.Text.Trim();

            if (string.IsNullOrWhiteSpace(leitura))
            {
                MessageBox.Show("Digite ou escaneie o código.");
                return;
            }
            var partes = leitura.Split('|');

            if (partes.Length != 3)
            {
                MessageBox.Show("QR inválido.");
                return;
            }
            var pessoas = jsonService.Carregar();

            string nomeQr = partes[0];
            string codigoQr = partes[1];
            string codigoUnicoQr = partes[2];

            var pessoa = pessoas.FirstOrDefault(p =>
                p.CodigoEstudante == codigoQr &&
                p.CodigoUnico == codigoUnicoQr
            );


            if (pessoa == null)
            {
                MostrarStatus("Erro", "Pessoa não encontrada", false);
                return;
            }
            if (pessoa.NomeCompleto != nomeQr)
            {
                MessageBox.Show("QR inválido (dados inconsistentes).");
                return;
            }
            string acao;

            if (pessoa.Status == "Fora")
            {
                pessoa.Status = "Dentro";
                acao = "Entrada";
            }
            else
            {
                pessoa.Status = "Fora";
                acao = "Saída";
            }

            pessoa.UltimaAtualizacao = DateTime.Now;
            jsonService.Salvar(pessoas);

            MostrarStatus(
                pessoa.NomeCompleto,
                pessoa.Status == "Dentro" ? "Entrada registrada" : "Saída registrada",
                true
            );

            historicoService.Adicionar(new Movimentacao
            {
                NomeCompleto = pessoa.NomeCompleto,
                CodigoEstudante = pessoa.CodigoEstudante,
                CodigoUnico = pessoa.CodigoUnico,
                Acao = acao,
                DataHora = DateTime.Now
            });

            MostrarStatus(
    pessoa.NomeCompleto,
    pessoa.Status == "Dentro" ? "Entrada registrada" : "Saída registrada",
    true
);

            lblNomePessoa.Text = pessoa.NomeCompleto;
            lblCodigoGerado.Text = $"Status: {pessoa.Status} | {DateTime.Now:HH:mm:ss}";

            AtualizarListaPessoasDentro();
            txtLeituraQR.Text = "";
            AtualizarHistorico();


        }
        

    }

}