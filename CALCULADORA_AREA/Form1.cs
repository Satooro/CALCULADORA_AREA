using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CALCULADORA_AREA
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void BTNCALCULAR_Click(object sender, EventArgs e)
        {
            double raio = Convert.ToDouble(TXTRAIO.Text);
            double area = 0;
            if(RBAREA.Checked == true)
            {
                area = Math.PI * Math.Pow(raio, 2);
                GBRESULTADO.Text = "CÁLCULO DA ÁREA";
                if (CHBDesenharCalc.Checked == true) { DesenharCalc(true); }
            }
            if (RBPERIMETRO.Checked == true)
            {
                area = 2 * Math.PI * raio;
                GBRESULTADO.Text = "CÁLCULO DO PERIMETRO";
                if (CHBDesenharCalc.Checked == true) { DesenharCalc(true); }
            }
            if (RBVOLUME.Checked == true)
            {
                area = 4f / 3f * Math.PI * Math.Pow(raio, 3);
                GBRESULTADO.Text = "CÁLCULO DO VOLUME";
                if (CHBDesenharCalc.Checked == true) { DesenharCalc(true); }
            }
            LBRESPOSTA.Text = $"{area:N5} cm";
        }

        private void DesenharCalc(Boolean desenhar)
        {
            if(desenhar)
            {
                Graphics g = PNDesenho.CreateGraphics();
                Pen caneta = new Pen(Color.Black, 2);
                float cy = PNDesenho.Height / 2;
                float cx = PNDesenho.Width / 2;
                if (CHBApagarDesenho.Checked == true)
                {
                    g.Clear(Color.White);
                }
                try
                {
                    g.DrawLine(caneta, 0, cy, PNDesenho.Width, cy);
                    g.DrawLine(caneta, cx, 0, cx, PNDesenho.Width);

                    float d = Convert.ToSingle(TXTRAIO.Text) * 2;
                    if (CHBDesenharRetang.Checked == true)
                    {
                        if (CHBPreencherRect.Checked == true) {
                        SolidBrush brush = new SolidBrush(Color.Red);
                        g.FillRectangle(brush, cx - d / 2, cy - d / 2, d, d);
                        }
                        g.DrawRectangle(caneta, cx - d / 2, cy - d / 2, d, d);
                    }
                    if (CHBDesenharCirculo.Checked == true)
                    {
                        if (CHBPreencherDesenho.Checked == true)
                        {
                            SolidBrush brush = new SolidBrush(Color.Yellow);
                            g.FillEllipse(brush, cx - d / 2, cy - d / 2, d, d);
                        }
                        g.DrawEllipse(caneta, cx - d / 2, cy - d / 2, d, d);
                    }
                } catch
                {
                    LBRESPOSTA.Text = "O valor inserido não é válido.";
                    return;
                }
            }
        }

        private void BtnDesenhar_Click(object sender, EventArgs e)
        {
            DesenharCalc(true);
        }

        private void TXTRAIO_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
