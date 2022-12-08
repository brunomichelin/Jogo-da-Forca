using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;

namespace Jogo_Da_Forca
{
    public partial class Jogo : Form
    {
        public Jogo()
        {
            InitializeComponent();
        }

        SoundPlayer musicaTema = new SoundPlayer(@"The_Exorcist.wav");
        Button[] letras;
        public int codigoTema, codigoPalavraSorteada;
        bool tempoPrepara = false, errou = false;
        int segundos = 0, segundosTerror = 0, imagensTerror = 5;
        string palavraSorteada, dicaSorteada;

        private void Jogo_Load(object sender, EventArgs e)
        {
            Button[] letrasAUX = {btnA, btnB, btnC, btnÇ, btnD, btnE, btnF,
            btnG, btnH, btnI, btnJ, btnK, btnL, btnM, btnN, btnO, btnP,
            btnQ, btnR, btnS, btnT, btnU, btnV, btnW, btnX, btnY, btnZ};

            musicaTema.Play();

            letras = letrasAUX;
            Random random = new Random();
            Palavras palavras = new Palavras();
            grbLetras.Enabled = false;
            int qtd = 0;

            if (palavras.CarregarPalavras(false, codigoTema, out qtd))
            {
                for (int i = 0; i < qtd; i++)
                {
                    int numeroSorteado = random.Next(0, qtd);
                    codigoPalavraSorteada = palavras.CodigoPalavra[numeroSorteado];
                    palavraSorteada = palavras.Palavra[numeroSorteado].Replace(" ", "");
                    dicaSorteada = palavras.Dica[numeroSorteado];
                }
            }
            else
            {
                MessageBox.Show("Não tem Palavras cadastradas. Não dá para jogar!");
                this.Close();
                return;
            }

            if (qtd == 0)
            {
                MessageBox.Show("Não tem Palavras cadastradas neste Tema! Cadastre pelo menos uma para poder jogar!");
                this.Close();
                return;
            }

            for (int i = 0; i < palavraSorteada.Length; i++)
                if (i + 1 == palavraSorteada.Length)
                    lblPalavraDescobrir.Text += "_";
                else
                    lblPalavraDescobrir.Text += "_ ";
        }

        private void timerContagem_Tick(object sender, EventArgs e)
        {
            if (tempoPrepara)
                if (++segundos == 3)
                {
                    segundos = 0;
                    tempoPrepara = false;
                    lblPrepara.Visible = false;
                    btnMostrarDica.Enabled = true;
                    grbLetras.Enabled = true;
                    btnQ.Select();
                }
                else
                    lblPrepara.Text = (Convert.ToInt32(lblPrepara.Text) - 1).ToString();
            else
                lblContagem.Text = (++segundos).ToString();

            if (errou && ++segundosTerror > 2)
            {
                musicaTema.Play();
                pcbTerror.SendToBack();
                pcbTerror.ImageLocation = "";
                segundosTerror = 0;
                errou = false;
                if (imagensTerror == -1)
                {
                    MessageBox.Show("Você Perdeu!!!");
                    this.Close();
                }
            }

            if (segundos >= 100)
            {
                timerContagem.Stop();
                MessageBox.Show("Você Perdeu!");
            }
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            tempoPrepara = true;
            lblPrepara.Visible = true;
            btnIniciar.Visible = false;
            timerContagem.Start();
        }

        private void btnLetraEscolhida_Click(object sender, EventArgs e)
        {
            string letraEscolhida = ((Button)sender).Text;
            VerificaLetra(letraEscolhida);
            ((Button)sender).Enabled = false;
        }

        private void Jogo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (grbLetras.Enabled)
            {
                string letraEscolhida = e.KeyChar.ToString().ToUpper();
                VerificaLetra(letraEscolhida);
                string letrabtn;
                for (int i = 0; i < letras.Length; i++)
                    if ((letrabtn = letras[i].Name[3].ToString()) == letraEscolhida)
                        letras[i].Enabled = false;
            }
        }

        private void VerificaLetra(string letraEscolhida)
        {
            if (palavraSorteada.IndexOf(letraEscolhida) == -1 &&
                lsbLetrasErradas.Items.IndexOf(letraEscolhida) == -1)
            {
                lsbLetrasErradas.Items.Add(letraEscolhida);
                //Imagens de errou, som de errou e etc...
                lblContagem.Text = (segundos += 10).ToString();
                SoundPlayer musica = new SoundPlayer(@"musicaTerror0.wav");
                musica.Load();
                pcbTerror.BringToFront();
                pcbTerror.ImageLocation = @"fotoTerror" + imagensTerror-- + ".jpg";
                musica.Play();
                errou = true;
                lblTentativas.Text = (imagensTerror + 1).ToString();
                return;
            }

            for (int i = 0; i < palavraSorteada.Length; i++)
                if (palavraSorteada[i].Equals(Convert.ToChar(letraEscolhida)))
                {
                    lblPalavraDescobrir.Text = lblPalavraDescobrir.Text.Insert(i * 2, palavraSorteada[i].ToString());
                    lblPalavraDescobrir.Text = lblPalavraDescobrir.Text.Remove((i * 2) + 1, 1);
                }

            if (lblPalavraDescobrir.Text.Replace(" ", "") == palavraSorteada)
            {
                timerContagem.Stop();
                MessageBox.Show("Parabéns!!!\nVocê venceu o MAL!");
                RegistraRecorde regRec = new RegistraRecorde();
                regRec.codigoPalavra = codigoPalavraSorteada;
                regRec.tempo = segundos;
                this.Hide();
                regRec.ShowDialog();
                this.Close();
            }
        }

        private void btnMostrarDica_Click(object sender, EventArgs e)
        {
            lblContagem.Text = (segundos += 10).ToString();
            btnMostrarDica.Enabled = false;
            lblMostraDica.Text = dicaSorteada;
            foreach (Button item in letras)
                if (item.Enabled)
                {
                    item.Select();
                    break;
                }
        }

        private void Jogo_FormClosed(object sender, FormClosedEventArgs e)
        {
            timerContagem.Stop();
        }
    }
}
