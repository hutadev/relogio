<a id="readme-top"></a>

<div align="center">

# Relógio de Ambiente de Trabalho

**Relógio digital transparente e personalizável para Windows.**

[![Gerar EXE](../../actions/workflows/build.yml/badge.svg)](../../actions/workflows/build.yml)
![Windows](https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4?style=flat-square)
![.NET](https://img.shields.io/badge/.NET-10-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-WPF-239120?style=flat-square)

[Descarregar](../../releases) · [Reportar erro](../../issues) · [Pedir funcionalidade](../../issues)

</div>

---

<details>
<summary><strong>Índice</strong></summary>

- [Sobre o projecto](#sobre-o-projecto)
- [Funcionalidades](#funcionalidades)
- [Tecnologias](#tecnologias)
- [Instalação](#instalação)
- [Utilização](#utilização)
- [Configuração](#configuração)
- [Desenvolvimento](#desenvolvimento)
- [Estrutura do projecto](#estrutura-do-projecto)
- [Resolução de problemas](#resolução-de-problemas)
- [Como contribuir](#como-contribuir)
- [Licença](#licença)

</details>

---

## Sobre o projecto

Aplicação leve que apresenta a hora e a data directamente no ambiente de trabalho, com tipografia sem serifa de grande dimensão e fundo transparente. A aparência é ajustada numa janela de configurações com pré-visualização imediata.

## Funcionalidades

| Funcionalidade | Descrição |
| :--- | :--- |
| Hora e data | Formatos `HH:mm:ss` e `dd/MM/aaaa` |
| Transparência | Fundo transparente por omissão, com opacidade ajustável |
| Cores | Cor do texto e do fundo personalizáveis |
| Dimensões | Tamanho da hora e da data ajustável em separado |
| Legibilidade | Sombra opcional no texto |
| Posicionamento | Arrastamento livre, bloqueio e memorização da posição |
| Sobreposição | Opção de manter o relógio sobre as outras janelas |
| Arranque | Início automático com o Windows |
| Instância única | Impede a abertura de vários relógios em simultâneo |

## Tecnologias

| Tecnologia | Finalidade |
| :--- | :--- |
| C# | Linguagem de programação |
| WPF | Interface gráfica |
| .NET 10 | Plataforma de execução |
| GitHub Actions | Geração e publicação do executável |

## Instalação

### Requisitos

- Windows 10 ou 11 de 64 bits
- O executável não requer a instalação do .NET

### Passos

1. Aceda à página de [Releases](../../releases) e descarregue o ficheiro `Relogio.exe`.
2. Coloque o ficheiro numa pasta definitiva, por exemplo `Documentos\Relogio`.
3. Execute o ficheiro com um duplo clique.

Caso ainda não exista uma versão publicada, aceda a [Actions](../../actions), seleccione a execução mais recente concluída com sucesso e descarregue **Relogio-windows-x64** na secção **Artifacts**. É necessário ter sessão iniciada no GitHub.

> [!NOTE]
> O programa não possui assinatura digital, pelo que o Windows SmartScreen pode apresentar um aviso. Se confia na origem do ficheiro, seleccione **Mais informações** e depois **Executar mesmo assim**.

## Utilização

| Acção | Procedimento |
| :--- | :--- |
| Mover o relógio | Arrastar com o botão esquerdo do rato |
| Abrir as configurações | Duplo clique sobre o relógio |
| Abrir o menu | Clique com o botão direito |
| Encerrar o programa | Botão direito e **Sair** |

Na janela de configurações:

| Botão | Efeito |
| :--- | :--- |
| **Guardar** | Aplica e memoriza as alterações |
| **Cancelar** | Descarta as alterações |
| **Repor** | Restaura os valores de aparência e comportamento |

## Configuração

| Opção | Valores | Por omissão |
| :--- | :--- | :--- |
| Cor do texto | Paleta ou código hexadecimal | `#FFFFFF` |
| Cor do fundo | Paleta ou código hexadecimal | `#000000` |
| Opacidade do fundo | 0% a 100% | 0% |
| Tamanho da hora | 32 a 220 | 96 |
| Tamanho da data | 12 a 90 | 32 |
| Sombra no texto | Activada ou desactivada | Activada |
| Manter sobre as outras janelas | Activada ou desactivada | Desactivada |
| Bloquear posição | Activada ou desactivada | Desactivada |
| Iniciar com o Windows | Activada ou desactivada | Desactivada |

As preferências são guardadas em:

```
%APPDATA%\RelogioDesktop\config.json
```

> [!IMPORTANT]
> Se mover o executável para outra pasta, desactive a opção **Iniciar com o Windows**, guarde, volte a activá-la e guarde novamente.

### Desinstalação

1. Desactive a opção **Iniciar com o Windows** e seleccione **Guardar**.
2. Encerre o programa.
3. Elimine o ficheiro `Relogio.exe` e a pasta `%APPDATA%\RelogioDesktop`.

## Desenvolvimento

### Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Git](https://git-scm.com/)

### Executar localmente

```bash
git clone https://github.com/UTILIZADOR/REPOSITORIO.git
cd REPOSITORIO
dotnet run
```

### Gerar o executável

```bash
dotnet publish Relogio.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish
```

### Publicar uma versão

```bash
git tag v1.0.0
git push origin v1.0.0
```

O envio da etiqueta inicia o fluxo do GitHub Actions, que cria a versão e anexa o ficheiro `Relogio.exe`.

## Estrutura do projecto

```
.
├── .github/
│   └── workflows/
│       └── build.yml
├── App.xaml
├── App.xaml.cs
├── MainWindow.xaml
├── MainWindow.xaml.cs
├── SettingsWindow.xaml
├── SettingsWindow.xaml.cs
├── Settings.cs
├── Relogio.csproj
├── .gitignore
└── README.md
```

## Resolução de problemas

| Problema | Solução |
| :--- | :--- |
| O programa não abre uma segunda vez | Já se encontra em execução |
| Não é possível mover o relógio | Desactive a opção **Bloquear posição** |
| O texto tem pouca legibilidade | Altere a cor ou aumente a opacidade do fundo |
| A cor introduzida não é aplicada | Utilize o formato `#RRGGBB` |

## Como contribuir

As contribuições são bem-vindas.

1. Faça um *fork* do projecto.
2. Crie um ramo: `git checkout -b funcionalidade/nome`
3. Registe as alterações: `git commit -m "Acrescenta nome"`
4. Envie o ramo: `git push origin funcionalidade/nome`
5. Abra uma *Pull Request* com a descrição da alteração.

Para reportar um erro, abra uma [issue](../../issues) com a versão do Windows, os passos para reproduzir o problema e, se possível, uma captura de ecrã.

## Licença

Este projecto ainda não tem uma licença definida.

<p align="right"><a href="#readme-top">Voltar ao topo</a></p>
