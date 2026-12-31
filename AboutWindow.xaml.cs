using System.Diagnostics;
using System.Reflection;
using System.Windows;
using System.Windows.Navigation;

namespace Relogio;

public partial class AboutWindow : Window
{
    public AboutWindow()
    {
        InitializeComponent();
        Versao.Text = $"Versão {Assembly.GetExecutingAssembly().GetName().Version?.ToString(3)}";
    }

    private void AbrirLigacao(object sender, RequestNavigateEventArgs e)
    {
        Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true });
        e.Handled = true;
    }
}
