namespace Jogo_Da_Forca
{
    partial class Cadastrar_Palavras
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cmbTemas = new System.Windows.Forms.ComboBox();
            this.txtCodPalavra = new System.Windows.Forms.TextBox();
            this.txtPalavra = new System.Windows.Forms.TextBox();
            this.txtDica = new System.Windows.Forms.TextBox();
            this.btnNovaPalavra = new System.Windows.Forms.Button();
            this.btnAlterarPalavra = new System.Windows.Forms.Button();
            this.btnGravarPalavra = new System.Windows.Forms.Button();
            this.btnDeletarPalavra = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.epErros = new System.Windows.Forms.ErrorProvider(this.components);
            this.lsbPalavras = new System.Windows.Forms.ListBox();
            ((System.ComponentModel.ISupportInitialize)(this.epErros)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 42);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(97, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Código da Palavra:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 68);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(46, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Palavra:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 94);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(32, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Dica:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 15);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(37, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Tema:";
            // 
            // cmbTemas
            // 
            this.cmbTemas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTemas.FormattingEnabled = true;
            this.cmbTemas.Location = new System.Drawing.Point(55, 12);
            this.cmbTemas.Name = "cmbTemas";
            this.cmbTemas.Size = new System.Drawing.Size(113, 21);
            this.cmbTemas.TabIndex = 4;
            this.cmbTemas.SelectedIndexChanged += new System.EventHandler(this.cmbTemas_SelectedIndexChanged);
            // 
            // txtCodPalavra
            // 
            this.txtCodPalavra.Location = new System.Drawing.Point(115, 39);
            this.txtCodPalavra.Name = "txtCodPalavra";
            this.txtCodPalavra.Size = new System.Drawing.Size(53, 20);
            this.txtCodPalavra.TabIndex = 5;
            // 
            // txtPalavra
            // 
            this.txtPalavra.Location = new System.Drawing.Point(64, 65);
            this.txtPalavra.Name = "txtPalavra";
            this.txtPalavra.Size = new System.Drawing.Size(104, 20);
            this.txtPalavra.TabIndex = 6;
            // 
            // txtDica
            // 
            this.txtDica.Location = new System.Drawing.Point(50, 91);
            this.txtDica.Name = "txtDica";
            this.txtDica.Size = new System.Drawing.Size(118, 20);
            this.txtDica.TabIndex = 7;
            // 
            // btnNovaPalavra
            // 
            this.btnNovaPalavra.Location = new System.Drawing.Point(12, 176);
            this.btnNovaPalavra.Name = "btnNovaPalavra";
            this.btnNovaPalavra.Size = new System.Drawing.Size(75, 53);
            this.btnNovaPalavra.TabIndex = 9;
            this.btnNovaPalavra.Text = "Nova Palavra";
            this.btnNovaPalavra.UseVisualStyleBackColor = true;
            this.btnNovaPalavra.Click += new System.EventHandler(this.btnNovaPalavra_Click);
            // 
            // btnAlterarPalavra
            // 
            this.btnAlterarPalavra.Location = new System.Drawing.Point(93, 117);
            this.btnAlterarPalavra.Name = "btnAlterarPalavra";
            this.btnAlterarPalavra.Size = new System.Drawing.Size(75, 53);
            this.btnAlterarPalavra.TabIndex = 10;
            this.btnAlterarPalavra.Text = "Alterar Palavra";
            this.btnAlterarPalavra.UseVisualStyleBackColor = true;
            this.btnAlterarPalavra.Click += new System.EventHandler(this.btnAlterarPalavra_Click);
            // 
            // btnGravarPalavra
            // 
            this.btnGravarPalavra.Location = new System.Drawing.Point(12, 117);
            this.btnGravarPalavra.Name = "btnGravarPalavra";
            this.btnGravarPalavra.Size = new System.Drawing.Size(75, 53);
            this.btnGravarPalavra.TabIndex = 11;
            this.btnGravarPalavra.Text = "Gravar Palavra";
            this.btnGravarPalavra.UseVisualStyleBackColor = true;
            this.btnGravarPalavra.Click += new System.EventHandler(this.btnGravarPalavra_Click);
            // 
            // btnDeletarPalavra
            // 
            this.btnDeletarPalavra.Location = new System.Drawing.Point(93, 176);
            this.btnDeletarPalavra.Name = "btnDeletarPalavra";
            this.btnDeletarPalavra.Size = new System.Drawing.Size(75, 53);
            this.btnDeletarPalavra.TabIndex = 12;
            this.btnDeletarPalavra.Text = "Deletar Palavra";
            this.btnDeletarPalavra.UseVisualStyleBackColor = true;
            this.btnDeletarPalavra.Click += new System.EventHandler(this.btnDeletarPalavra_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(185, 206);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(75, 23);
            this.btnCancelar.TabIndex = 13;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // epErros
            // 
            this.epErros.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.epErros.ContainerControl = this;
            // 
            // lsbPalavras
            // 
            this.lsbPalavras.FormattingEnabled = true;
            this.lsbPalavras.Location = new System.Drawing.Point(185, 12);
            this.lsbPalavras.Name = "lsbPalavras";
            this.lsbPalavras.Size = new System.Drawing.Size(257, 186);
            this.lsbPalavras.TabIndex = 15;
            this.lsbPalavras.SelectedIndexChanged += new System.EventHandler(this.lsbPalavras_SelectedIndexChanged);
            // 
            // Cadastrar_Palavras
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(454, 237);
            this.Controls.Add(this.lsbPalavras);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnDeletarPalavra);
            this.Controls.Add(this.btnGravarPalavra);
            this.Controls.Add(this.btnAlterarPalavra);
            this.Controls.Add(this.btnNovaPalavra);
            this.Controls.Add(this.txtDica);
            this.Controls.Add(this.txtPalavra);
            this.Controls.Add(this.txtCodPalavra);
            this.Controls.Add(this.cmbTemas);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Cadastrar_Palavras";
            this.Text = "Cadastro de Palavras";
            this.Load += new System.EventHandler(this.Cadastrar_Palavras_Load);
            ((System.ComponentModel.ISupportInitialize)(this.epErros)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbTemas;
        private System.Windows.Forms.TextBox txtCodPalavra;
        private System.Windows.Forms.TextBox txtPalavra;
        private System.Windows.Forms.TextBox txtDica;
        private System.Windows.Forms.Button btnNovaPalavra;
        private System.Windows.Forms.Button btnAlterarPalavra;
        private System.Windows.Forms.Button btnGravarPalavra;
        private System.Windows.Forms.Button btnDeletarPalavra;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.ErrorProvider epErros;
        private System.Windows.Forms.ListBox lsbPalavras;
    }
}