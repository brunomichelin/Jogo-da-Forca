using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jogo_Da_Forca
{
    class Palavras
    {
        private int[] codigoPalavra;
        private string[] palavra;
        private string[] dica;
        private int[] codTema;

        public int[] CodigoPalavra
        {
            get { return codigoPalavra; }
            set { codigoPalavra = value; }
        }

        public string[] Palavra
        {
            get { return palavra; }
            set { palavra = value; }
        }

        public string[] Dica
        {
            get { return dica; }
            set { dica = value; }
        }

        public int[] CodTema
        {
            get { return codTema; }
            set { codTema = value; }
        }

        public bool SalvarPalavras()
        {
            string conteudo = "";

            for (int i = 0; Palavra[i] != null; i++)
                conteudo += CodigoPalavra[i] + "|" + Palavra[i] + "|" +
                    Dica[i] + "|" + CodTema[i] + Environment.NewLine;

            try
            {
                File.WriteAllText("palavras.txt", conteudo, Encoding.UTF8);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool CarregarPalavras(bool cadBusca, int codigoTema, out int qtd)
        {
            qtd = 0;
            if (File.Exists("palavras.txt"))
            {
                string[] linhas = File.ReadAllLines("palavras.txt",
                    Encoding.UTF8);

                CodigoPalavra = new int[100 + linhas.Length];
                Palavra = new string[100 + linhas.Length];
                Dica = new string[100 + linhas.Length];
                CodTema = new int[100 + linhas.Length];

                int i;
                for (i = 0; i < linhas.Length; i++)
                {
                    string[] dados = linhas[i].Split('|');

                    if (!cadBusca)
                        if (int.Parse(dados[3]) == codigoTema)
                        {
                            CodigoPalavra[qtd] = int.Parse(dados[0]);
                            Palavra[qtd] = dados[1];
                            Dica[qtd] = dados[2];
                            CodTema[qtd++] = int.Parse(dados[3]);
                        }
                        else
                            continue;
                    else
                    {
                        CodigoPalavra[i] = int.Parse(dados[0]);
                        Palavra[i] = dados[1];
                        Dica[i] = dados[2];
                        CodTema[i] = int.Parse(dados[3]);
                        qtd++;
                    }
                }
                if (i > 0)
                    return true;
                else
                    return false;
            }
            else
            {
                CodigoPalavra = new int[100];
                Palavra = new string[100];
                Dica = new string[100];
                CodTema = new int[100];
                return false;
            }
        }
    }
}
