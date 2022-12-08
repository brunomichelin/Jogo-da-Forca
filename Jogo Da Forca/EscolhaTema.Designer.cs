namespace Jogo_Da_Forca
{
    partial class EscolhaTema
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
            this.tlpOpcoes = new System.Windows.Forms.TableLayoutPanel();
            this.SuspendLayout();
            // 
            // tlpOpcoes
            // 
            this.tlpOpcoes.ColumnCount = 1;
            this.tlpOpcoes.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpOpcoes.Location = new System.Drawing.Point(13, 13);
            this.tlpOpcoes.Name = "tlpOpcoes";
            this.tlpOpcoes.RowCount = 1;
            this.tlpOpcoes.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpOpcoes.Size = new System.Drawing.Size(259, 37);
            this.tlpOpcoes.TabIndex = 0;
            // 
            // EscolhaTema
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(294, 62);
            this.Controls.Add(this.tlpOpcoes);
            this.Name = "EscolhaTema";
            this.Text = "Escolha o Tema";
            this.Load += new System.EventHandler(this.EscolhaTema_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpOpcoes;
    }
}