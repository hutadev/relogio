using System.IO;
using System.Text.Json;
using Microsoft.Win32;

namespace Relogio;

public class Settings
{
    public string CorTexto { get; set; } = "#FFFFFF";
    public string CorFundo { get; set; } = "#000000";
    public double OpacidadeFundo { get; set; } = 0;
    public double TamanhoHora { get; set; } = 96;
    public double TamanhoData { get; set; } = 32;
    public bool MostrarSegundos { get; set; } = true;
    public bool SempreVisivel { get; set; }
    public bool Bloqueado { get; set; }
    public bool Sombra { get; set; } = true;
    public double? Esquerda { get; set; }
    public double? Topo { get; set; }

    private const string ChaveArranque = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string NomeArranque = "RelogioDesktop";

    private static string Pasta => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "RelogioDesktop");
    private static string Ficheiro => Path.Combine(Pasta, "config.json");

    public static Settings Carregar()
    {
        try
        {
            return JsonSerializer.Deserialize<Settings>(File.ReadAllText(Ficheiro)) ?? new Settings();
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException)
        {
            return new Settings();
        }
    }

    public void Guardar()
    {
        try
        {
            Directory.CreateDirectory(Pasta);
            File.WriteAllText(Ficheiro, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
        }
    }

    public Settings Copiar() => (Settings)MemberwiseClone();

    public static bool IniciaComWindows
    {
        get
        {
            using var chave = Registry.CurrentUser.OpenSubKey(ChaveArranque);
            return chave?.GetValue(NomeArranque) != null;
        }
        set
        {
            using var chave = Registry.CurrentUser.CreateSubKey(ChaveArranque);
            if (value) chave.SetValue(NomeArranque, $"\"{Environment.ProcessPath}\"");
            else chave.DeleteValue(NomeArranque, false);
        }
    }
}
