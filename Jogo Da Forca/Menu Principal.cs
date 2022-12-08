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

namespace Jogo_Da_Forca
{
    public partial class Menu_Principal : Form
    {
        SoundPlayer musica = new SoundPlayer(@"The_Exorcist.wav");

        public Menu_Principal()
        {
            InitializeComponent();
        }

        private void Menu_Principal_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void btnCadTemas_Click(object sender, EventArgs e)
        {
            CadastroTemas cadTemas = new CadastroTemas();
            this.Hide();
            cadTemas.ShowDialog();
            this.Show();
        }

        private void btnJogar_Click(object sender, EventArgs e)
        {
            EscolhaTema escolhaTema = new EscolhaTema();
            this.Hide();
            escolhaTema.ShowDialog();
            this.Show();
        }

        private void btnCadPalavras_Click(object sender, EventArgs e)
        {
            Cadastrar_Palavras cadPalavras = new Cadastrar_Palavras();
            this.Hide();
            cadPalavras.ShowDialog();
            this.Show();
        }

        private void btnRecordes_Click(object sender, EventArgs e)
        {
            Recordes records = new Recordes();
            this.Hide();
            records.ShowDialog();
            this.Show();
        }

        private void Menu_Principal_Load(object sender, EventArgs e)
        {

        }

        private void btnAbout_Click(object sender, EventArgs e)
        {
            About sobre = new About();
            this.Hide();
            sobre.ShowDialog();
            this.Show();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnTocar_Click(object sender, EventArgs e)
        {
            musica.Play();
        }

        private void btnParar_Click(object sender, EventArgs e)
        {
            musica.Stop();
        }
    }
}
