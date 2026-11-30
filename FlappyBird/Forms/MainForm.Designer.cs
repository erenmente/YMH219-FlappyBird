namespace FlappyBird.Forms;

partial class MainForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.pnlInfo = new System.Windows.Forms.Panel();
        this.lblScore = new System.Windows.Forms.Label();
        this.lblHighScore = new System.Windows.Forms.Label();
        this.lblLevel = new System.Windows.Forms.Label();
        this.btnNewGame = new System.Windows.Forms.Button();
        this.pnlGame = new FlappyBird.Controls.GamePanel();
        this.tmrGame = new System.Windows.Forms.Timer(this.components);
        this.pnlInfo.SuspendLayout();
        this.SuspendLayout();
        //
        // pnlInfo
        //
        this.pnlInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(44)))), ((int)(((byte)(52)))));
        this.pnlInfo.Controls.Add(this.lblScore);
        this.pnlInfo.Controls.Add(this.lblHighScore);
        this.pnlInfo.Controls.Add(this.lblLevel);
        this.pnlInfo.Controls.Add(this.btnNewGame);
        this.pnlInfo.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlInfo.Location = new System.Drawing.Point(0, 0);
        this.pnlInfo.Name = "pnlInfo";
        this.pnlInfo.Size = new System.Drawing.Size(420, 56);
        this.pnlInfo.TabIndex = 0;
        //
        // lblScore
        //
        this.lblScore.AutoSize = true;
        this.lblScore.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
        this.lblScore.ForeColor = System.Drawing.Color.White;
        this.lblScore.Location = new System.Drawing.Point(10, 4);
        this.lblScore.Name = "lblScore";
        this.lblScore.Size = new System.Drawing.Size(80, 25);
        this.lblScore.TabIndex = 0;
        this.lblScore.Text = "Skor: 0";
        //
        // lblHighScore
        //
        this.lblHighScore.AutoSize = true;
        this.lblHighScore.ForeColor = System.Drawing.Color.Gainsboro;
        this.lblHighScore.Location = new System.Drawing.Point(12, 33);
        this.lblHighScore.Name = "lblHighScore";
        this.lblHighScore.Size = new System.Drawing.Size(80, 15);
        this.lblHighScore.TabIndex = 1;
        this.lblHighScore.Text = "En Yüksek: 0";
        //
        // lblLevel
        //
        this.lblLevel.AutoSize = true;
        this.lblLevel.ForeColor = System.Drawing.Color.Gainsboro;
        this.lblLevel.Location = new System.Drawing.Point(140, 21);
        this.lblLevel.Name = "lblLevel";
        this.lblLevel.Size = new System.Drawing.Size(130, 15);
        this.lblLevel.TabIndex = 2;
        this.lblLevel.Text = "Seviye: 1  |  Hız: 3.5";
        //
        // btnNewGame
        //
        this.btnNewGame.Location = new System.Drawing.Point(302, 12);
        this.btnNewGame.Name = "btnNewGame";
        this.btnNewGame.Size = new System.Drawing.Size(108, 32);
        this.btnNewGame.TabIndex = 3;
        this.btnNewGame.TabStop = false;
        this.btnNewGame.Text = "Yeni Oyun (R)";
        this.btnNewGame.UseVisualStyleBackColor = true;
        this.btnNewGame.Click += new System.EventHandler(this.btnNewGame_Click);
        this.btnNewGame.PreviewKeyDown +=new System.Windows.Forms.PreviewKeyDownEventHandler(this.btnNewGame_PreviewKeyDown);
        //
        // pnlGame
        //
        this.pnlGame.BackColor = System.Drawing.Color.SkyBlue;
        this.pnlGame.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlGame.Location = new System.Drawing.Point(0, 56);
        this.pnlGame.Name = "pnlGame";
        this.pnlGame.Size = new System.Drawing.Size(420, 640);
        this.pnlGame.TabIndex = 1;
        this.pnlGame.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlGame_Paint);
        this.pnlGame.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pnlGame_MouseDown);
        //
        // tmrGame
        //
        this.tmrGame.Interval = 20;
        this.tmrGame.Tick += new System.EventHandler(this.tmrGame_Tick);
        //
        // MainForm
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(420, 696);
        this.Controls.Add(this.pnlGame);
        this.Controls.Add(this.pnlInfo);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.KeyPreview = true;
        this.MaximizeBox = false;
        this.Name = "MainForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Flappy Bird - YMH219";
        this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.MainForm_KeyDown);
        this.pnlInfo.ResumeLayout(false);
        this.pnlInfo.PerformLayout();
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Panel pnlInfo;
    private System.Windows.Forms.Label lblScore;
    private System.Windows.Forms.Label lblHighScore;
    private System.Windows.Forms.Label lblLevel;
    private System.Windows.Forms.Button btnNewGame;
    private FlappyBird.Controls.GamePanel pnlGame;
    private System.Windows.Forms.Timer tmrGame;
}
