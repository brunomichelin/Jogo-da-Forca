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
    public partial class CadastroTemas : Form
    {
        Temas temas = new Temas();
        int proximoIndice;

        public CadastroTemas()
        {
            InitializeComponent();
        }

        private void CarregarTemasList()
        {
            lsbTemasCads.Items.Clear();
            if (temas.CarregarTemas())
                for (int i = 0; temas.Tema[i] != null; i++)
                    lsbTemasCads.Items.Add(temas.CodigoTema[i] + " | " + temas.Tema[i]);
            proximoIndice = lsbTemasCads.Items.Count;
        }

        private void CadastroTemas_Load(object sender, EventArgs e)
        {
            CarregarTemasList();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNovoTema_Click(object sender, EventArgs e)
        {
            epErros.Clear();
            txtCodTema.Text = txtTema.Text = null;
            lsbTemasCads.SelectedIndex = -1;
        }

        private void btnDeletarTema_Click(object sender, EventArgs e)
        {
            if (lsbTemasCads.SelectedIndex != -1)
                DeletarTema(lsbTemasCads.SelectedIndex);
            else if (ValidarCodigo(1))
            {
                int indice = (ProcurarList(int.Parse(txtCodTema.Text.Trim())));
                if (indice == -1)
                {
                    MessageBox.Show("Não tem Tema com esse código!");
                    return;
                }
                DeletarTema(indice);
            }
            else
                MessageBox.Show("Escolha um tema para deletar ou " +
                    "digite o código dele válido!");
        }

        private void DeletarTema(int posicao)
        {
            if (MessageBox.Show("Tem certeza que deseja Deletar este Tema?", "Deletar Tema do Jogo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int qtdPalavras = 0;
                Palavras palavras = new Palavras();
                if (palavras.CarregarPalavras(false, temas.CodigoTema[posicao], out qtdPalavras))
                    if (qtdPalavras > 0)
                    {
                        MessageBox.Show("Você não pode deletar este tema " +
                                    "porque já existe palavras nele, " +
                                    "delete as palavras desse tema " +
                                    "primeiro!");
                        return;
                    }

                for (int i = 0, j = posicao; i < temas.CodigoTema.Length - 1; i++)
                    if (j <= temas.CodigoTema.Length - 2)
                    {
                        temas.CodigoTema[posicao + i] = temas.CodigoTema[++j];
                        temas.Tema[posicao + i] = temas.Tema[j];
                    }
                TentarSalvar();
                CarregarTemasList();
            }
        }

        private void btnAlterarTema_Click(object sender, EventArgs e)
        {
            if (lsbTemasCads.SelectedIndex != -1)
            {
                if (ValidarTema(1))
                    AlterarTema(lsbTemasCads.SelectedIndex,
                        int.Parse(lsbTemasCads.Text.Substring(0, lsbTemasCads.Text.IndexOf('|'))));
            }
            else if (ValidarCodigo(1) && ValidarTema(1))
            {
                int indice = (ProcurarList(int.Parse(txtCodTema.Text.Trim())));
                if (indice == -1)
                {
                    MessageBox.Show("Não tem um Tema com esse código!");
                    return;
                }
                AlterarTema(indice, int.Parse(txtCodTema.Text.Trim()));
            }
            else if (txtCodTema.Text.Trim().Length == 0)
                MessageBox.Show("Escolha um tema para alterar ou " +
                    "digite o código dele válido!");
        }

        private void AlterarTema(int indice, int codigo)
        {
            temas.CodigoTema[indice] = codigo;
            temas.Tema[indice] = txtTema.Text.Trim().ToUpper();
            TentarSalvar();
            CarregarTemasList();
        }

        private int ProcurarList(int codigo)
        {
            int indice = 0;
            foreach (string item in lsbTemasCads.Items)
                if (int.Parse(item.Substring(0, item.IndexOf('|') - 1)) == codigo)
                    return indice;
                else
                    indice++;
            return -1;
        }

        private bool ValidarTema(int tipo)
        {
            epErros.Clear();
            if (txtTema.Text.Trim().ToUpper().Length == 0)
            {
                epErros.SetError(txtTema, "Escreva um tema!");
                return false;
            }
            else
            {
                foreach (string item in temas.Tema)
                    if (item == txtTema.Text.Trim().ToUpper())
                    {
                        if (tipo == 0)
                        {
                            epErros.SetError(txtTema, "Já existe este tema!");
                            return false;
                        }
                        else
                            return true;
                    }
            }
            return true;
        }

        private void btnGravarTema_Click(object sender, EventArgs e)
        {
            if (!ValidarCodigo(0) || !ValidarTema(0))
                return;

            temas.CodigoTema[proximoIndice] = int.Parse(txtCodTema.Text.Trim());
            temas.Tema[proximoIndice] = txtTema.Text.Trim().ToUpper();
            TentarSalvar();
            CarregarTemasList();
        }

        private void TentarSalvar()
        {
            MessageBox.Show("Gravado " + ((temas.SalvarTemas()) ?
                "com" : "sem") + " sucesso!");
        }

        private bool ValidarCodigo(int tipo)
        {
            epErros.Clear();
            int valor;
            if (int.TryParse(txtCodTema.Text.Trim(), out valor) &&
                valor > -1)
            {
                foreach (int item in temas.CodigoTema)
                    if (item == int.Parse(txtCodTema.Text))
                    {
                        if (tipo == 0 &&
                            ProcurarList(int.Parse(txtCodTema.Text)) != -1)
                        {
                            epErros.SetError(txtCodTema, "Já existe " +
                                "um tema com esse código!");
                            return false;
                        }
                        else
                            return true;
                    }
                return true;
            }
            epErros.SetError(txtCodTema, "Escreva um código válido e " +
                "superior ou igual a zero!");
            return false;
        }

        private void lsbTemasCads_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsbTemasCads.SelectedIndex != -1)
            {
                txtCodTema.Text = temas.CodigoTema[lsbTemasCads.SelectedIndex].ToString();
                txtTema.Text = temas.Tema[lsbTemasCads.SelectedIndex];
            }
        }
    }
}
