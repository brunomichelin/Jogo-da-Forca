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
    public partial class Recordes : Form
    {
        public Recordes()
        {
            InitializeComponent();
        }

        private void Recordes_Load(object sender, EventArgs e)
        {
            CarregarRecordes();
        }

        private void CarregarRecordes()
        {
            Records records = new Records();
            int qtdRegs;
            if (records.CarregarRecords(out qtdRegs))
            {
                Records AuxRecord = new Records();
                AuxRecord.CodigoRecord = new int[1];
                AuxRecord.NomeJogadorRecord = new string[1];
                AuxRecord.TempoRecord = new int[1];
                AuxRecord.CodPalavra = new int[1];

                for (int i = 1; i < qtdRegs; i++)
                    for (int j = 0; j < (qtdRegs - i); j++)
                        if (records.TempoRecord[j] > records.TempoRecord[j + 1])
                        {
                            AuxRecord.CodigoRecord[0] = records.CodigoRecord[j];
                            AuxRecord.NomeJogadorRecord[0] = records.NomeJogadorRecord[j];
                            AuxRecord.TempoRecord[0] = records.TempoRecord[j];
                            AuxRecord.CodPalavra[0] = records.CodPalavra[j];

                            records.CodigoRecord[j] = records.CodigoRecord[j + 1];
                            records.NomeJogadorRecord[j] = records.NomeJogadorRecord[j + 1];
                            records.TempoRecord[j] = records.TempoRecord[j + 1];
                            records.CodPalavra[j] = records.CodPalavra[j + 1];

                            records.CodigoRecord[j + 1] = AuxRecord.CodigoRecord[0];
                            records.NomeJogadorRecord[j + 1] = AuxRecord.NomeJogadorRecord[0];
                            records.TempoRecord[j + 1] = AuxRecord.TempoRecord[0];
                            records.CodPalavra[j + 1] = AuxRecord.CodPalavra[0];
                        }

                dgvRecordes.RowCount = qtdRegs;

                for (int i = 0; i < qtdRegs; i++)
                {
                    dgvRecordes.Rows[i].Cells[0].Value = ((i + 1) + "º");
                    dgvRecordes.Rows[i].Cells[1].Value = records.NomeJogadorRecord[i];
                    dgvRecordes.Rows[i].Cells[2].Value = records.TempoRecord[i] + " Segundos";
                    dgvRecordes.Rows[i].Cells[3].Value = records.BuscarPalavra(records.CodPalavra[i]);
                }
            }
            else
            {
                MessageBox.Show("Não há Recordes");
                this.Close();
            }
        }

        private void dgvRecordes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnApagarRecordes_Click(object sender, EventArgs e)
        {
            try
            {
                File.Delete("records.txt");
                MessageBox.Show("Conseguiu apagar todos os recordes");
            }
            catch
            {
                MessageBox.Show("Não conseguiu apagar todos os recordes");
            }
            CarregarRecordes();
        }
    }
}
