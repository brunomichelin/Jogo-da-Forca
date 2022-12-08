namespace Jogo_Da_Forca
{
    partial class Jogo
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
            this.lblContagem = new System.Windows.Forms.Label();
            this.btnQ = new System.Windows.Forms.Button();
            this.btnW = new System.Windows.Forms.Button();
            this.btnE = new System.Windows.Forms.Button();
            this.btnR = new System.Windows.Forms.Button();
            this.btnT = new System.Windows.Forms.Button();
            this.btnA = new System.Windows.Forms.Button();
            this.btnP = new System.Windows.Forms.Button();
            this.btnO = new System.Windows.Forms.Button();
            this.btnI = new System.Windows.Forms.Button();
            this.btnU = new System.Windows.Forms.Button();
            this.btnY = new System.Windows.Forms.Button();
            this.btnÇ = new System.Windows.Forms.Button();
            this.btnL = new System.Windows.Forms.Button();
            this.btnK = new System.Windows.Forms.Button();
            this.btnJ = new System.Windows.Forms.Button();
            this.btnH = new System.Windows.Forms.Button();
            this.btnG = new System.Windows.Forms.Button();
            this.btnF = new System.Windows.Forms.Button();
            this.btnD = new System.Windows.Forms.Button();
            this.btnS = new System.Windows.Forms.Button();
            this.btnM = new System.Windows.Forms.Button();
            this.btnN = new System.Windows.Forms.Button();
            this.btnB = new System.Windows.Forms.Button();
            this.btnV = new System.Windows.Forms.Button();
            this.btnC = new System.Windows.Forms.Button();
            this.btnX = new System.Windows.Forms.Button();
            this.btnZ = new System.Windows.Forms.Button();
            this.grbLetras = new System.Windows.Forms.GroupBox();
            this.lblPalavraDescobrir = new System.Windows.Forms.Label();
            this.timerContagem = new System.Windows.Forms.Timer(this.components);
            this.lblPrepara = new System.Windows.Forms.Label();
            this.btnIniciar = new System.Windows.Forms.Button();
            this.btnMostrarDica = new System.Windows.Forms.Button();
            this.lblMostraDica = new System.Windows.Forms.Label();
            this.lblLetrasErradas = new System.Windows.Forms.Label();
            this.pcbTerror = new System.Windows.Forms.PictureBox();
            this.lsbLetrasErradas = new System.Windows.Forms.ListBox();
            this.pcbTerrorEsconder = new System.Windows.Forms.PictureBox();
            this.grpTentativas = new System.Windows.Forms.GroupBox();
            this.lblTentativas = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.grbLetras.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pcbTerror)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbTerrorEsconder)).BeginInit();
            this.grpTentativas.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblContagem
            // 
            this.lblContagem.AutoSize = true;
            this.lblContagem.Font = new System.Drawing.Font("Baskerville Old Face", 48F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblContagem.Location = new System.Drawing.Point(27, 28);
            this.lblContagem.Name = "lblContagem";
            this.lblContagem.Size = new System.Drawing.Size(63, 73);
            this.lblContagem.TabIndex = 0;
            this.lblContagem.Text = "0";
            // 
            // btnQ
            // 
            this.btnQ.Font = new System.Drawing.Font("Impact", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQ.Location = new System.Drawing.Point(6, 19);
            this.btnQ.Name = "btnQ";
            this.btnQ.Size = new System.Drawing.Size(50, 50);
            this.btnQ.TabIndex = 1;
            this.btnQ.Text = "Q";
            this.btnQ.UseVisualStyleBackColor = true;
            this.btnQ.Click += new System.EventHandler(this.btnLetraEscolhida_Click);
            this.btnQ.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Jogo_KeyPress);
            // 
            // btnW
            // 
            this.btnW.Font = new System.Drawing.Font("Impact", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnW.Location = new System.Drawing.Point(62, 19);
            this.btnW.Name = "btnW";
            this.btnW.Size = new System.Drawing.Size(50, 50);
            this.btnW.TabIndex = 2;
            this.btnW.Text = "W";
            this.btnW.UseVisualStyleBackColor = true;
            this.btnW.Click += new System.EventHandler(this.btnLetraEscolhida_Click);
            this.btnW.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Jogo_KeyPress);
            // 
            // btnE
            // 
            this.btnE.Font = new System.Drawing.Font("Impact", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnE.Location = new System.Drawing.Point(118, 19);
            this.btnE.Name = "btnE";
            this.btnE.Size = new System.Drawing.Size(50, 50);
            this.btnE.TabIndex = 3;
            this.btnE.Text = "E";
            this.btnE.UseVisualStyleBackColor = true;
            this.btnE.Click += new System.EventHandler(this.btnLetraEscolhida_Click);
            this.btnE.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Jogo_KeyPress);
            // 
            // btnR
            // 
            this.btnR.Font = new System.Drawing.Font("Impact", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnR.Location = new System.Drawing.Point(174, 19);
            this.btnR.Name = "btnR";
            this.btnR.Size = new System.Drawing.Size(50, 50);
            this.btnR.TabIndex = 4;
            this.btnR.Text = "R";
            this.btnR.UseVisualStyleBackColor = true;
            this.btnR.Click += new System.EventHandler(this.btnLetraEscolhida_Click);
            this.btnR.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Jogo_KeyPress);
            // 
            // btnT
            // 
            this.btnT.Font = new System.Drawing.Font("Impact", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnT.Location = new System.Drawing.Point(230, 19);
            this.btnT.Name = "btnT";
            this.btnT.Size = new System.Drawing.Size(50, 50);
            this.btnT.TabIndex = 5;
            this.btnT.Text = "T";
            this.btnT.UseVisualStyleBackColor = true;
            this.btnT.Click += new System.EventHandler(this.btnLetraEscolhida_Click);
            this.btnT.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Jogo_KeyPress);
            // 
            // btnA
            // 
            this.btnA.Font = new System.Drawing.Font("Impact", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnA.Location = new System.Drawing.Point(6, 75);
            this.btnA.Name = "btnA";
            this.btnA.Size = new System.Drawing.Size(50, 50);
            this.btnA.TabIndex = 6;
            this.btnA.Text = "A";
            this.btnA.UseVisualStyleBackColor = true;
            this.btnA.Click += new System.EventHandler(this.btnLetraEscolhida_Click);
            this.btnA.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Jogo_KeyPress);
            // 
            // btnP
            // 
            this.btnP.Font = new System.Drawing.Font("Impact", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnP.Location = new System.Drawing.Point(510, 19);
            this.btnP.Name = "btnP";
            this.btnP.Size = new System.Drawing.Size(50, 50);
            this.btnP.TabIndex = 11;
            this.btnP.Text = "P";
            this.btnP.UseVisualStyleBackColor = true;
            this.btnP.Click += new System.EventHandler(this.btnLetraEscolhida_Click);
            this.btnP.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Jogo_KeyPress);
            // 
            // btnO
            // 
            this.btnO.Font = new System.Drawing.Font("Impact", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnO.Location = new System.Drawing.Point(454, 19);
            this.btnO.Name = "btnO";
            this.btnO.Size = new System.Drawing.Size(50, 50);
            this.btnO.TabIndex = 10;
            this.btnO.Text = "O";
            this.btnO.UseVisualStyleBackColor = true;
            this.btnO.Click += new System.EventHandler(this.btnLetraEscolhida_Click);
            this.btnO.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Jogo_KeyPress);
            // 
            // btnI
            // 
            this.btnI.Font = new System.Drawing.Font("Impact", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnI.Location = new System.Drawing.Point(398, 19);
            this.btnI.Name = "btnI";
            this.btnI.Size = new System.Drawing.Size(50, 50);
            this.btnI.TabIndex = 9;
            this.btnI.Text = "I";
            this.btnI.UseVisualStyleBackColor = true;
            this.btnI.Click += new System.EventHandler(this.btnLetraEscolhida_Click);
            this.btnI.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Jogo_KeyPress);
            // 
            // btnU
            // 
            this.btnU.Font = new System.Drawing.Font("Impact", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnU.Location = new System.Drawing.Point(342, 19);
            this.btnU.Name = "btnU";
            this.btnU.Size = new System.Drawing.Size(50, 50);
            this.btnU.TabIndex = 8;
            this.btnU.Text = "U";
            this.btnU.UseVisualStyleBackColor = true;
            this.btnU.Click += new System.EventHandler(this.btnLetraEscolhida_Click);
            this.btnU.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Jogo_KeyPress);
            // 
            // btnY
            // 
            this.btnY.Font = new System.Drawing.Font("Impact", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnY.Location = new System.Drawing.Point(286, 19);
            this.btnY.Name = "btnY";
            this.btnY.Size = new System.Drawing.Size(50, 50);
            this.btnY.TabIndex = 7;
            this.btnY.Text = "Y";
            this.btnY.UseVisualStyleBackColor = true;
            this.btnY.Click += new System.EventHandler(this.btnLetraEscolhida_Click);
            this.btnY.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Jogo_KeyPress);
            // 
            // btnÇ
            // 
            this.btnÇ.Font = new System.Drawing.Font("Impact", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnÇ.Location = new System.Drawing.Point(510, 75);
            this.btnÇ.Name = "btnÇ";
            this.btnÇ.Size = new System.Drawing.Size(50, 50);
            this.btnÇ.TabIndex = 20;
            this.btnÇ.Text = "Ç";
            this.btnÇ.UseVisualStyleBackColor = true;
            this.btnÇ.Click += new System.EventHandler(this.btnLetraEscolhida_Click);
            this.btnÇ.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Jogo_KeyPress);
            // 
            // btnL
            // 
            this.btnL.Font = new System.Drawing.Font("Impact", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnL.Location = new System.Drawing.Point(454, 75);
            this.btnL.Name = "btnL";
            this.btnL.Size = new System.Drawing.Size(50, 50);
            this.btnL.TabIndex = 19;
            this.btnL.Text = "L";
            this.btnL.UseVisualStyleBackColor = true;
            this.btnL.Click += new System.EventHandler(this.btnLetraEscolhida_Click);
            this.btnL.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Jogo_KeyPress);
            // 
            // btnK
            // 
            this.btnK.Font = new System.Drawing.Font("Impact", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnK.Location = new System.Drawing.Point(398, 75);
            this.btnK.Name = "btnK";
            this.btnK.Size = new System.Drawing.Size(50, 50);
            this.btnK.TabIndex = 18;
            this.btnK.Text = "K";
            this.btnK.UseVisualStyleBackColor = true;
            this.btnK.Click += new System.EventHandler(this.btnLetraEscolhida_Click);
            this.btnK.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Jogo_KeyPress);
            // 
            // btnJ
            // 
            this.btnJ.Font = new System.Drawing.Font("Impact", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnJ.Location = new System.Drawing.Point(342, 75);
            this.btnJ.Name = "btnJ";
            this.btnJ.Size = new System.Drawing.Size(50, 50);
            this.btnJ.TabIndex = 17;
            this.btnJ.Text = "J";
            this.btnJ.UseVisualStyleBackColor = true;
            this.btnJ.Click += new System.EventHandler(this.btnLetraEscolhida_Click);
            this.btnJ.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Jogo_KeyPress);
            // 
            // btnH
            // 
            this.btnH.Font = new System.Drawing.Font("Impact", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnH.Location = new System.Drawing.Point(286, 75);
            this.btnH.Name = "btnH";
            this.btnH.Size = new System.Drawing.Size(50, 50);
            this.btnH.TabIndex = 16;
            this.btnH.Text = "H";
            this.btnH.UseVisualStyleBackColor = true;
            this.btnH.Click += new System.EventHandler(this.btnLetraEscolhida_Click);
            this.btnH.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Jogo_KeyPress);
            // 
            // btnG
            // 
            this.btnG.Font = new System.Drawing.Font("Impact", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnG.Location = new System.Drawing.Point(230, 75);
            this.btnG.Name = "btnG";
            this.btnG.Size = new System.Drawing.Size(50, 50);
            this.btnG.TabIndex = 15;
            this.btnG.Text = "G";
            this.btnG.UseVisualStyleBackColor = true;
            this.btnG.Click += new System.EventHandler(this.btnLetraEscolhida_Click);
            this.btnG.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Jogo_KeyPress);
            // 
            // btnF
            // 
            this.btnF.Font = new System.Drawing.Font("Impact", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnF.Location = new System.Drawing.Point(174, 75);
            this.btnF.Name = "btnF";
            this.btnF.Size = new System.Drawing.Size(50, 50);
            this.btnF.TabIndex = 14;
            this.btnF.Text = "F";
            this.btnF.UseVisualStyleBackColor = true;
            this.btnF.Click += new System.EventHandler(this.btnLetraEscolhida_Click);
            this.btnF.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Jogo_KeyPress);
            // 
            // btnD
            // 
            this.btnD.Font = new System.Drawing.Font("Impact", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnD.Location = new System.Drawing.Point(118, 75);
            this.btnD.Name = "btnD";
            this.btnD.Size = new System.Drawing.Size(50, 50);
            this.btnD.TabIndex = 13;
            this.btnD.Text = "D";
            this.btnD.UseVisualStyleBackColor = true;
            this.btnD.Click += new System.EventHandler(this.btnLetraEscolhida_Click);
            this.btnD.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Jogo_KeyPress);
            // 
            // btnS
            // 
            this.btnS.Font = new System.Drawing.Font("Impact", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnS.Location = new System.Drawing.Point(62, 75);
            this.btnS.Name = "btnS";
            this.btnS.Size = new System.Drawing.Size(50, 50);
            this.btnS.TabIndex = 12;
            this.btnS.Text = "S";
            this.btnS.UseVisualStyleBackColor = true;
            this.btnS.Click += new System.EventHandler(this.btnLetraEscolhida_Click);
            this.btnS.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Jogo_KeyPress);
            // 
            // btnM
            // 
            this.btnM.Font = new System.Drawing.Font("Impact", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnM.Location = new System.Drawing.Point(398, 131);
            this.btnM.Name = "btnM";
            this.btnM.Size = new System.Drawing.Size(50, 50);
            this.btnM.TabIndex = 27;
            this.btnM.Text = "M";
            this.btnM.UseVisualStyleBackColor = true;
            this.btnM.Click += new System.EventHandler(this.btnLetraEscolhida_Click);
            this.btnM.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Jogo_KeyPress);
            // 
            // btnN
            // 
            this.btnN.Font = new System.Drawing.Font("Impact", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnN.Location = new System.Drawing.Point(342, 131);
            this.btnN.Name = "btnN";
            this.btnN.Size = new System.Drawing.Size(50, 50);
            this.btnN.TabIndex = 26;
            this.btnN.Text = "N";
            this.btnN.UseVisualStyleBackColor = true;
            this.btnN.Click += new System.EventHandler(this.btnLetraEscolhida_Click);
            this.btnN.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Jogo_KeyPress);
            // 
            // btnB
            // 
            this.btnB.Font = new System.Drawing.Font("Impact", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnB.Location = new System.Drawing.Point(286, 131);
            this.btnB.Name = "btnB";
            this.btnB.Size = new System.Drawing.Size(50, 50);
            this.btnB.TabIndex = 25;
            this.btnB.Text = "B";
            this.btnB.UseVisualStyleBackColor = true;
            this.btnB.Click += new System.EventHandler(this.btnLetraEscolhida_Click);
            this.btnB.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Jogo_KeyPress);
            // 
            // btnV
            // 
            this.btnV.Font = new System.Drawing.Font("Impact", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnV.Location = new System.Drawing.Point(230, 131);
            this.btnV.Name = "btnV";
            this.btnV.Size = new System.Drawing.Size(50, 50);
            this.btnV.TabIndex = 24;
            this.btnV.Text = "V";
            this.btnV.UseVisualStyleBackColor = true;
            this.btnV.Click += new System.EventHandler(this.btnLetraEscolhida_Click);
            this.btnV.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Jogo_KeyPress);
            // 
            // btnC
            // 
            this.btnC.Font = new System.Drawing.Font("Impact", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnC.Location = new System.Drawing.Point(174, 131);
            this.btnC.Name = "btnC";
            this.btnC.Size = new System.Drawing.Size(50, 50);
            this.btnC.TabIndex = 23;
            this.btnC.Text = "C";
            this.btnC.UseVisualStyleBackColor = true;
            this.btnC.Click += new System.EventHandler(this.btnLetraEscolhida_Click);
            this.btnC.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Jogo_KeyPress);
            // 
            // btnX
            // 
            this.btnX.Font = new System.Drawing.Font("Impact", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnX.Location = new System.Drawing.Point(118, 131);
            this.btnX.Name = "btnX";
            this.btnX.Size = new System.Drawing.Size(50, 50);
            this.btnX.TabIndex = 22;
            this.btnX.Text = "X";
            this.btnX.UseVisualStyleBackColor = true;
            this.btnX.Click += new System.EventHandler(this.btnLetraEscolhida_Click);
            this.btnX.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Jogo_KeyPress);
            // 
            // btnZ
            // 
            this.btnZ.Font = new System.Drawing.Font("Impact", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnZ.Location = new System.Drawing.Point(62, 131);
            this.btnZ.Name = "btnZ";
            this.btnZ.Size = new System.Drawing.Size(50, 50);
            this.btnZ.TabIndex = 21;
            this.btnZ.Text = "Z";
            this.btnZ.UseVisualStyleBackColor = true;
            this.btnZ.Click += new System.EventHandler(this.btnLetraEscolhida_Click);
            this.btnZ.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Jogo_KeyPress);
            // 
            // grbLetras
            // 
            this.grbLetras.Controls.Add(this.btnG);
            this.grbLetras.Controls.Add(this.btnM);
            this.grbLetras.Controls.Add(this.btnQ);
            this.grbLetras.Controls.Add(this.btnN);
            this.grbLetras.Controls.Add(this.btnW);
            this.grbLetras.Controls.Add(this.btnB);
            this.grbLetras.Controls.Add(this.btnE);
            this.grbLetras.Controls.Add(this.btnV);
            this.grbLetras.Controls.Add(this.btnR);
            this.grbLetras.Controls.Add(this.btnC);
            this.grbLetras.Controls.Add(this.btnT);
            this.grbLetras.Controls.Add(this.btnX);
            this.grbLetras.Controls.Add(this.btnA);
            this.grbLetras.Controls.Add(this.btnZ);
            this.grbLetras.Controls.Add(this.btnY);
            this.grbLetras.Controls.Add(this.btnÇ);
            this.grbLetras.Controls.Add(this.btnU);
            this.grbLetras.Controls.Add(this.btnL);
            this.grbLetras.Controls.Add(this.btnI);
            this.grbLetras.Controls.Add(this.btnK);
            this.grbLetras.Controls.Add(this.btnO);
            this.grbLetras.Controls.Add(this.btnJ);
            this.grbLetras.Controls.Add(this.btnP);
            this.grbLetras.Controls.Add(this.btnH);
            this.grbLetras.Controls.Add(this.btnS);
            this.grbLetras.Controls.Add(this.btnD);
            this.grbLetras.Controls.Add(this.btnF);
            this.grbLetras.Location = new System.Drawing.Point(208, 469);
            this.grbLetras.Name = "grbLetras";
            this.grbLetras.Size = new System.Drawing.Size(565, 189);
            this.grbLetras.TabIndex = 28;
            this.grbLetras.TabStop = false;
            // 
            // lblPalavraDescobrir
            // 
            this.lblPalavraDescobrir.AutoSize = true;
            this.lblPalavraDescobrir.Font = new System.Drawing.Font("Baskerville Old Face", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPalavraDescobrir.Location = new System.Drawing.Point(201, 393);
            this.lblPalavraDescobrir.Name = "lblPalavraDescobrir";
            this.lblPalavraDescobrir.Size = new System.Drawing.Size(0, 73);
            this.lblPalavraDescobrir.TabIndex = 29;
            // 
            // timerContagem
            // 
            this.timerContagem.Interval = 1000;
            this.timerContagem.Tick += new System.EventHandler(this.timerContagem_Tick);
            // 
            // lblPrepara
            // 
            this.lblPrepara.AutoSize = true;
            this.lblPrepara.BackColor = System.Drawing.Color.Transparent;
            this.lblPrepara.Font = new System.Drawing.Font("Baskerville Old Face", 200F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrepara.Location = new System.Drawing.Point(311, 104);
            this.lblPrepara.Name = "lblPrepara";
            this.lblPrepara.Size = new System.Drawing.Size(260, 304);
            this.lblPrepara.TabIndex = 30;
            this.lblPrepara.Text = "3";
            this.lblPrepara.Visible = false;
            // 
            // btnIniciar
            // 
            this.btnIniciar.Font = new System.Drawing.Font("Algerian", 46F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIniciar.Location = new System.Drawing.Point(308, 162);
            this.btnIniciar.Name = "btnIniciar";
            this.btnIniciar.Size = new System.Drawing.Size(263, 212);
            this.btnIniciar.TabIndex = 31;
            this.btnIniciar.Text = "Iniciar";
            this.btnIniciar.UseVisualStyleBackColor = true;
            this.btnIniciar.Click += new System.EventHandler(this.btnIniciar_Click);
            // 
            // btnMostrarDica
            // 
            this.btnMostrarDica.Enabled = false;
            this.btnMostrarDica.Font = new System.Drawing.Font("Baskerville Old Face", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMostrarDica.Location = new System.Drawing.Point(12, 104);
            this.btnMostrarDica.Name = "btnMostrarDica";
            this.btnMostrarDica.Size = new System.Drawing.Size(97, 58);
            this.btnMostrarDica.TabIndex = 32;
            this.btnMostrarDica.Text = "Mostrar Dica:";
            this.btnMostrarDica.UseVisualStyleBackColor = true;
            this.btnMostrarDica.Click += new System.EventHandler(this.btnMostrarDica_Click);
            // 
            // lblMostraDica
            // 
            this.lblMostraDica.AutoSize = true;
            this.lblMostraDica.Font = new System.Drawing.Font("Baskerville Old Face", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMostraDica.Location = new System.Drawing.Point(115, 120);
            this.lblMostraDica.Name = "lblMostraDica";
            this.lblMostraDica.Size = new System.Drawing.Size(0, 24);
            this.lblMostraDica.TabIndex = 33;
            // 
            // lblLetrasErradas
            // 
            this.lblLetrasErradas.AutoSize = true;
            this.lblLetrasErradas.Font = new System.Drawing.Font("Baskerville Old Face", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLetrasErradas.Location = new System.Drawing.Point(12, 174);
            this.lblLetrasErradas.Name = "lblLetrasErradas";
            this.lblLetrasErradas.Size = new System.Drawing.Size(126, 18);
            this.lblLetrasErradas.TabIndex = 35;
            this.lblLetrasErradas.Text = "Letras Erradas: ";
            // 
            // pcbTerror
            // 
            this.pcbTerror.Location = new System.Drawing.Point(0, 0);
            this.pcbTerror.Margin = new System.Windows.Forms.Padding(0);
            this.pcbTerror.Name = "pcbTerror";
            this.pcbTerror.Size = new System.Drawing.Size(1024, 768);
            this.pcbTerror.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbTerror.TabIndex = 37;
            this.pcbTerror.TabStop = false;
            // 
            // lsbLetrasErradas
            // 
            this.lsbLetrasErradas.FormattingEnabled = true;
            this.lsbLetrasErradas.Location = new System.Drawing.Point(13, 196);
            this.lsbLetrasErradas.Name = "lsbLetrasErradas";
            this.lsbLetrasErradas.Size = new System.Drawing.Size(120, 173);
            this.lsbLetrasErradas.TabIndex = 38;
            // 
            // pcbTerrorEsconder
            // 
            this.pcbTerrorEsconder.BackColor = System.Drawing.SystemColors.Control;
            this.pcbTerrorEsconder.Location = new System.Drawing.Point(0, 0);
            this.pcbTerrorEsconder.Margin = new System.Windows.Forms.Padding(0);
            this.pcbTerrorEsconder.Name = "pcbTerrorEsconder";
            this.pcbTerrorEsconder.Size = new System.Drawing.Size(1024, 768);
            this.pcbTerrorEsconder.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbTerrorEsconder.TabIndex = 39;
            this.pcbTerrorEsconder.TabStop = false;
            // 
            // grpTentativas
            // 
            this.grpTentativas.Controls.Add(this.label2);
            this.grpTentativas.Controls.Add(this.lblTentativas);
            this.grpTentativas.Location = new System.Drawing.Point(577, 12);
            this.grpTentativas.Name = "grpTentativas";
            this.grpTentativas.Size = new System.Drawing.Size(419, 362);
            this.grpTentativas.TabIndex = 40;
            this.grpTentativas.TabStop = false;
            // 
            // lblTentativas
            // 
            this.lblTentativas.AutoSize = true;
            this.lblTentativas.BackColor = System.Drawing.Color.Transparent;
            this.lblTentativas.Font = new System.Drawing.Font("Baskerville Old Face", 150F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTentativas.Location = new System.Drawing.Point(116, 92);
            this.lblTentativas.Name = "lblTentativas";
            this.lblTentativas.Size = new System.Drawing.Size(194, 228);
            this.lblTentativas.TabIndex = 41;
            this.lblTentativas.Text = "6";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Baskerville Old Face", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(52, 16);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(319, 73);
            this.label2.TabIndex = 42;
            this.label2.Text = "Tentativas:";
            // 
            // Jogo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1008, 730);
            this.Controls.Add(this.grpTentativas);
            this.Controls.Add(this.btnIniciar);
            this.Controls.Add(this.lblPrepara);
            this.Controls.Add(this.lsbLetrasErradas);
            this.Controls.Add(this.lblLetrasErradas);
            this.Controls.Add(this.lblMostraDica);
            this.Controls.Add(this.btnMostrarDica);
            this.Controls.Add(this.lblPalavraDescobrir);
            this.Controls.Add(this.grbLetras);
            this.Controls.Add(this.lblContagem);
            this.Controls.Add(this.pcbTerror);
            this.Controls.Add(this.pcbTerrorEsconder);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Jogo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Jogo";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Jogo_FormClosed);
            this.Load += new System.EventHandler(this.Jogo_Load);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Jogo_KeyPress);
            this.grbLetras.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pcbTerror)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbTerrorEsconder)).EndInit();
            this.grpTentativas.ResumeLayout(false);
            this.grpTentativas.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblContagem;
        private System.Windows.Forms.Button btnQ;
        private System.Windows.Forms.Button btnW;
        private System.Windows.Forms.Button btnE;
        private System.Windows.Forms.Button btnR;
        private System.Windows.Forms.Button btnT;
        private System.Windows.Forms.Button btnA;
        private System.Windows.Forms.Button btnP;
        private System.Windows.Forms.Button btnO;
        private System.Windows.Forms.Button btnI;
        private System.Windows.Forms.Button btnU;
        private System.Windows.Forms.Button btnY;
        private System.Windows.Forms.Button btnÇ;
        private System.Windows.Forms.Button btnL;
        private System.Windows.Forms.Button btnK;
        private System.Windows.Forms.Button btnJ;
        private System.Windows.Forms.Button btnH;
        private System.Windows.Forms.Button btnG;
        private System.Windows.Forms.Button btnF;
        private System.Windows.Forms.Button btnD;
        private System.Windows.Forms.Button btnS;
        private System.Windows.Forms.Button btnM;
        private System.Windows.Forms.Button btnN;
        private System.Windows.Forms.Button btnB;
        private System.Windows.Forms.Button btnV;
        private System.Windows.Forms.Button btnC;
        private System.Windows.Forms.Button btnX;
        private System.Windows.Forms.Button btnZ;
        private System.Windows.Forms.GroupBox grbLetras;
        private System.Windows.Forms.Label lblPalavraDescobrir;
        private System.Windows.Forms.Timer timerContagem;
        private System.Windows.Forms.Label lblPrepara;
        private System.Windows.Forms.Button btnIniciar;
        private System.Windows.Forms.Button btnMostrarDica;
        private System.Windows.Forms.Label lblMostraDica;
        private System.Windows.Forms.Label lblLetrasErradas;
        private System.Windows.Forms.PictureBox pcbTerror;
        private System.Windows.Forms.ListBox lsbLetrasErradas;
        private System.Windows.Forms.PictureBox pcbTerrorEsconder;
        private System.Windows.Forms.GroupBox grpTentativas;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblTentativas;

    }
}