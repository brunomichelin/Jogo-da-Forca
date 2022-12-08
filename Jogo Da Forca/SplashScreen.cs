using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;

namespace Jogo_Da_Forca
{
    public partial class SplashScreen : Form
    {
        SoundPlayer tocaSom = new SoundPlayer(@"The_Exorcist.wav");

        public SplashScreen()
        {
            InitializeComponent();
        }

        private void tempoPlay_Tick(object sender, EventArgs e)
        {
            if (++pgbPlay.Value == 100)
            {
                //tocaSom.Stop();
                tempoPlay.Stop();
                Menu_Principal menu = new Menu_Principal();
                menu.Show();
                this.Hide();
            }
        }

        private void SplashScreen_Load(object sender, EventArgs e)
        {
            tocaSom.Play();
            pgbPlay.Minimum = 0;
            pgbPlay.Maximum = 100;
            pgbPlay.Step = 1;
        }
    }
}
