namespace CALCULADORA_AREA
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.GBCalculos = new System.Windows.Forms.GroupBox();
            this.RBVOLUME = new System.Windows.Forms.RadioButton();
            this.RBPERIMETRO = new System.Windows.Forms.RadioButton();
            this.RBAREA = new System.Windows.Forms.RadioButton();
            this.GBCIRCULO = new System.Windows.Forms.GroupBox();
            this.BtnDesenhar = new System.Windows.Forms.Button();
            this.BTNCALCULAR = new System.Windows.Forms.Button();
            this.TXTRAIO = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.GBRESULTADO = new System.Windows.Forms.GroupBox();
            this.LBRESPOSTA = new System.Windows.Forms.Label();
            this.PNDesenho = new System.Windows.Forms.Panel();
            this.CHBApagarDesenho = new System.Windows.Forms.CheckBox();
            this.CHBDesenharCalc = new System.Windows.Forms.CheckBox();
            this.CHBPreencherDesenho = new System.Windows.Forms.CheckBox();
            this.CHBPreencherRect = new System.Windows.Forms.CheckBox();
            this.CHBDesenharCirculo = new System.Windows.Forms.CheckBox();
            this.CHBDesenharRetang = new System.Windows.Forms.CheckBox();
            this.GBCalculos.SuspendLayout();
            this.GBCIRCULO.SuspendLayout();
            this.GBRESULTADO.SuspendLayout();
            this.SuspendLayout();
            // 
            // GBCalculos
            // 
            this.GBCalculos.Controls.Add(this.RBVOLUME);
            this.GBCalculos.Controls.Add(this.RBPERIMETRO);
            this.GBCalculos.Controls.Add(this.RBAREA);
            this.GBCalculos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(247)))), ((int)(((byte)(247)))));
            this.GBCalculos.Location = new System.Drawing.Point(12, 23);
            this.GBCalculos.Name = "GBCalculos";
            this.GBCalculos.Size = new System.Drawing.Size(230, 211);
            this.GBCalculos.TabIndex = 0;
            this.GBCalculos.TabStop = false;
            this.GBCalculos.Text = "CÁLCULOS";
            // 
            // RBVOLUME
            // 
            this.RBVOLUME.AutoSize = true;
            this.RBVOLUME.Location = new System.Drawing.Point(7, 170);
            this.RBVOLUME.Name = "RBVOLUME";
            this.RBVOLUME.Size = new System.Drawing.Size(171, 23);
            this.RBVOLUME.TabIndex = 2;
            this.RBVOLUME.TabStop = true;
            this.RBVOLUME.Text = "VOLUME DA ESFERA";
            this.RBVOLUME.UseVisualStyleBackColor = true;
            // 
            // RBPERIMETRO
            // 
            this.RBPERIMETRO.AutoSize = true;
            this.RBPERIMETRO.Location = new System.Drawing.Point(7, 94);
            this.RBPERIMETRO.Name = "RBPERIMETRO";
            this.RBPERIMETRO.Size = new System.Drawing.Size(207, 23);
            this.RBPERIMETRO.TabIndex = 1;
            this.RBPERIMETRO.TabStop = true;
            this.RBPERIMETRO.Text = "PERÍMETRO DO CIRCULO";
            this.RBPERIMETRO.UseVisualStyleBackColor = true;
            // 
            // RBAREA
            // 
            this.RBAREA.AutoSize = true;
            this.RBAREA.Location = new System.Drawing.Point(7, 26);
            this.RBAREA.Name = "RBAREA";
            this.RBAREA.Size = new System.Drawing.Size(162, 23);
            this.RBAREA.TabIndex = 0;
            this.RBAREA.TabStop = true;
            this.RBAREA.Text = "ÁREA DO CIRCULO";
            this.RBAREA.UseVisualStyleBackColor = true;
            // 
            // GBCIRCULO
            // 
            this.GBCIRCULO.Controls.Add(this.CHBDesenharCalc);
            this.GBCIRCULO.Controls.Add(this.BtnDesenhar);
            this.GBCIRCULO.Controls.Add(this.BTNCALCULAR);
            this.GBCIRCULO.Controls.Add(this.TXTRAIO);
            this.GBCIRCULO.Controls.Add(this.label1);
            this.GBCIRCULO.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(247)))), ((int)(((byte)(247)))));
            this.GBCIRCULO.Location = new System.Drawing.Point(302, 23);
            this.GBCIRCULO.Name = "GBCIRCULO";
            this.GBCIRCULO.Size = new System.Drawing.Size(319, 211);
            this.GBCIRCULO.TabIndex = 1;
            this.GBCIRCULO.TabStop = false;
            this.GBCIRCULO.Text = "PROPRIEDADES CIRCULO";
            // 
            // BtnDesenhar
            // 
            this.BtnDesenhar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Silver;
            this.BtnDesenhar.Font = new System.Drawing.Font("Consolas", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnDesenhar.ForeColor = System.Drawing.Color.Black;
            this.BtnDesenhar.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.BtnDesenhar.Location = new System.Drawing.Point(162, 116);
            this.BtnDesenhar.Name = "BtnDesenhar";
            this.BtnDesenhar.Size = new System.Drawing.Size(149, 60);
            this.BtnDesenhar.TabIndex = 3;
            this.BtnDesenhar.Text = "Desenhar";
            this.BtnDesenhar.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.BtnDesenhar.UseVisualStyleBackColor = true;
            this.BtnDesenhar.Click += new System.EventHandler(this.BtnDesenhar_Click);
            // 
            // BTNCALCULAR
            // 
            this.BTNCALCULAR.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Silver;
            this.BTNCALCULAR.Font = new System.Drawing.Font("Consolas", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTNCALCULAR.ForeColor = System.Drawing.Color.Black;
            this.BTNCALCULAR.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.BTNCALCULAR.Location = new System.Drawing.Point(6, 116);
            this.BTNCALCULAR.Name = "BTNCALCULAR";
            this.BTNCALCULAR.Size = new System.Drawing.Size(150, 60);
            this.BTNCALCULAR.TabIndex = 2;
            this.BTNCALCULAR.Text = "Calcular";
            this.BTNCALCULAR.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.BTNCALCULAR.UseVisualStyleBackColor = true;
            this.BTNCALCULAR.Click += new System.EventHandler(this.BTNCALCULAR_Click);
            // 
            // TXTRAIO
            // 
            this.TXTRAIO.Location = new System.Drawing.Point(20, 58);
            this.TXTRAIO.MaxLength = 12;
            this.TXTRAIO.Name = "TXTRAIO";
            this.TXTRAIO.Size = new System.Drawing.Size(200, 26);
            this.TXTRAIO.TabIndex = 1;
            this.TXTRAIO.Text = "0";
            this.TXTRAIO.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.TXTRAIO.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TXTRAIO_KeyPress);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(16, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(153, 19);
            this.label1.TabIndex = 0;
            this.label1.Text = "RAIO DO CIRCULO:";
            // 
            // GBRESULTADO
            // 
            this.GBRESULTADO.Controls.Add(this.LBRESPOSTA);
            this.GBRESULTADO.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(247)))), ((int)(((byte)(247)))));
            this.GBRESULTADO.Location = new System.Drawing.Point(12, 370);
            this.GBRESULTADO.Name = "GBRESULTADO";
            this.GBRESULTADO.Size = new System.Drawing.Size(609, 79);
            this.GBRESULTADO.TabIndex = 2;
            this.GBRESULTADO.TabStop = false;
            this.GBRESULTADO.Text = "RESULTADO DO CALCULO";
            // 
            // LBRESPOSTA
            // 
            this.LBRESPOSTA.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(247)))), ((int)(((byte)(247)))));
            this.LBRESPOSTA.ForeColor = System.Drawing.Color.Black;
            this.LBRESPOSTA.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.LBRESPOSTA.Location = new System.Drawing.Point(7, 26);
            this.LBRESPOSTA.Name = "LBRESPOSTA";
            this.LBRESPOSTA.Size = new System.Drawing.Size(589, 38);
            this.LBRESPOSTA.TabIndex = 0;
            this.LBRESPOSTA.Text = "0 cm";
            this.LBRESPOSTA.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // PNDesenho
            // 
            this.PNDesenho.BackColor = System.Drawing.Color.White;
            this.PNDesenho.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PNDesenho.Location = new System.Drawing.Point(643, 23);
            this.PNDesenho.Name = "PNDesenho";
            this.PNDesenho.Size = new System.Drawing.Size(411, 426);
            this.PNDesenho.TabIndex = 3;
            // 
            // CHBApagarDesenho
            // 
            this.CHBApagarDesenho.AutoSize = true;
            this.CHBApagarDesenho.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(247)))), ((int)(((byte)(247)))));
            this.CHBApagarDesenho.Location = new System.Drawing.Point(19, 319);
            this.CHBApagarDesenho.Name = "CHBApagarDesenho";
            this.CHBApagarDesenho.Size = new System.Drawing.Size(235, 23);
            this.CHBApagarDesenho.TabIndex = 4;
            this.CHBApagarDesenho.Text = "APAGAR DESENHO ANTERIOR";
            this.CHBApagarDesenho.UseVisualStyleBackColor = true;
            // 
            // CHBDesenharCalc
            // 
            this.CHBDesenharCalc.AutoSize = true;
            this.CHBDesenharCalc.Location = new System.Drawing.Point(6, 182);
            this.CHBDesenharCalc.Name = "CHBDesenharCalc";
            this.CHBDesenharCalc.Size = new System.Drawing.Size(208, 23);
            this.CHBDesenharCalc.TabIndex = 4;
            this.CHBDesenharCalc.Text = "Desenhar ao calcular";
            this.CHBDesenharCalc.UseVisualStyleBackColor = true;
            // 
            // CHBPreencherDesenho
            // 
            this.CHBPreencherDesenho.AutoSize = true;
            this.CHBPreencherDesenho.ForeColor = System.Drawing.Color.White;
            this.CHBPreencherDesenho.Location = new System.Drawing.Point(322, 290);
            this.CHBPreencherDesenho.Name = "CHBPreencherDesenho";
            this.CHBPreencherDesenho.Size = new System.Drawing.Size(181, 23);
            this.CHBPreencherDesenho.TabIndex = 5;
            this.CHBPreencherDesenho.Text = "PREENCHER CIRCULO";
            this.CHBPreencherDesenho.UseVisualStyleBackColor = true;
            // 
            // CHBPreencherRect
            // 
            this.CHBPreencherRect.AutoSize = true;
            this.CHBPreencherRect.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(247)))), ((int)(((byte)(247)))));
            this.CHBPreencherRect.Location = new System.Drawing.Point(322, 261);
            this.CHBPreencherRect.Name = "CHBPreencherRect";
            this.CHBPreencherRect.Size = new System.Drawing.Size(199, 23);
            this.CHBPreencherRect.TabIndex = 6;
            this.CHBPreencherRect.Text = "PREENCHER RETANGULO";
            this.CHBPreencherRect.UseVisualStyleBackColor = true;
            // 
            // CHBDesenharCirculo
            // 
            this.CHBDesenharCirculo.AutoSize = true;
            this.CHBDesenharCirculo.ForeColor = System.Drawing.Color.White;
            this.CHBDesenharCirculo.Location = new System.Drawing.Point(19, 290);
            this.CHBDesenharCirculo.Name = "CHBDesenharCirculo";
            this.CHBDesenharCirculo.Size = new System.Drawing.Size(172, 23);
            this.CHBDesenharCirculo.TabIndex = 7;
            this.CHBDesenharCirculo.Text = "DESENHAR CIRCULO";
            this.CHBDesenharCirculo.UseVisualStyleBackColor = true;
            // 
            // CHBDesenharRetang
            // 
            this.CHBDesenharRetang.AutoSize = true;
            this.CHBDesenharRetang.ForeColor = System.Drawing.Color.White;
            this.CHBDesenharRetang.Location = new System.Drawing.Point(19, 261);
            this.CHBDesenharRetang.Name = "CHBDesenharRetang";
            this.CHBDesenharRetang.Size = new System.Drawing.Size(190, 23);
            this.CHBDesenharRetang.TabIndex = 8;
            this.CHBDesenharRetang.Text = "DESENHAR RETANGULO";
            this.CHBDesenharRetang.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1066, 475);
            this.Controls.Add(this.CHBDesenharRetang);
            this.Controls.Add(this.CHBDesenharCirculo);
            this.Controls.Add(this.CHBPreencherRect);
            this.Controls.Add(this.CHBApagarDesenho);
            this.Controls.Add(this.CHBPreencherDesenho);
            this.Controls.Add(this.PNDesenho);
            this.Controls.Add(this.GBRESULTADO);
            this.Controls.Add(this.GBCIRCULO);
            this.Controls.Add(this.GBCalculos);
            this.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Calculadora Circulo";
            this.GBCalculos.ResumeLayout(false);
            this.GBCalculos.PerformLayout();
            this.GBCIRCULO.ResumeLayout(false);
            this.GBCIRCULO.PerformLayout();
            this.GBRESULTADO.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox GBCalculos;
        private System.Windows.Forms.RadioButton RBVOLUME;
        private System.Windows.Forms.RadioButton RBPERIMETRO;
        private System.Windows.Forms.RadioButton RBAREA;
        private System.Windows.Forms.GroupBox GBCIRCULO;
        private System.Windows.Forms.TextBox TXTRAIO;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button BTNCALCULAR;
        private System.Windows.Forms.GroupBox GBRESULTADO;
        private System.Windows.Forms.Label LBRESPOSTA;
        private System.Windows.Forms.Button BtnDesenhar;
        private System.Windows.Forms.Panel PNDesenho;
        private System.Windows.Forms.CheckBox CHBApagarDesenho;
        private System.Windows.Forms.CheckBox CHBDesenharCalc;
        private System.Windows.Forms.CheckBox CHBPreencherDesenho;
        private System.Windows.Forms.CheckBox CHBPreencherRect;
        private System.Windows.Forms.CheckBox CHBDesenharCirculo;
        private System.Windows.Forms.CheckBox CHBDesenharRetang;
    }
}

