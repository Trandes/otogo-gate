# Otogo Gate

Sistema desktop de controle de acesso por QR Code, desenvolvido em C# com WPF e .NET 8.

O projeto permite cadastrar pessoas, gerar códigos QR individuais, registrar entradas e saídas, visualizar o histórico de movimentações e acompanhar quem está presente no local.

## Funcionalidades

- Cadastro de pessoas
- Geração de QR Code individual
- Leitura de QR Code por imagem
- Leitura de QR Code utilizando webcam
- Registro de entrada e saída
- Histórico de movimentações
- Visualização de pessoas presentes
- Persistência local em arquivos JSON
- Backup dos dados
- Alternância entre tema claro e escuro
- Interface desktop desenvolvida em WPF

## Tecnologias utilizadas

- C#
- .NET 8
- WPF
- XAML
- QRCoder
- ZXing
- AForge Video
- JSON
- Git
- GitHub

## Estrutura do projeto

```text
Assets/       Recursos visuais e ícones
Models/       Modelos de dados
Services/     Serviços e regras do sistema
App.xaml      Configuração da aplicação
MainWindow/   Interface principal e lógica da janela

## Demonstração

### Tela principal e Cadastro de pessoas

![tela-principal-cadastro e leitura QR Code](docs/tela-principal-cadastro e leitura QR Code.png)

### Leitura de QR Code via WebCam

![leitrua Qr por web cam](docs/leitrua Qr por web cam.png)

### Histórico de movimentações

![historico de movimentacoes](docs/historico de movimentacoes.png)

### Tema claro

![Tema claro](docs/tema-claro.png)

### Tema escuro

![Tema escuro](docs/tema-escuro.png)
