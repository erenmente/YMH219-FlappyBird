namespace FlappyBird.Controls;

/// <summary>
/// Oyunun çizildiği alan. Panel sınıfından türetilmiştir ve çift tamponlama (double buffering)
/// açıktır; böylece her karede yeniden çizim yapılırken ekran titremez (flicker olmaz).
/// </summary>
public class GamePanel : Panel
{
    public GamePanel()
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.AllPaintingInWmPaint
               | ControlStyles.UserPaint
               | ControlStyles.OptimizedDoubleBuffer, true);
        UpdateStyles();
    }
}
