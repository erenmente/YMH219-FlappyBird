using FlappyBird.Models;

namespace FlappyBird.Services;

/// <summary>
/// Oyunun durumunu ve kurallarını yöneten sınıf (kuş, engeller, hız, oyun durumu).
/// Form bu sınıfı yalnızca çizer ve tuş/tıklama bilgisini iletir; oyun mantığı formda değildir.
/// </summary>
public class GameEngine
{
    private readonly Random _random = new();
    private readonly List<PipePair> _pipes = new();

    public int Width => GameSettings.WorldWidth;
    public int Height => GameSettings.WorldHeight;
    public float GroundY => Height - GameSettings.GroundHeight;

    public Bird Bird { get; }
    public IReadOnlyList<PipePair> Pipes => _pipes;
    public GameState State { get; private set; }
    public float Speed { get; private set; }

    /// <summary>Oyun durumu (Ready / Running / GameOver) değiştiğinde tetiklenir.</summary>
    public event EventHandler? StateChanged;

    public GameEngine()
    {
        Bird = new Bird(GameSettings.BirdStartX, Height / 3f);
        Reset();
    }

    /// <summary>Oyunu başlangıç durumuna getirir.</summary>
    public void Reset()
    {
        Bird.Reset();
        Speed = GameSettings.StartSpeed;
        CreatePipes();
        ChangeState(GameState.Ready);
    }

    /// <summary>
    /// Zıplama komutu. Oyun hazır durumdaysa oyunu da başlatır.
    /// </summary>
    public void Flap()
    {
        if (State == GameState.GameOver)
        {
            return;
        }

        if (State == GameState.Ready)
        {
            ChangeState(GameState.Running);
        }

        Bird.Flap(GameSettings.FlapStrength);
    }

    /// <summary>
    /// Oyun döngüsünün bir adımı. Timer her tetiklendiğinde form tarafından çağrılır.
    /// </summary>
    public void Update()
    {
        if (State != GameState.Running)
        {
            return;
        }

        Bird.ApplyGravity(GameSettings.Gravity, GameSettings.MaxFallSpeed);
        MovePipes();
    }

    private void CreatePipes()
    {
        _pipes.Clear();
        for (int i = 0; i < GameSettings.PipeCount; i++)
        {
            float x = Width + i * GameSettings.PipeSpacing;
            _pipes.Add(new PipePair(x, GameSettings.PipeWidth, RandomGapY(), GameSettings.GapHeight, GroundY));
        }
    }

    private void MovePipes()
    {
        foreach (PipePair pipe in _pipes)
        {
            pipe.MoveLeft(Speed);

            if (pipe.IsOffScreen)
            {
                // Ekrandan çıkan engel, en sağdaki engelin arkasına yeniden konumlandırılır.
                float rightmostX = _pipes.Max(p => p.X);
                pipe.Reposition(rightmostX + GameSettings.PipeSpacing, RandomGapY(), GameSettings.GapHeight, GroundY);
            }
        }
    }

    /// <summary>Boşluğun üst kenarı için rastgele bir y değeri üretir.</summary>
    private float RandomGapY()
    {
        int min = GameSettings.MinPipeHeight;
        int max = (int)GroundY - GameSettings.GapHeight - GameSettings.MinPipeHeight;
        return _random.Next(min, max + 1);
    }

    private void ChangeState(GameState newState)
    {
        State = newState;
        StateChanged?.Invoke(this, EventArgs.Empty);
    }
}
