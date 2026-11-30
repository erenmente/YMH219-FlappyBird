namespace FlappyBird.Services;

/// <summary>
/// En yüksek skoru kullanıcının yerel uygulama verisi klasöründeki bir metin dosyasında saklar.
/// Konum: %LOCALAPPDATA%\YMH219-FlappyBird\highscore.txt
/// </summary>
public class HighScoreService
{
    private readonly string _filePath;

    public HighScoreService()
    {
        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "YMH219-FlappyBird");
        _filePath = Path.Combine(folder, "highscore.txt");
    }

    /// <summary>
    /// Kayıtlı en yüksek skoru okur. Dosya yoksa, bozuksa veya okunamıyorsa 0 döner;
    /// böylece dosya sorunu yüzünden oyun açılmamazlık etmez.
    /// </summary>
    public int Load()
    {
        try
        {
            if (!File.Exists(_filePath))
            {
                return 0;
            }

            string text = File.ReadAllText(_filePath).Trim();
            return int.TryParse(text, out int score) && score > 0 ? score : 0;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return 0;
        }
    }

    /// <summary>
    /// Skoru dosyaya yazar. Yazma hatasında istisna fırlatır; form kullanıcıya bildirir.
    /// </summary>
    public void Save(int score)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        File.WriteAllText(_filePath, score.ToString());
    }
}
