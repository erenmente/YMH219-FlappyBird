namespace FlappyBird.Models;

/// <summary>
/// Oyuncunun kontrol ettiği kuş. Yer çekimi ile aşağı düşer, Flap() ile yukarı zıplar.
/// </summary>
public class Bird : GameObject
{
    private const float BirdWidth = 34;
    private const float BirdHeight = 26;

    private readonly float _startX;
    private readonly float _startY;

    /// <summary>Dikey hız (piksel/adım). Negatif = yukarı, pozitif = aşağı.</summary>
    public float VelocityY { get; private set; }

    public Bird(float startX, float startY)
        : base(startX, startY, BirdWidth, BirdHeight)
    {
        _startX = startX;
        _startY = startY;
    }

    /// <summary>Kuşun kenarlarına çarpınca haksız "Game Over" olmaması için çarpışma alanı biraz küçültülür.</summary>
    public override RectangleF HitBox => new(X + 3, Y + 3, Width - 6, Height - 6);

    /// <summary>Kuşu yukarı doğru zıplatır.</summary>
    public void Flap(float strength)
    {
        VelocityY = -strength;
    }

    /// <summary>
    /// Her oyun adımında çağrılır: hız yer çekimi kadar artar, konum hız kadar değişir.
    /// </summary>
    public void ApplyGravity(float gravity, float maxFallSpeed)
    {
        VelocityY = Math.Min(VelocityY + gravity, maxFallSpeed);
        Y += VelocityY;

        // Ekranın üstünden çıkmasın
        if (Y < 0)
        {
            Y = 0;
            VelocityY = 0;
        }
    }

    /// <summary>Kuşu başlangıç konumuna ve hızına döndürür (yeni oyun için).</summary>
    public void Reset()
    {
        X = _startX;
        Y = _startY;
        VelocityY = 0;
    }

    public override void Draw(Graphics g)
    {
        // Gövde
        g.FillEllipse(Brushes.Gold, X, Y, Width, Height);
        g.DrawEllipse(Pens.DarkOrange, X, Y, Width, Height);

        // Kanat: yükselirken yukarıda, düşerken aşağıda çizilir
        float wingY = VelocityY < 0 ? Y + 3 : Y + Height / 2;
        g.FillEllipse(Brushes.Orange, X + 4, wingY, 15, 9);

        // Göz
        g.FillEllipse(Brushes.White, X + Width - 14, Y + 4, 10, 10);
        g.FillEllipse(Brushes.Black, X + Width - 9, Y + 7, 4, 4);

        // Gaga
        PointF[] beak =
        {
            new(X + Width - 3, Y + 12),
            new(X + Width + 8, Y + 15),
            new(X + Width - 3, Y + 19)
        };
        g.FillPolygon(Brushes.OrangeRed, beak);
    }
}
