namespace Jogo_Da_Forca
{
    partial class CadastroTemas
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
            this.txtCodTema = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtTema = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lsbTemasCads = new System.Windows.Forms.ListBox();
            this.btnAlterarTema = new System.Windows.Forms.Button();
            this.btnGravarTema = new System.Windows.Forms.Button();
            this.btnNovoTema = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnDeletarTema = new System.Windows.Forms.Button();
            this.epErros = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.epErros)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(88, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Código do Tema:";
            // 
            // txtCodTema
            // 
            this.txtCodTema.Location = new System.Drawing.Point(106, 12);
            this.txtCodTema.Name = "txtCodTema";
            this.txtCodTema.Size = new System.Drawing.Size(62, 20);
            this.txtCodTema.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 41);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(37, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Tema:";
            // 
            // txtTema
            // 
            this.txtTema.Location = new System.Drawing.Point(55, 38);
            this.txtTema.Name = "txtTema";
            this.txtTema.Size = new System.Drawing.Size(113, 20);
            this.txtTema.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(193, 15);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(104, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Temas Cadastrados:";
            // 
            // lsbTemasCads
            // 
            this.lsbTemasCads.FormattingEnabled = true;
            this.lsbTemasCads.HorizontalScrollbar = true;
            this.lsbTemasCads.Location = new System.Drawing.Point(196, 31);
            this.lsbTemasCads.Name = "lsbTemasCads";
            this.lsbTemasCads.Size = new System.Drawing.Size(198, 173);
            this.lsbTemasCads.TabIndex = 8;
            this.lsbTemasCads.SelectedIndexChanged += new System.EventHandler(this.lsbTemasCads_SelectedIndexChanged);
            // 
            // btnAlterarTema
            // 
            this.btnAlterarTema.Location = new System.Drawing.Point(93, 64);
            this.btnAlterarTema.Name = "btnAlterarTema";
            this.btnAlterarTema.Size = new System.Drawing.Size(75, 52);
            this.btnAlterarTema.TabIndex = 4;
            this.btnAlterarTema.Text = "Alterar Tema";
            this.btnAlterarTema.UseVisualStyleBackColor = true;
            this.btnAlterarTema.Click += new System.EventHandler(this.btnAlterarTema_Click);
            // 
            // btnGravarTema
            // 
            this.btnGravarTema.Location = new System.Drawing.Point(12, 64);
            this.btnGravarTema.Name = "btnGravarTema";
            this.btnGravarTema.Size = new System.Drawing.Size(75, 52);
            this.btnGravarTema.TabIndex = 3;
            this.btnGravarTema.Text = "Gravar Tema";
            this.btnGravarTema.UseVisualStyleBackColor = true;
            this.btnGravarTema.Click += new System.EventHandler(this.btnGravarTema_Click);
            // 
            // btnNovoTema
            // 
            this.btnNovoTema.Location = new System.Drawing.Point(12, 122);
            this.btnNovoTema.Name = "btnNovoTema";
            this.btnNovoTema.Size = new System.Drawing.Size(75, 52);
            this.btnNovoTema.TabIndex = 5;
            this.btnNovoTema.Text = "Novo Tema";
            this.btnNovoTema.UseVisualStyleBackColor = true;
            this.btnNovoTema.Click += new System.EventHandler(this.btnNovoTema_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(12, 180);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(75, 24);
            this.btnCancelar.TabIndex = 7;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnDeletarTema
            // 
            this.btnDeletarTema.Location = new System.Drawing.Point(93, 122);
            this.btnDeletarTema.Name = "btnDeletarTema";
            this.btnDeletarTema.Size = new System.Drawing.Size(75, 52);
            this.btnDeletarTema.TabIndex = 6;
            this.btnDeletarTema.Text = "Deletar Tema";
            this.btnDeletarTema.UseVisualStyleBackColor = true;
            this.btnDeletarTema.Click += new System.EventHandler(this.btnDeletarTema_Click);
            // 
            // epErros
            // 
            this.epErros.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.epErros.ContainerControl = this;
            // 
            // CadastroTemas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(406, 209);
            this.Controls.Add(this.btnDeletarTema);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnNovoTema);
            this.Controls.Add(this.btnGravarTema);
            this.Controls.Add(this.btnAlterarTema);
            this.Controls.Add(this.lsbTemasCads);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtTema);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtCodTema);
            this.Controls.Add(this.label1);
            this.Name = "CadastroTemas";
            this.Text = "Cadastro de Temas";
            this.Load += new System.EventHandler(this.CadastroTemas_Load);
            ((System.ComponentModel.ISupportInitialize)(this.epErros)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtCodTema;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtTema;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ListBox lsbTemasCads;
        private System.Windows.Forms.Button btnAlterarTema;
        private System.Windows.Forms.Button btnGravarTema;
        private System.Windows.Forms.Button btnNovoTema;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnDeletarTema;
        private System.Windows.Forms.ErrorProvider epErros;
    }
}