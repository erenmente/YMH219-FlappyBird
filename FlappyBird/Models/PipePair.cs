namespace FlappyBird.Models;

/// <summary>
/// Arasında kuşun geçebileceği bir boşluk bulunan üst + alt boru çifti (bir engel).
/// </summary>
public class PipePair
{
    public Pipe Top { get; }
    public Pipe Bottom { get; }

    /// <summary>Kuş bu engeli geçtiyse true; skorun aynı engel için iki kez artmasını önler.</summary>
    public bool IsPassed { get; set; }

    public float X => Top.X;
    public float Right => Top.X + Top.Width;

    /// <summary>Engel ekranın solundan tamamen çıktı mı?</summary>
    public bool IsOffScreen => Right < 0;

    public PipePair(float x, float width, float gapY, float gapHeight, float groundY)
    {
        Top = new Pipe(width, isTop: true);
        Bottom = new Pipe(width, isTop: false);
        Reposition(x, gapY, gapHeight, groundY);
    }

    /// <summary>Engeli sola doğru hareket ettirir.</summary>
    public void MoveLeft(float speed)
    {
        Top.MoveBy(-speed);
        Bottom.MoveBy(-speed);
    }

    /// <summary>
    /// Engeli yeni bir x konumuna taşır ve boşluğun yerini değiştirir.
    /// Ekrandan çıkan engeller silinmez, bu metotla yeniden kullanılır.
    /// </summary>
    /// <param name="gapY">Boşluğun üst kenarının y koordinatı.</param>
    public void Reposition(float x, float gapY, float gapHeight, float groundY)
    {
        Top.SetPosition(x, 0, gapY);
        Bottom.SetPosition(x, gapY + gapHeight, groundY - (gapY + gapHeight));
        IsPassed = false;
    }

    public bool CollidesWith(Bird bird)
    {
        return bird.IntersectsWith(Top) || bird.IntersectsWith(Bottom);
    }

    public void Draw(Graphics g)
    {
        Top.Draw(g);
        Bottom.Draw(g);
    }
}
