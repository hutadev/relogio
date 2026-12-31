using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Relogio;

public partial class SettingsWindow : Window
{
    private static readonly string[] Paleta =
        ["#FFFFFF", "#000000", "#9CA3AF", "#EF4444", "#F59E0B", "#22C55E", "#06B6D4", "#3B82F6", "#8B5CF6", "#EC4899"];

    private readonly Action<Settings> _previsualizar;
    private bool _aCarregar = true;

    public Settings Config { get; private set; }
    public bool Guardado { get; private set; }

    public SettingsWindow(Settings config, Action<Settings> previsualizar)
    {
        InitializeComponent();
        Config = config;
        _previsualizar = previsualizar;
        CriarPaleta(CoresTexto, CorTexto);
        CriarPaleta(CoresFundo, CorFundo, true);
        Rolagem.MaxHeight = SystemParameters.WorkArea.Height - 60;
        Preencher();
        Arranque.IsChecked = Settings.IniciaComWindows;

        CorTexto.TextChanged += (_, _) => Ler();
        CorFundo.TextChanged += (_, _) => Ler();
        foreach (var barra in new[] { Opacidade, TamanhoHora, TamanhoData })
            barra.ValueChanged += (_, _) => Ler();
        foreach (var caixa in new[] { Segundos, Sombra, SempreVisivel, Bloqueado })
            caixa.Click += (_, _) => Ler();
    }

    private void CriarPaleta(Panel painel, TextBox destino, bool fundo = false)
    {
        foreach (var cor in Paleta)
        {
            var botao = new Button
            {
                Width = 26,
                Height = 26,
                Padding = new Thickness(0),
                Margin = new Thickness(0, 0, 6, 0),
                Background = new SolidColorBrush(MainWindow.Cor(cor, Colors.White)),
                ToolTip = cor
            };
            botao.Click += (_, _) =>
            {
                destino.Text = cor;
                if (fundo && Opacidade.Value == 0) Opacidade.Value = 50;
            };
            painel.Children.Add(botao);
        }
    }

    private void Preencher()
    {
        _aCarregar = true;
        CorTexto.Text = Config.CorTexto;
        CorFundo.Text = Config.CorFundo;
        Opacidade.Value = Config.OpacidadeFundo;
        TamanhoHora.Value = Config.TamanhoHora;
        TamanhoData.Value = Config.TamanhoData;
        Segundos.IsChecked = Config.MostrarSegundos;
        Sombra.IsChecked = Config.Sombra;
        SempreVisivel.IsChecked = Config.SempreVisivel;
        Bloqueado.IsChecked = Config.Bloqueado;
        _aCarregar = false;
        MostrarValores();
    }

    private void Ler()
    {
        if (_aCarregar) return;
        Config.CorTexto = CorTexto.Text;
        Config.CorFundo = CorFundo.Text;
        Config.OpacidadeFundo = Opacidade.Value;
        Config.TamanhoHora = TamanhoHora.Value;
        Config.TamanhoData = TamanhoData.Value;
        Config.MostrarSegundos = Segundos.IsChecked == true;
        Config.Sombra = Sombra.IsChecked == true;
        Config.SempreVisivel = SempreVisivel.IsChecked == true;
        Config.Bloqueado = Bloqueado.IsChecked == true;
        MostrarValores();
        _previsualizar(Config);
    }

    private void MostrarValores()
    {
        ValorOpacidade.Text = $"{Opacidade.Value:0}%";
        ValorHora.Text = $"{TamanhoHora.Value:0}";
        ValorData.Text = $"{TamanhoData.Value:0}";
    }

    private void Repor(object sender, RoutedEventArgs e)
    {
        Config = new Settings();
        Preencher();
        _previsualizar(Config);
    }

    private void Confirmar(object sender, RoutedEventArgs e)
    {
        Settings.IniciaComWindows = Arranque.IsChecked == true;
        Guardado = true;
        Close();
    }

    private void AbrirSobre(object sender, RoutedEventArgs e) => new AboutWindow { Owner = this }.ShowDialog();

    private void Cancelar(object sender, RoutedEventArgs e) => Close();
}
