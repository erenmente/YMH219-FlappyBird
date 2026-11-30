using System.Drawing.Drawing2D;
using FlappyBird.Models;
using FlappyBird.Services;

namespace FlappyBird.Forms;

public partial class MainForm : Form
{
    private static readonly Font TitleFont = new("Segoe UI", 28, FontStyle.Bold);
    private static readonly Font MessageFont = new("Segoe UI", 13, FontStyle.Bold);

    private readonly GameEngine _game = new();
    private readonly HighScoreService _highScoreService = new();

    private int _highScore;
    private bool _isNewHighScore;

    public MainForm()
    {
        InitializeComponent();

        _game.StateChanged += Game_StateChanged;
        _game.ScoreChanged += Game_ScoreChanged;

        _highScore = _highScoreService.Load();
        lblHighScore.Text = $"En Yüksek: {_highScore}";

        tmrGame.Interval = GameSettings.TimerIntervalMs;
        tmrGame.Start();
    }

    #region Oyun döngüsü

    /// <summary>
    /// Timer her 20 ms'de bir tetiklenir: oyun bir adım ilerletilir ve oyun alanı yeniden çizilir.
    /// </summary>
    private void tmrGame_Tick(object? sender, EventArgs e)
    {
        _game.Update();
        pnlGame.Invalidate();
    }

    private void Game_StateChanged(object? sender, EventArgs e)
    {
        if (_game.State == GameState.GameOver)
        {
            // Föy: çarpışmada oyun durmalı -> oyun döngüsünü durdur
            tmrGame.Stop();
            SaveHighScoreIfNeeded();
        }
        else
        {
            if (_game.State == GameState.Ready)
            {
                _isNewHighScore = false;
            }

            if (!tmrGame.Enabled)
            {
                tmrGame.Start();
            }
        }

        pnlGame.Invalidate();
    }

    /// <summary>Skor rekoru geçtiyse en yüksek skoru günceller ve dosyaya kaydeder.</summary>
    private void SaveHighScoreIfNeeded()
    {
        if (_game.Score <= _highScore)
        {
            return;
        }

        _highScore = _game.Score;
        _isNewHighScore = true;
        lblHighScore.Text = $"En Yüksek: {_highScore}";

        try
        {
            _highScoreService.Save(_highScore);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show($"En yüksek skor dosyaya kaydedilemedi.\n\nAyrıntı: {ex.Message}",
                "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void Game_ScoreChanged(object? sender, EventArgs e)
    {
        lblScore.Text = $"Skor: {_game.Score}";
        lblLevel.Text = $"Seviye: {_game.Level}  |  Hız: {_game.Speed:0.0}";
    }

    #endregion

    #region Klavye ve fare

    /// <summary>KeyPreview = true olduğu için tuşlar önce forma gelir.</summary>
    private void MainForm_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode is Keys.Space or Keys.Up)
        {
            _game.Flap();

            // Space tuşu odaktaki butonu tıklamasın
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
        else if (e.KeyCode == Keys.R)
        {
            StartNewGame();
        }
    }

    private void btnNewGame_Click(object? sender, EventArgs e)
    {
        StartNewGame();
    }

    /// <summary>Oyunu sıfırlar; Timer, StateChanged olayı üzerinden yeniden başlatılır.</summary>
    private void StartNewGame()
    {
        _game.Reset();
    }

    /// <summary>
    /// Buton odaktayken ok tuşları normalde odağı değiştirir. Burada onları "giriş tuşu" yaparak
    /// formun KeyDown olayına ulaşmalarını sağlarız.
    /// </summary>
    private void btnNewGame_PreviewKeyDown(object? sender, PreviewKeyDownEventArgs e)
    {
        if (e.KeyCode is Keys.Up or Keys.Down or Keys.Space)
        {
            e.IsInputKey = true;
        }
    }

    private void pnlGame_MouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            _game.Flap();
        }
    }

    #endregion

    #region Çizim

    private void pnlGame_Paint(object? sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // Oyun dünyası sabit boyutludur (420x640). Windows ekran ölçeği farklıysa
        // çizim panelin gerçek boyutuna sığacak şekilde ölçeklenir.
        g.ScaleTransform(
            pnlGame.ClientSize.Width / (float)_game.Width,
            pnlGame.ClientSize.Height / (float)_game.Height);

        foreach (PipePair pipe in _game.Pipes)
        {
            pipe.Draw(g);
        }

        DrawGround(g);
        _game.Bird.Draw(g);
        DrawOverlay(g);
    }

    private void DrawGround(Graphics g)
    {
        g.FillRectangle(Brushes.BurlyWood, 0, _game.GroundY, _game.Width, GameSettings.GroundHeight);
        g.FillRectangle(Brushes.YellowGreen, 0, _game.GroundY, _game.Width, 12);
        g.DrawLine(Pens.DarkOliveGreen, 0, _game.GroundY, _game.Width, _game.GroundY);
    }

    /// <summary>Oyun durumuna göre ekranın üstüne bilgi yazıları çizer.</summary>
    private void DrawOverlay(Graphics g)
    {
        switch (_game.State)
        {
            case GameState.Ready:
                DrawCenteredText(g, "Flappy Bird", TitleFont, 90);
                DrawCenteredText(g, "Başlamak için SPACE / ↑ / tıkla", MessageFont, 150);
                break;

            case GameState.Running:
                DrawCenteredText(g, _game.Score.ToString(), TitleFont, 20);
                break;

            case GameState.GameOver:
                DrawGameOverBox(g);
                break;
        }
    }

    private void DrawGameOverBox(Graphics g)
    {
        using var shade = new SolidBrush(Color.FromArgb(160, 0, 0, 0));
        g.FillRectangle(shade, 40, 170, _game.Width - 80, 200);
        g.DrawRectangle(Pens.White, 40, 170, _game.Width - 80, 200);

        DrawCenteredText(g, "GAME OVER", TitleFont, 190);
        DrawCenteredText(g, $"Skor: {_game.Score}", MessageFont, 245);

        if (_isNewHighScore)
        {
            DrawCenteredText(g, "★ Yeni rekor! ★", MessageFont, 272, Brushes.Gold);
        }

        DrawCenteredText(g, "Yeniden başlamak için R", MessageFont, 305);
        DrawCenteredText(g, "veya \"Yeni Oyun\" butonu", MessageFont, 330);
    }

    /// <summary>Metni yatayda ortalayarak gölgeli şekilde çizer (varsayılan renk beyaz).</summary>
    private void DrawCenteredText(Graphics g, string text, Font font, float y, Brush? brush = null)
    {
        SizeF size = g.MeasureString(text, font);
        float x = (_game.Width - size.Width) / 2;
        g.DrawString(text, font, Brushes.Black, x + 2, y + 2);
        g.DrawString(text, font, brush ?? Brushes.White, x, y);
    }

    #endregion
}
