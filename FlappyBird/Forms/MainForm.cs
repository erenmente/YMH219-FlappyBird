using System.Drawing.Drawing2D;
using FlappyBird.Models;
using FlappyBird.Services;

namespace FlappyBird.Forms;

public partial class MainForm : Form
{
    private static readonly Font TitleFont = new("Segoe UI", 28, FontStyle.Bold);
    private static readonly Font MessageFont = new("Segoe UI", 13, FontStyle.Bold);

    private readonly GameEngine _game = new();

    public MainForm()
    {
        InitializeComponent();

        _game.StateChanged += Game_StateChanged;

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
        pnlGame.Invalidate();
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
        if (_game.State == GameState.Ready)
        {
            DrawCenteredText(g, "Flappy Bird", TitleFont, 90);
            DrawCenteredText(g, "Başlamak için SPACE / ↑ / tıkla", MessageFont, 150);
        }
    }

    /// <summary>Metni yatayda ortalayarak gölgeli şekilde çizer.</summary>
    private void DrawCenteredText(Graphics g, string text, Font font, float y)
    {
        SizeF size = g.MeasureString(text, font);
        float x = (_game.Width - size.Width) / 2;
        g.DrawString(text, font, Brushes.Black, x + 2, y + 2);
        g.DrawString(text, font, Brushes.White, x, y);
    }

    #endregion
}
