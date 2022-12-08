using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Jogo_Da_Forca
{
    public partial class EscolhaTema : Form
    {
        public EscolhaTema()
        {
            InitializeComponent();
        }

        private void EscolhaTema_Load(object sender, EventArgs e)
        {
            Temas temas = new Temas();

            if (temas.CarregarTemas())
            {
                Button[] opcoes = new Button[temas.Tema.Length];
                bool autoS = false;
                int i;
                for (i = 0; temas.Tema[i] != null; i++)
                {
                    opcoes[i] = new Button();
                    opcoes[i].Name = temas.CodigoTema[i].ToString();
                    opcoes[i].Size = new System.Drawing.Size(259, 37);
                    opcoes[i].TabIndex = i;
                    opcoes[i].UseVisualStyleBackColor = true;
                    opcoes[i].Text = temas.Tema[i];
                    opcoes[i].Click += new System.EventHandler(this.btnEscolheuTema_Click);
                    if (Height <= 350)
                        this.Height += 37;
                    tlpOpcoes.Controls.Add(opcoes[i], 0, 0);
                    if (tlpOpcoes.Height <= 350)
                        tlpOpcoes.Height += 37;
                    else if (!autoS)
                        autoS = tlpOpcoes.AutoScroll = true;

                    tlpOpcoes.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
                }
                tlpOpcoes.RowCount = i + 1;
            }
            else
            {
                MessageBox.Show("Não tem temas cadastrados! Cadastre temas e Palavras!");
                Close();
            }
        }

        private void btnEscolheuTema_Click(object sender, EventArgs e)
        {
            Jogo jogo = new Jogo();
            jogo.codigoTema = Convert.ToInt32(((Button)sender).Name);
            this.Hide();
            jogo.ShowDialog();
            this.Close();
        }
    }
}
