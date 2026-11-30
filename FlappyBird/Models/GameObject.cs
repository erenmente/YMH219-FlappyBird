namespace FlappyBird.Models;

/// <summary>
/// Oyundaki tüm görsel nesnelerin (kuş, borular) ortak temel sınıfı.
/// Konum, boyut ve çarpışma kontrolü burada; her nesne kendini nasıl çizeceğine kendisi karar verir.
/// </summary>
public abstract class GameObject
{
    public float X { get; protected set; }
    public float Y { get; protected set; }
    public float Width { get; protected set; }
    public float Height { get; protected set; }

    protected GameObject(float x, float y, float width, float height)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
    }

    /// <summary>Nesnenin ekranda kapladığı dikdörtgen.</summary>
    public RectangleF Bounds => new(X, Y, Width, Height);

    /// <summary>
    /// Çarpışma kontrolünde kullanılan alan. Varsayılan olarak Bounds ile aynıdır;
    /// alt sınıflar (ör. Bird) bunu override ederek daha adil bir alan tanımlayabilir.
    /// </summary>
    public virtual RectangleF HitBox => Bounds;

    public bool IntersectsWith(GameObject other)
    {
        return HitBox.IntersectsWith(other.HitBox);
    }

    /// <summary>Her alt sınıf kendi çizimini yapmak zorundadır (soyut metot).</summary>
    public abstract void Draw(Graphics g);
}
