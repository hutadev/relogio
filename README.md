<a id="readme-top"></a>

<div align="center">

# Relógio HutaDev

**Relógio digital transparente e personalizável para Windows.**

[![Gerar EXE](https://github.com/hutadev/relogio/actions/workflows/build.yml/badge.svg)](https://github.com/hutadev/relogio/actions/workflows/build.yml)
![Windows](https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4?style=flat-square)
![.NET](https://img.shields.io/badge/.NET-10-512BD4?style=flat-square&logo=dotnet&logoColor=white)

[Descarregar](https://github.com/hutadev/relogio/releases) · [Reportar erro](https://github.com/hutadev/relogio/issues) · [Pedir funcionalidade](https://github.com/hutadev/relogio/issues)

</div>

---

<details>
<summary><strong>Índice</strong></summary>

- [Sobre o projecto](#sobre-o-projecto)
- [Funcionalidades](#funcionalidades)
- [Instalação](#instalação)
- [Utilização](#utilização)
- [Configuração](#configuração)
- [Desenvolvimento](#desenvolvimento)
- [Como contribuir](#como-contribuir)
- [Licença](#licença)

</details>

---

## Sobre o projecto

Aplicação desenvolvida pela **HutaDev** que apresenta a hora e a data no ambiente de trabalho, com tipografia sem serifa, fundo transparente e configuração com pré-visualização imediata.

## Funcionalidades

| Funcionalidade | Descrição |
| :--- | :--- |
| Hora | Com segundos (`HH:mm:ss`) ou sem segundos (`HH:mm`) |
| Data | Formato `dd/MM/aaaa` |
| Cores | Cor do texto e do fundo personalizáveis |
| Transparência | Opacidade do fundo ajustável |
| Dimensões | Hora até 500 e data até 500 |
| Posicionamento | Arrastamento, bloqueio e memorização da posição |
| Sistema | Manter sobre as outras janelas e iniciar com o Windows |
| Sobre | Versão, autoria e ligação ao repositório |

## Instalação

Requer Windows 10 ou 11 de 64 bits. Não é necessário instalar o .NET.

1. Descarregue o `Relogio.exe` em [Releases](https://github.com/hutadev/relogio/releases).
2. Coloque o ficheiro numa pasta definitiva.
3. Execute-o com um duplo clique.

> [!NOTE]
> O programa não possui assinatura digital. Se o Windows SmartScreen apresentar um aviso e confiar na origem do ficheiro, seleccione **Mais informações** e **Executar mesmo assim**.

## Utilização

| Acção | Procedimento |
| :--- | :--- |
| Mover | Arrastar com o botão esquerdo |
| Configurar | Duplo clique sobre o relógio |
| Menu | Clique com o botão direito |
| Informações | Menu e **Sobre** |
| Encerrar | Menu e **Sair** |

## Configuração

| Opção | Valores | Por omissão |
| :--- | :--- | :--- |
| Cor do texto | Paleta ou hexadecimal | `#FFFFFF` |
| Cor do fundo | Paleta ou hexadecimal | `#000000` |
| Opacidade do fundo | 0% a 100% | 0% |
| Tamanho da hora | 32 a 500 | 96 |
| Tamanho da data | 12 a 500 | 32 |
| Mostrar segundos | Sim ou não | Sim |
| Sombra no texto | Sim ou não | Sim |
| Manter sobre as outras janelas | Sim ou não | Não |
| Bloquear posição | Sim ou não | Não |
| Iniciar com o Windows | Sim ou não | Não |

As preferências são guardadas em `%APPDATA%\RelogioDesktop\config.json`.

> [!TIP]
> Os tamanhos muito grandes podem ultrapassar a largura do ecrã. Nesse caso, reduza o valor ou oculte os segundos.

## Desenvolvimento

Requer o [.NET 10 SDK](https://dotnet.microsoft.com/download) e o [Git](https://git-scm.com/).

```bash
git clone https://github.com/hutadev/relogio.git
cd relogio
dotnet run
```

Para publicar uma versão:

```bash
git tag v1.1.0
git push origin v1.1.0
```

## Como contribuir

1. Faça um *fork* do projecto.
2. Crie um ramo: `git checkout -b funcionalidade/nome`
3. Registe as alterações: `git commit -m "Acrescenta nome"`
4. Envie o ramo: `git push origin funcionalidade/nome`
5. Abra uma *Pull Request*.

## Licença

Este projecto ainda não tem uma licença definida.

<p align="right"><a href="#readme-top">Voltar ao topo</a></p>
