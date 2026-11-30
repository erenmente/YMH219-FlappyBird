namespace FlappyBird.Models;

/// <summary>
/// Tek bir boru (üst veya alt). Konumu ve yüksekliği PipePair tarafından ayarlanır.
/// </summary>
public class Pipe : GameObject
{
    private const float CapHeight = 22;
    private const float CapOverhang = 4;

    /// <summary>Üst boru mu? (Başlık kısmı üst boruda altta, alt boruda üstte çizilir.)</summary>
    public bool IsTop { get; }

    public Pipe(float width, bool isTop)
        : base(0, 0, width, 0)
    {
        IsTop = isTop;
    }

    public void SetPosition(float x, float y, float height)
    {
        X = x;
        Y = y;
        Height = height;
    }

    public void MoveBy(float dx)
    {
        X += dx;
    }

    public override void Draw(Graphics g)
    {
        if (Height <= 0)
        {
            return;
        }

        // Gövde
        g.FillRectangle(Brushes.ForestGreen, X, Y, Width, Height);
        g.DrawRectangle(Pens.DarkGreen, X, Y, Width, Height);

        // Boşluğa bakan uçtaki geniş başlık
        float capY = IsTop ? Y + Height - CapHeight : Y;
        g.FillRectangle(Brushes.LimeGreen, X - CapOverhang, capY, Width + 2 * CapOverhang, CapHeight);
        g.DrawRectangle(Pens.DarkGreen, X - CapOverhang, capY, Width + 2 * CapOverhang, CapHeight);
    }
}
