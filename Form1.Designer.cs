namespace PACMAN001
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.btnSair = new System.Windows.Forms.Button();
            this.pbTabuleiro = new System.Windows.Forms.PictureBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.btnInicializar = new System.Windows.Forms.Button();
            this.lblTempo = new System.Windows.Forms.Label();
            this.lblPontos = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.vsbNivel = new System.Windows.Forms.VScrollBar();
            this.pbPACMAN = new System.Windows.Forms.PictureBox();
            this.pbFantasma0 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pbTabuleiro)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPACMAN)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbFantasma0)).BeginInit();
            this.SuspendLayout();
            // 
            // btnSair
            // 
            this.btnSair.Location = new System.Drawing.Point(590, 345);
            this.btnSair.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnSair.Name = "btnSair";
            this.btnSair.Size = new System.Drawing.Size(121, 23);
            this.btnSair.TabIndex = 0;
            this.btnSair.Text = "SAIR";
            this.btnSair.UseVisualStyleBackColor = true;
            this.btnSair.Click += new System.EventHandler(this.btnSair_Click);
            // 
            // pbTabuleiro
            // 
            this.pbTabuleiro.Location = new System.Drawing.Point(12, 12);
            this.pbTabuleiro.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.pbTabuleiro.Name = "pbTabuleiro";
            this.pbTabuleiro.Size = new System.Drawing.Size(560, 480);
            this.pbTabuleiro.TabIndex = 1;
            this.pbTabuleiro.TabStop = false;
            this.pbTabuleiro.Paint += new System.Windows.Forms.PaintEventHandler(this.pbTabuleiro_Paint);
            // 
            // timer1
            // 
            this.timer1.Interval = 2000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // btnInicializar
            // 
            this.btnInicializar.Location = new System.Drawing.Point(590, 310);
            this.btnInicializar.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnInicializar.Name = "btnInicializar";
            this.btnInicializar.Size = new System.Drawing.Size(121, 23);
            this.btnInicializar.TabIndex = 3;
            this.btnInicializar.Text = "INICIALIZAR";
            this.btnInicializar.UseVisualStyleBackColor = true;
            this.btnInicializar.Click += new System.EventHandler(this.btnInicializar_Click);
            // 
            // lblTempo
            // 
            this.lblTempo.AutoSize = true;
            this.lblTempo.Location = new System.Drawing.Point(590, 215);
            this.lblTempo.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblTempo.Name = "lblTempo";
            this.lblTempo.Size = new System.Drawing.Size(99, 25);
            this.lblTempo.TabIndex = 4;
            this.lblTempo.Text = "TEMPO: ";
            // 
            // lblPontos
            // 
            this.lblPontos.AutoSize = true;
            this.lblPontos.Location = new System.Drawing.Point(590, 240);
            this.lblPontos.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblPontos.Name = "lblPontos";
            this.lblPontos.Size = new System.Drawing.Size(106, 25);
            this.lblPontos.TabIndex = 5;
            this.lblPontos.Text = "PONTOS:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(590, 12);
            this.label1.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(72, 25);
            this.label1.TabIndex = 6;
            this.label1.Text = "NIVEL";
            // 
            // vsbNivel
            // 
            this.vsbNivel.Location = new System.Drawing.Point(593, 30);
            this.vsbNivel.Maximum = 2000;
            this.vsbNivel.Name = "vsbNivel";
            this.vsbNivel.Size = new System.Drawing.Size(35, 167);
            this.vsbNivel.TabIndex = 7;
            this.vsbNivel.Value = 1500;
            // 
            // pbPACMAN
            // 
            this.pbPACMAN.Location = new System.Drawing.Point(12, 12);
            this.pbPACMAN.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.pbPACMAN.Name = "pbPACMAN";
            this.pbPACMAN.Size = new System.Drawing.Size(20, 20);
            this.pbPACMAN.TabIndex = 8;
            this.pbPACMAN.TabStop = false;
            // 
            // pbFantasma0
            // 
            this.pbFantasma0.Location = new System.Drawing.Point(60, 288);
            this.pbFantasma0.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.pbFantasma0.Name = "pbFantasma0";
            this.pbFantasma0.Size = new System.Drawing.Size(20, 20);
            this.pbFantasma0.TabIndex = 9;
            this.pbFantasma0.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(734, 506);
            this.Controls.Add(this.pbFantasma0);
            this.Controls.Add(this.pbPACMAN);
            this.Controls.Add(this.vsbNivel);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblPontos);
            this.Controls.Add(this.lblTempo);
            this.Controls.Add(this.btnInicializar);
            this.Controls.Add(this.pbTabuleiro);
            this.Controls.Add(this.btnSair);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.Name = "Form1";
            this.Text = "PACMANLucaOrsoni";
            ((System.ComponentModel.ISupportInitialize)(this.pbTabuleiro)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPACMAN)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbFantasma0)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnSair;
        private System.Windows.Forms.PictureBox pbTabuleiro;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Button btnInicializar;
        private System.Windows.Forms.Label lblTempo;
        private System.Windows.Forms.Label lblPontos;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.VScrollBar vsbNivel;
        private System.Windows.Forms.PictureBox pbPACMAN;
        private System.Windows.Forms.PictureBox pbFantasma0;
    }
}

