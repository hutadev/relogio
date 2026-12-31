using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Threading;

namespace Relogio;

public partial class MainWindow : Window
{
    private const int IndiceDono = -8;

    private readonly DispatcherTimer _temporizador = new() { Interval = TimeSpan.FromMilliseconds(200) };
    private Settings _config = Settings.Carregar();
    private SettingsWindow? _janelaConfig;
    private bool _mostrarSegundos = true;

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr FindWindow(string classe, string? titulo);

    [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")]
    private static extern IntPtr SetWindowLongPtr(IntPtr janela, int indice, IntPtr valor);

    public MainWindow()
    {
        InitializeComponent();
        _temporizador.Tick += (_, _) => Atualizar();
        _temporizador.Start();
        Atualizar();
        SourceInitialized += (_, _) => Aplicar(_config);
        Loaded += (_, _) => Posicionar();
        Closing += (_, _) => GuardarPosicao();
    }

    private void Atualizar()
    {
        var agora = DateTime.Now;
        Hora.Text = agora.ToString(_mostrarSegundos ? "HH:mm:ss" : "HH:mm", CultureInfo.InvariantCulture);
        Data.Text = agora.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
    }

    public void Aplicar(Settings config)
    {
        _mostrarSegundos = config.MostrarSegundos;
        Atualizar();

        var texto = new SolidColorBrush(Cor(config.CorTexto, Colors.White));
        Hora.Foreground = texto;
        Data.Foreground = texto;
        Hora.FontSize = config.TamanhoHora;
        Data.FontSize = config.TamanhoData;

        var fundo = Cor(config.CorFundo, Colors.Black);
        fundo.A = (byte)Math.Clamp(config.OpacidadeFundo * 2.55, 1, 255);
        Fundo.Background = new SolidColorBrush(fundo);

        Conteudo.Effect = config.Sombra
            ? new DropShadowEffect { BlurRadius = 8, ShadowDepth = 1, Opacity = 0.6, Color = Colors.Black }
            : null;

        Topmost = config.SempreVisivel;
        var janela = new WindowInteropHelper(this).Handle;
        if (janela != IntPtr.Zero)
            SetWindowLongPtr(janela, IndiceDono, config.SempreVisivel ? IntPtr.Zero : FindWindow("Progman", null));
    }

    public static Color Cor(string valor, Color alternativa)
    {
        try
        {
            return (Color)ColorConverter.ConvertFromString(valor);
        }
        catch (Exception e) when (e is FormatException or NotSupportedException or NullReferenceException)
        {
            return alternativa;
        }
    }

    private void Posicionar()
    {
        var area = SystemParameters.WorkArea;
        var esquerda = _config.Esquerda ?? area.Right - ActualWidth - 40;
        var topo = _config.Topo ?? area.Top + 40;
        var minX = SystemParameters.VirtualScreenLeft;
        var minY = SystemParameters.VirtualScreenTop;
        var maxX = minX + SystemParameters.VirtualScreenWidth - 80;
        var maxY = minY + SystemParameters.VirtualScreenHeight - 80;
        Left = Math.Clamp(esquerda, minX, maxX);
        Top = Math.Clamp(topo, minY, maxY);
    }

    private void GuardarPosicao()
    {
        _config.Esquerda = Left;
        _config.Topo = Top;
        _config.Guardar();
    }

    private void Arrastar(object sender, MouseButtonEventArgs e)
    {
        if (e.ClickCount == 2)
        {
            AbrirConfiguracoes(sender, e);
            return;
        }
        if (_config.Bloqueado || e.ButtonState != MouseButtonState.Pressed) return;
        DragMove();
        GuardarPosicao();
    }

    private void AbrirConfiguracoes(object sender, RoutedEventArgs e)
    {
        if (_janelaConfig != null)
        {
            _janelaConfig.Activate();
            return;
        }

        _janelaConfig = new SettingsWindow(_config.Copiar(), Aplicar);
        _janelaConfig.Closed += (_, _) =>
        {
            if (_janelaConfig.Guardado)
            {
                var novo = _janelaConfig.Config;
                novo.Esquerda = Left;
                novo.Topo = Top;
                _config = novo;
                _config.Guardar();
            }
            Aplicar(_config);
            _janelaConfig = null;
        };
        _janelaConfig.Show();
        _janelaConfig.Activate();
    }

    private void AbrirSobre(object sender, RoutedEventArgs e) => new AboutWindow().ShowDialog();

    private void Sair(object sender, RoutedEventArgs e) => Application.Current.Shutdown();
}
