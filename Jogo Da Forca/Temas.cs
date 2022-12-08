using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jogo_Da_Forca
{
    class Temas
    {
        private int[] codigoTema;
        private string[] tema;

        public int[] CodigoTema
        {
            get { return codigoTema; }
            set { codigoTema = value; }
        }

        public string[] Tema
        {
            get { return tema; }
            set { tema = value; }
        }

        public bool CarregarTemas()
        {
            if (File.Exists("temas.txt"))
            {
                string[] linhas = File.ReadAllLines("temas.txt", Encoding.UTF8);

                CodigoTema = new int[100 + linhas.Length];
                Tema = new string[100 + linhas.Length];

                for (int i = 0; i < linhas.Length; i++)
                {
                    string[] dados = linhas[i].Split('|');

                    CodigoTema[i] = int.Parse(dados[0]);
                    Tema[i] = dados[1];
                }
                return true;
            }
            else
            {
                CodigoTema = new int[100];
                Tema = new string[100];
                return false;
            }
        }

        public bool SalvarTemas()
        {
            string conteudo = "";

            for (int i = 0; Tema[i] != null; i++)
                conteudo += CodigoTema[i] + "|" + Tema[i] + Environment.NewLine;

            try
            {
                File.WriteAllText("temas.txt", conteudo, Encoding.UTF8);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public int BuscarCodigoTema(string temaEscolhido)
        {
            for (int i = 0; tema[i] != null; i++)
                if (tema[i] == temaEscolhido)
                    return codigoTema[i];
            return -1;
        }
    }
}
