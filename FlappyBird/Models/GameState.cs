namespace FlappyBird.Models;

/// <summary>Oyunun içinde bulunabileceği durumlar.</summary>
public enum GameState
{
    Ready,      // Oyun başlamayı bekliyor
    Running,    // Oyun oynanıyor
    GameOver    // Kuş çarptı, oyun durdu
}
