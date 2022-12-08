using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jogo_Da_Forca
{
    class Records
    {
        private int[] codigoRecord;
        private string[] nomeJogadorRecord;
        private int[] tempoRecord;
        private int[] codPalavra;

        public int[] CodigoRecord
        {
            get { return codigoRecord; }
            set { codigoRecord = value; }
        }

        public string[] NomeJogadorRecord
        {
            get { return nomeJogadorRecord; }
            set { nomeJogadorRecord = value; }
        }

        public int[] TempoRecord
        {
            get { return tempoRecord; }
            set { tempoRecord = value; }
        }

        public int[] CodPalavra
        {
            get { return codPalavra; }
            set { codPalavra = value; }
        }

        public bool SalvarRecords()
        {
            string conteudo = "";

            conteudo += CodigoRecord[0] + "|" + NomeJogadorRecord[0] + "|" +
                TempoRecord[0] + "|" + CodPalavra[0] + Environment.NewLine;

            try
            {
                File.AppendAllText("records.txt", conteudo, Encoding.UTF8);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool CarregarRecords(out int qtd)
        {
            qtd = 0;
            if (File.Exists("records.txt"))
            {
                string[] linhas = File.ReadAllLines("records.txt",
                    Encoding.UTF8);

                CodigoRecord = new int[100 + linhas.Length];
                NomeJogadorRecord = new string[100 + linhas.Length];
                TempoRecord = new int[100 + linhas.Length];
                CodPalavra = new int[100 + linhas.Length];

                for (int i = 0; i < linhas.Length; i++)
                {
                    string[] dados = linhas[i].Split('|');

                    CodigoRecord[i] = int.Parse(dados[0]);
                    NomeJogadorRecord[i] = dados[1];
                    TempoRecord[i] = int.Parse(dados[2]);
                    CodPalavra[i] = int.Parse(dados[3]);
                    qtd = i + 1;
                }
                return true;
            }
            else
            {
                CodigoRecord = new int[100];
                NomeJogadorRecord = new string[100];
                TempoRecord = new int[100];
                CodPalavra = new int[100];
                return false;
            }
        }

        public string BuscarPalavra(int codigoPalavra)
        {
            int qtdPalavras;
            Palavras palavras = new Palavras();
            if (palavras.CarregarPalavras(true, -1, out qtdPalavras))
                for (int i = 0; i < qtdPalavras; i++)
                    if (palavras.CodigoPalavra[i] == codigoPalavra)
                        return palavras.Palavra[i];
            return "Não Encontrou Registro!";
        }
    }
}
