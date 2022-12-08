namespace Jogo_Da_Forca
{
    partial class Recordes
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
            this.label1 = new System.Windows.Forms.Label();
            this.dgvRecordes = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnApagarRecordes = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecordes)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Lucida Sans", 48F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(469, 72);
            this.label1.TabIndex = 0;
            this.label1.Text = "Classificação:";
            // 
            // dgvRecordes
            // 
            this.dgvRecordes.AllowUserToAddRows = false;
            this.dgvRecordes.AllowUserToDeleteRows = false;
            this.dgvRecordes.AllowUserToOrderColumns = true;
            this.dgvRecordes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRecordes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4});
            this.dgvRecordes.Location = new System.Drawing.Point(12, 84);
            this.dgvRecordes.Name = "dgvRecordes";
            this.dgvRecordes.ReadOnly = true;
            this.dgvRecordes.Size = new System.Drawing.Size(471, 279);
            this.dgvRecordes.TabIndex = 1;
            this.dgvRecordes.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRecordes_CellContentClick);
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Lugar";
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.Width = 40;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Nome";
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            this.Column2.Width = 145;
            // 
            // Column3
            // 
            this.Column3.HeaderText = "Tempo";
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            // 
            // Column4
            // 
            this.Column4.HeaderText = "Palavra";
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            this.Column4.Width = 142;
            // 
            // btnApagarRecordes
            // 
            this.btnApagarRecordes.Location = new System.Drawing.Point(385, 369);
            this.btnApagarRecordes.Name = "btnApagarRecordes";
            this.btnApagarRecordes.Size = new System.Drawing.Size(98, 23);
            this.btnApagarRecordes.TabIndex = 2;
            this.btnApagarRecordes.Text = "Apagar Recordes";
            this.btnApagarRecordes.UseVisualStyleBackColor = true;
            this.btnApagarRecordes.Click += new System.EventHandler(this.btnApagarRecordes_Click);
            // 
            // Recordes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(495, 404);
            this.Controls.Add(this.btnApagarRecordes);
            this.Controls.Add(this.dgvRecordes);
            this.Controls.Add(this.label1);
            this.Name = "Recordes";
            this.Text = "Recordes";
            this.Load += new System.EventHandler(this.Recordes_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecordes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvRecordes;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.Button btnApagarRecordes;
    }
}