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
    public partial class RegistraRecorde : Form
    {
        Records recorde = new Records();
        public int codigoPalavra, tempo;

        public RegistraRecorde()
        {
            InitializeComponent();
        }

        private void RegistraRecorde_Load(object sender, EventArgs e)
        {
            //Não funciona colocar: recorde.CodigoRecord = recorde.TempoRecord = recorde.CodPalavra = new int[1];
            //Porque utilizam o mesmo endereçamento na memoria ram acho!
            //se altera o tempoRecord altera o codigoRecord e o codPalavra
            recorde.CodigoRecord = new int[1];
            recorde.TempoRecord = new int[1];
            recorde.CodPalavra = new int[1];
            recorde.NomeJogadorRecord = new string[1];
            lblPalavra.Text += recorde.BuscarPalavra(codigoPalavra);
            lblTempo.Text += tempo + " segundos";
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            int qtde;
            recorde.CodigoRecord[0] = ((new Records()).CarregarRecords(out qtde)) ? qtde : 0;
            recorde.CodPalavra[0] = codigoPalavra;
            recorde.TempoRecord[0] = tempo;

            if (txtNome.Text.Trim().Length > 0)
            {
                recorde.NomeJogadorRecord[0] = txtNome.Text.Trim();
                if (recorde.SalvarRecords())
                {
                    MessageBox.Show("Conseguiu salvar");
                    this.Close();
                }
                else
                    MessageBox.Show("Não salvou");
            }
            else
                MessageBox.Show("Escreva seu nome");
        }
    }
}
