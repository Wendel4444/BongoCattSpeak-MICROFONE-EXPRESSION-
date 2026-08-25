using NAudio.Wave;
using System.Drawing;
using System.Windows.Forms;
using SharpDX.XInput;

namespace BongoCattSpeak
{
    public partial class Form1 : Form
    {
        WaveInEvent microfone;
        Controller controlePadrao;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // --- SETUP DO ÁUDIO ---
            microfone = new WaveInEvent();
            microfone.WaveFormat = new WaveFormat(44100, 1);
            microfone.DataAvailable += Microfone_DataAvailable;
            microfone.StartRecording();

            // --- SETUP DO CONTROLE ---
            controlePadrao = new Controller(UserIndex.One);
        }

        private void Microfone_DataAvailable(object sender, WaveInEventArgs e)
        {
            float maxVolume = 0;

            for (int index = 0; index < e.BytesRecorded; index += 2)
            {
                short sample = (short)((e.Buffer[index + 1] << 8) | e.Buffer[index]);
                var volumeAtual = sample / 32768f;
                if (volumeAtual < 0) volumeAtual = -volumeAtual;
                if (volumeAtual > maxVolume) maxVolume = volumeAtual;
            }

            int volumeFinal = (int)(maxVolume * 100);

            this.Invoke((MethodInvoker)delegate
            {
                // Se passar de 60, ele já considera grito.
                if (volumeFinal > 75)
                {
                    pictureBox1.Image = Properties.Resources.bg2;
                }
                // Se não for grito, mas for maior que 20, é fala normal.
                else if (volumeFinal > 25)
                {
                    pictureBox1.Image = Properties.Resources.bg1;
                }
                // Se for entre 5 e 20, ele considera que você está falando baixo.
                else if (volumeFinal > 10)
                {
                    pictureBox1.Image = Properties.Resources.bg3;
                }
                // Se for menor que 5, é só ruído do ambiente (teclado, respiração), então fica calado.
                else
                {
                    pictureBox1.Image = Properties.Resources.bg6;
                }
            });
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            
            if (controlePadrao.IsConnected)
            {
                State estadoDoControle = controlePadrao.GetState();

                if (estadoDoControle.Gamepad.Buttons.HasFlag(GamepadButtonFlags.A))
                {
                    this.BackColor = Color.Yellow;
                }
                else
                {
                    this.BackColor = Color.Lime;
                }
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}