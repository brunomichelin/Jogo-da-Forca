using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Jogo_Da_Forca
{
    public partial class Cadastrar_Palavras : Form
    {
        Temas temas = new Temas();
        Palavras palavras = new Palavras();
        int proximoIndice;

        public Cadastrar_Palavras()
        {
            InitializeComponent();
        }

        private void Cadastrar_Palavras_Load(object sender, EventArgs e)
        {
            CarregarTemasCombo();
            CarregarPalavrasList();
        }

        private void CarregarPalavrasList()
        {
            int qtdPalavras;
            lsbPalavras.Items.Clear();
            if (palavras.CarregarPalavras(true, -1, out qtdPalavras))
                ColocarDadosListBox(qtdPalavras);
            proximoIndice = lsbPalavras.Items.Count;
        }

        private void ColocarDadosListBox(int qtd)
        {
            for (int i = 0; i < qtd; i++)
                if (ProcurarIndiceTemas(palavras.CodTema[i]) != -1)
                    lsbPalavras.Items.Add(palavras.CodigoPalavra[i] + " | " +
                        palavras.Palavra[i] + " | " + palavras.Dica[i] + " | " +
                        temas.Tema[ProcurarIndiceTemas(palavras.CodTema[i])]);
                else
                {
                    if (MessageBox.Show("Não existe mais o tema da palavra: " + palavras.Palavra[i] + ". Deseja apagar essa palavra?", "Erro de falta de tema", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        DeletarPalavra(i);
                    this.Close();
                }
        }

        private int ProcurarIndiceTemas(int codigoTema)
        {
            for (int i = 0; i < temas.CodigoTema.Length; i++)
                if (codigoTema == temas.CodigoTema[i])
                    return i;
            return -1;
        }

        private void CarregarTemasCombo()
        {
            cmbTemas.Items.Clear();
            if (temas.CarregarTemas())
                for (int i = 0; temas.Tema[i] != null; i++)
                    cmbTemas.Items.Add(temas.Tema[i]);
        }

        private void btnGravarPalavra_Click(object sender, EventArgs e)
        {
            if (!ValidarCodigoPalavra(0) || !ValidarPalavra(0) ||
                !ValidarDica() || !ValidarCmbTema())
                return;

            int qtde;
            palavras.CarregarPalavras(true, -1, out qtde);

            palavras.CodigoPalavra[qtde] = int.Parse(txtCodPalavra.Text.Trim());
            palavras.Palavra[qtde] = txtPalavra.Text.Trim().ToUpper();
            palavras.Dica[qtde] = txtDica.Text.Trim().ToUpper();
            palavras.CodTema[qtde] = ProcurarCodigoTemas(cmbTemas.Text);
            TentarSalvar();
            CarregarPalavrasList();
        }

        private int ProcurarCodigoTemas(string tema)
        {
            for (int i = 0; i < temas.CodigoTema.Length; i++)
                if (tema == temas.Tema[i])
                    return temas.CodigoTema[i];
            return -1;
        }

        private void TentarSalvar()
        {
            MessageBox.Show("Gravado " + ((palavras.SalvarPalavras()) ? "com" : "sem") + " sucesso!");
        }

        private bool ValidarDica()
        {
            epErros.Clear();
            if (txtDica.Text.Trim().ToUpper().Length == 0)
            {
                epErros.SetError(txtDica, "Escreva uma Dica!");
                return false;
            }
            return true;
        }

        private bool ValidarPalavra(int tipo)
        {
            epErros.Clear();
            if (txtPalavra.Text.Trim().ToUpper().Length == 0)
            {
                epErros.SetError(txtPalavra, "Escreva uma Palavra!");
                return false;
            }
            else
            {
                int i = 0;
                foreach (string item in palavras.Palavra)
                    if (tipo == 0 && item == txtPalavra.Text.Trim().ToUpper() &&
                        ProcurarCodigoTemas(cmbTemas.Text) == palavras.CodTema[i++])
                    {
                        epErros.SetError(txtPalavra, "Já existe esta Palavra" +
                            "nesse tema!");
                        return false;
                    }
            }
            return true;
        }

        private bool ValidarCodigoPalavra(int tipo)
        {
            epErros.Clear();
            int valor;
            if (int.TryParse(txtCodPalavra.Text.Trim(), out valor) && valor > -1)
            {
                foreach (int item in palavras.CodigoPalavra)
                    if (item == int.Parse(txtCodPalavra.Text))
                    {
                        if (tipo == 0 && ProcurarList(int.Parse
                            (txtCodPalavra.Text)) != -1)
                        {
                            epErros.SetError(txtCodPalavra, "Já existe uma " +
                                "palavra com esse código!");
                            return false;
                        }
                        else
                            return true;
                    }
                return true;
            }
            epErros.SetError(txtCodPalavra, "Escreva um código válido " +
                "e superior ou igual a zero!");
            return false;
        }

        private int ProcurarList(int codigo)
        {
            int indice = 0;
            foreach (string item in lsbPalavras.Items)
                if (int.Parse(item.Substring(0, item.IndexOf('|') - 1)) == codigo)
                    return indice;
                else
                    indice++;
            return -1;
        }

        private void btnAlterarPalavra_Click(object sender, EventArgs e)
        {
            if (lsbPalavras.SelectedIndex != -1)
            {
                int qtde;
                palavras.CarregarPalavras(true, -1, out qtde);

                if (ValidarPalavra(1) &&
                    ValidarDica() && ValidarCmbTema())
                    AlterarPalavra(lsbPalavras.SelectedIndex,
                         int.Parse(lsbPalavras.Text.Substring(0, lsbPalavras.Text.IndexOf('|'))));
            }
            else if (ValidarCodigoPalavra(1) && ValidarPalavra(1) &&
                ValidarDica() && ValidarCmbTema())
            {
                int qtde;
                palavras.CarregarPalavras(true, -1, out qtde);

                int indice = (ProcurarList(int.Parse(txtCodPalavra.Text.Trim())));
                if (indice == -1)
                {
                    MessageBox.Show("Não tem Palavra com esse código!");
                    return;
                }
                AlterarPalavra(indice, int.Parse(txtCodPalavra.Text.Trim()));
            }
            else if (txtCodPalavra.Text.Trim().Length == 0)
                MessageBox.Show("Escolha uma Palavra para alterar ou " +
                    "escreva o Código da palavra!");
        }

        private void AlterarPalavra(int indice, int codigo)
        {
            palavras.CodigoPalavra[indice] = codigo;
            palavras.Palavra[indice] = txtPalavra.Text.Trim().ToUpper();
            palavras.Dica[indice] = txtDica.Text.Trim().ToUpper();
            palavras.CodTema[indice] = ProcurarCodigoTemas(cmbTemas.Text);

            TentarSalvar();
            CarregarPalavrasList();
        }

        private bool ValidarCmbTema()
        {
            epErros.Clear();
            if (cmbTemas.SelectedIndex == -1)
            {
                epErros.SetError(cmbTemas, "Escolha um tema para a Palavra!");
                return false;
            }
            return true;
        }

        private void btnNovaPalavra_Click(object sender, EventArgs e)
        {
            txtCodPalavra.Text = txtPalavra.Text = txtDica.Text = "";
            cmbTemas.SelectedIndex = lsbPalavras.SelectedIndex = -1;
        }

        private void btnDeletarPalavra_Click(object sender, EventArgs e)
        {
            if (lsbPalavras.SelectedIndex != -1)
                DeletarPalavra(lsbPalavras.SelectedIndex);
            else if (ValidarCodigoPalavra(1))
            {
                int indice = (ProcurarList(int.Parse(txtCodPalavra.Text.Trim())));
                if (indice == -1)
                {
                    MessageBox.Show("Não tem Palavra com esse código!");
                    return;
                }
                DeletarPalavra(indice);
            }
            else
                MessageBox.Show("Escolha uma Palavra para deletar!");
        }

        private void DeletarPalavra(int posicao)
        {
            if (MessageBox.Show("Tem certeza que deseja Deletar esta Palavra?", "Deletar Palavra do Jogo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int qtde;
                palavras.CarregarPalavras(true, -1, out qtde);
                int h = 0, qtd;
                Records records = new Records();
                if (records.CarregarRecords(out qtd))
                    foreach (int item in records.CodPalavra)
                        if (item == palavras.CodigoPalavra[posicao] &&
                            records.NomeJogadorRecord[h++] != null)
                        {
                            MessageBox.Show("Você não pode deletar esta " +
                            "Palavra porque já existe recordes nela, delete os " +
                            "recordes dessa palavra primeiro!");
                            return;
                        }

                for (int i = 0, j = posicao; i < palavras.CodigoPalavra.Length - 1; i++)
                    if (j < palavras.CodigoPalavra.Length - 1)
                    {
                        palavras.CodigoPalavra[posicao + i] = palavras.CodigoPalavra[++j];
                        palavras.Palavra[posicao + i] = palavras.Palavra[j];
                        palavras.Dica[posicao + i] = palavras.Dica[j];
                        palavras.CodTema[posicao + i] = palavras.CodTema[j];
                    }
                TentarSalvar();
                CarregarPalavrasList();
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lsbPalavras_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsbPalavras.SelectedIndex != -1)
            {
                txtCodPalavra.Text = palavras.CodigoPalavra[lsbPalavras.SelectedIndex].ToString();
                txtPalavra.Text = palavras.Palavra[lsbPalavras.SelectedIndex];
                txtDica.Text = palavras.Dica[lsbPalavras.SelectedIndex];
                cmbTemas.SelectedIndex = ProcurarIndiceTemas(palavras.CodTema[lsbPalavras.SelectedIndex]);
            }
        }

        private void cmbTemas_SelectedIndexChanged(object sender, EventArgs e)
        {
            lsbPalavras.Items.Clear();
            int qtdPalavras = 0;

            proximoIndice = 0;

            if (cmbTemas.SelectedIndex != -1)
                palavras.CarregarPalavras(false, temas.CodigoTema[cmbTemas.SelectedIndex], out qtdPalavras);

            ColocarDadosListBox(qtdPalavras);
        }
    }
}
