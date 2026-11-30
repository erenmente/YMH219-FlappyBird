using System.Drawing.Drawing2D;
using FlappyBird.Models;

namespace FlappyBird.Forms;

public partial class MainForm : Form
{
    private static readonly Font TitleFont = new("Segoe UI", 28, FontStyle.Bold);
    private static readonly Font MessageFont = new("Segoe UI", 13, FontStyle.Bold);

    public MainForm()
    {
        InitializeComponent();
    }

    #region Çizim

    private void pnlGame_Paint(object? sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        DrawGround(g);
        DrawCenteredText(g, "Flappy Bird", TitleFont, 180);
    }

    private float GroundY => pnlGame.ClientSize.Height - GameSettings.GroundHeight;

    private void DrawGround(Graphics g)
    {
        g.FillRectangle(Brushes.BurlyWood, 0, GroundY, pnlGame.ClientSize.Width, GameSettings.GroundHeight);
        g.FillRectangle(Brushes.YellowGreen, 0, GroundY, pnlGame.ClientSize.Width, 12);
        g.DrawLine(Pens.DarkOliveGreen, 0, GroundY, pnlGame.ClientSize.Width, GroundY);
    }

    /// <summary>Metni yatayda ortalayarak gölgeli şekilde çizer.</summary>
    private void DrawCenteredText(Graphics g, string text, Font font, float y)
    {
        SizeF size = g.MeasureString(text, font);
        float x = (pnlGame.ClientSize.Width - size.Width) / 2;
        g.DrawString(text, font, Brushes.Black, x + 2, y + 2);
        g.DrawString(text, font, Brushes.White, x, y);
    }

    #endregion
}
