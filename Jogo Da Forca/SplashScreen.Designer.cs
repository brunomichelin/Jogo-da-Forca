namespace Jogo_Da_Forca
{
    partial class SplashScreen
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tempoPlay = new System.Windows.Forms.Timer(this.components);
            this.pgbPlay = new System.Windows.Forms.ProgressBar();
            this.SuspendLayout();
            // 
            // tempoPlay
            // 
            this.tempoPlay.Enabled = true;
            this.tempoPlay.Interval = 35;
            this.tempoPlay.Tick += new System.EventHandler(this.tempoPlay_Tick);
            // 
            // pgbPlay
            // 
            this.pgbPlay.Location = new System.Drawing.Point(12, 325);
            this.pgbPlay.Name = "pgbPlay";
            this.pgbPlay.Size = new System.Drawing.Size(427, 13);
            this.pgbPlay.TabIndex = 0;
            // 
            // SplashScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Jogo_Da_Forca.Properties.Resources.exorcista;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(451, 350);
            this.Controls.Add(this.pgbPlay);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "SplashScreen";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.SplashScreen_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Timer tempoPlay;
        private System.Windows.Forms.ProgressBar pgbPlay;
    }
}

