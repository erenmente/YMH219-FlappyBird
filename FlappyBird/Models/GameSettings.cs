namespace FlappyBird.Models;

/// <summary>
/// Oyunun ayarlanabilir sabitleri tek bir yerde toplanmıştır.
/// Oyunu kolaylaştırmak/zorlaştırmak için yalnızca bu değerleri değiştirmek yeterlidir.
/// </summary>
public static class GameSettings
{
    // Oyun dünyasının mantıksal boyutu (çizim, panelin gerçek boyutuna ölçeklenir)
    public const int WorldWidth = 420;
    public const int WorldHeight = 640;

    // Oyun döngüsü
    public const int TimerIntervalMs = 20;      // ~50 kare/saniye

    // Kuş fiziği
    public const float BirdStartX = 80;
    public const float Gravity = 0.5f;          // her adımda hıza eklenen değer
    public const float FlapStrength = 8f;       // zıplayınca verilen yukarı hız
    public const float MaxFallSpeed = 10f;

    // Engeller
    public const int PipeCount = 3;             // föy: en az iki engel
    public const int PipeWidth = 70;
    public const int PipeSpacing = 240;         // iki engel arası yatay mesafe
    public const int GapHeight = 160;           // kuşun geçeceği boşluk
    public const int MinPipeHeight = 50;

    // Zemin
    public const int GroundHeight = 70;

    // Hız ve seviye
    public const float StartSpeed = 3.5f;
    public const float SpeedIncrement = 0.5f;
    public const float MaxSpeed = 8f;
    public const int PointsPerLevel = 5;        // her 5 puanda bir seviye atlanır
}
