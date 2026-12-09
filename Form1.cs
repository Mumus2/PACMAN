using System;
using System.Drawing;
using System.Text;
using System.Windows.Forms;


namespace PACMAN001
{
    public partial class Form1 : Form
    {
        string[,] pacman = new string[20, 10];
                
        string[] tabuleiro = new string[100];
        int lintabuleiro = 24;
        int coltabuleiro = 28;
        int largura = 20;
        int altura = 20;
        int cursorcol = 13;
        int cursorlin = 14;
        int andandoLin = 0, andandoCol = 0;   // direção em que o Pac-Man ESTÁ andando
        int pedidoLin = 0, pedidoCol = 0;     // direção que o jogador PEDIU
        int tempo = 0;
        int pontos = 0;
        int flagimagempacman = 0;

        //DEFINIR 20 FANTASMANS
        FANTASMA[] fantasmas=new FANTASMA[20];
        int qtdFantasmas = 4;                              // quantos fantasmas estão em jogo
        PictureBox[] pbFantasmas = new PictureBox[20];     // a figura de cada fantasma

        public Form1()
        {
            InitializeComponent();

            pbTabuleiro.BackgroundImage = Image.FromFile("abertura.jpg");
            pbTabuleiro.SizeMode = PictureBoxSizeMode.StretchImage;

            pacman[0,0] = "w";
            pacman[0, 1] = "PMVU001.JPG";
            pacman[0, 2] = "PMVU002.JPG";

            pacman[1, 0] = "s";
            pacman[1, 1] = "PMVD001.JPG";
            pacman[1, 2] = "PMVD002.JPG";

            pacman[2, 0] = "a";
            pacman[2, 1] = "PMHE001.JPG";
            pacman[2, 2] = "PMHE002.JPG";

            pacman[3, 0] = "d";
            pacman[3, 1] = "PMHD001.JPG";
            pacman[3, 2] = "PMHD002.JPG";

            pbPACMAN.Visible = false;

            for (int i = 0; i < qtdFantasmas; i++)
            {
                fantasmas[i] = new FANTASMA(11, 12 + i, i);   // na casinha, lado a lado; estratégia = i
                if (i == 0)
                    pbFantasmas[i] = pbFantasma0;             // o primeiro já existe no Designer
                else
                {
                    pbFantasmas[i] = new PictureBox();        // os outros 3 são criados por código
                    pbFantasmas[i].Size = pbFantasma0.Size;
                    Controls.Add(pbFantasmas[i]);             // coloca no formulário
                }
                pbFantasmas[i].BackgroundImage = Image.FromFile("FANTASMA" + i + ".png");   // FANTASMA0, 1, 2, 3: uma cor para cada
                pbFantasmas[i].Visible = false;
                pbFantasmas[i].BringToFront();                // na frente do tabuleiro, senão some atrás dele
            }
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Close();
        }
        
        private void timer1_Tick(object sender, EventArgs e)
        {
            tempo--;
            VirarEAndar();                                            // 1. Pac-Man vira (se der) e anda
            if (!PegouPacman())                                // só move os fantasmas se o Pac-Man não andou em cima de um
                for (int i = 0; i < qtdFantasmas; i++)
                    fantasmas[i].setMover(tabuleiro, cursorlin, cursorcol, andandoLin, andandoCol);
            PosicionarSprites();                                      // 3. figuras no lugar novo
            lblTempo.Text = "TEMPO:  " + tempo.ToString();
            lblPontos.Text = "PONTOS: " + pontos.ToString();
            pbTabuleiro.Invalidate();
            if (tempo <= 0 || PegouPacman())
            {
                timer1.Enabled = false;
                lblTempo.Text = "TEMPO:  GAME OVER";
                pbTabuleiro.BackgroundImage = Image.FromFile("gameover.jpg");
                pbTabuleiro.SizeMode = PictureBoxSizeMode.StretchImage;
                MostrarFantasmas(false);
                pbPACMAN.Visible = false;
            }
            else if (AcabouComida() || AcabouPastilha())   // vence comendo tudo OU só as 4 pastilhas
            {
                timer1.Enabled = false;                       // congela o jogo
                lblTempo.Text = "TEMPO:  VOCÊ VENCEU!";
                MostrarFantasmas(false);
                pbPACMAN.Visible = false;
                MessageBox.Show("Você venceu! Pontos: " + pontos);
            }
        }

        private void pbTabuleiro_Paint(object sender, PaintEventArgs e)
        {
            if (timer1.Enabled == true)
            {
                for (int lin = 0; lin < lintabuleiro; lin++)
                {
                    for (int col = 0; col < coltabuleiro; col++)
                    {
                        Rectangle r = new Rectangle(col * largura, lin * altura, largura, altura); // a casa em pixels
                        char c = tabuleiro[lin][col];                                             // o que tem nela

                        if (c == '*')
                        {
                            e.Graphics.FillRectangle(Brushes.Blue, r);                // parede: quadrado azul
                        }
                        else
                        {
                            e.Graphics.FillRectangle(Brushes.Black, r);               // corredor: fundo preto
                            if (c == '.')
                                e.Graphics.FillEllipse(Brushes.Yellow, r.X + 8, r.Y + 8, 4, 4);   // bolinha
                            if (c == 'o')
                                e.Graphics.FillEllipse(Brushes.Yellow, r.X + 4, r.Y + 4, 12, 12); // pastilha
                        }
                    }
                }
            }
        }

        // Regra de colisão: só a parede bloqueia
        private bool PodeAndar(int lin, int col)
        {
            return tabuleiro[lin][col] != '*';
        }

        private void MoverPacman(int dlin, int dcol)
        {
            if (!PodeAndar(cursorlin + dlin, cursorcol + dcol)) // olha a casa de destino
                return;

            cursorlin += dlin;   // anda
            cursorcol += dcol;

            char c = tabuleiro[cursorlin][cursorcol];
            if (c == '.') pontos += 1;
            if (c == 'o') pontos += 10;

            var sb = new StringBuilder(tabuleiro[cursorlin]);
            sb[cursorcol] = ' ';
            tabuleiro[cursorlin] = sb.ToString();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Space)
            {
                if (!timer1.Enabled)  // Espaço só inicia se o jogo estiver parado
                    IniciarJogo();
                return true;                          // true = "essa tecla é do jogo"
            }

            if (timer1.Enabled)                       // jogo rodando: WASD move
            {
                if (keyData == Keys.W) 
                { 
                    pedidoLin = -1; pedidoCol = 0; 
                    return true; 
                }
                if (keyData == Keys.S) 
                { 
                    pedidoLin = +1; pedidoCol = 0; 
                    return true; 
                }
                if (keyData == Keys.A) 
                { 
                    pedidoLin = 0; pedidoCol = -1; 
                    return true; 
                }
                if (keyData == Keys.D) 
                { 
                    pedidoLin = 0; pedidoCol = +1; 
                    return true; 
                }
            }

            return base.ProcessCmdKey(ref msg, keyData);   // outras teclas: comportamento normal
        }

        // Chamado 1 vez por tick: vira para onde o jogador pediu (se der) e anda uma casa
        private void VirarEAndar()
        {
            if (PodeAndar(cursorlin + pedidoLin, cursorcol + pedidoCol))   // dá pra ir para onde ele pediu?
            {
                andandoLin = pedidoLin;                                     // então vira
                andandoCol = pedidoCol;
            }
            MoverPacman(andandoLin, andandoCol);   // anda uma casa (se for parede, não anda)
        }

        // Coloca o Pac-Man e o fantasma no lugar certo da tela e troca a figura (boca abre/fecha)
        private void PosicionarSprites()
        {
            int dir = 3;                       // começa olhando para a direita
            if (andandoLin == -1) // cima
                dir = 0;
            if (andandoLin == +1) // baixo
                dir = 1;  
            if (andandoCol == -1) // esquerda
                dir = 2;
            if (andandoCol == +1) // direita
                dir = 3;

            pbPACMAN.Location = new Point(cursorcol * largura + largura / 2 + 2, cursorlin * altura + altura / 2 + 2);
            pbPACMAN.BackgroundImage = Image.FromFile(pacman[dir, flagimagempacman + 1]);   // figura 1 ou 2
            flagimagempacman = Math.Abs(flagimagempacman - 1);                              // alterna 0 ↔ 1: boca abre/fecha

            for (int i = 0; i < qtdFantasmas; i++)
                pbFantasmas[i].Location = new Point(fantasmas[i].getFantasmaCol() * largura + largura / 2 + 2, fantasmas[i].getFantasmaLin() * altura + altura / 2 + 2);
        }
        // Algum fantasma está na mesma casa do Pac-Man?
        private bool PegouPacman()
        {
            for (int i = 0; i < qtdFantasmas; i++)
                if (fantasmas[i].getFantasmaLin() == cursorlin && fantasmas[i].getFantasmaCol() == cursorcol)
                    return true;
            return false;
        }

        // Mostra ou esconde todos os fantasmas de uma vez
        private void MostrarFantasmas(bool visivel)
        {
            for (int i = 0; i < qtdFantasmas; i++)
                pbFantasmas[i].Visible = visivel;
        }

        // Vitória: procura alguma bolinha ou pastilha que ainda não foi comida
        private bool AcabouComida()
        {
            for (int lin = 0; lin < lintabuleiro; lin++)
            {
                if (tabuleiro[lin].Contains(".") || tabuleiro[lin].Contains("o"))  // olha a linha por completo, por isso não chamamos lin e col
                    return false;   // achou comida: ainda não acabou
            }
            return true;            // olhou todas as linhas e não achou nada
        }

        // Vitória alternativa: o Pac-Man comeu as 4 pastilhas grandes?
        private bool AcabouPastilha()
        {
            for (int lin = 0; lin < lintabuleiro; lin++)
            {
                if (tabuleiro[lin].Contains("o"))   // ainda tem pastilha nessa linha
                    return false;
            }
            return true;                            // nenhuma pastilha sobrou
        }

        private void btnInicializar_Click(object sender, EventArgs e)
        {

            IniciarJogo();
        }

        // Prepara e começa uma partida (chamado pelo botão INICIALIZAR e pela tecla Espaço)
        private void IniciarJogo()
        {
            pbTabuleiro.BackgroundImage = Image.FromFile("abertura.jpg");   // tira o fundo de game over, se houver
            tabuleiro[0] = "****************************";
            tabuleiro[1] = "*............**............*";
            tabuleiro[2] = "*.****.*****.**.*****.****.*";
            tabuleiro[3] = "*o****.*****.**.*****.****o*";
            tabuleiro[4] = "*.****.*****.**.*****.****.*";
            tabuleiro[5] = "*..........................*";
            tabuleiro[6] = "*.****.**.********.**.****.*";
            tabuleiro[7] = "*......**....**....**......*";
            tabuleiro[8] = "******.***** ** *****.******";
            tabuleiro[9] = "******.**          **.******";
            tabuleiro[10] = "******.** ***  *** **.******";
            tabuleiro[11] = "******.   *      *   .******";
            tabuleiro[12] = "******.** *      * **.******";
            tabuleiro[13] = "******.** ******** **.******";
            tabuleiro[14] = "******.**          **.******";
            tabuleiro[15] = "******.** ******** **.******";
            tabuleiro[16] = "*............**............*";
            tabuleiro[17] = "*.****.*****.**.*****.****.*";
            tabuleiro[18] = "*o..**................**..o*";
            tabuleiro[19] = "***.**.**.********.**.**.***";
            tabuleiro[20] = "*......**....**....**......*";
            tabuleiro[21] = "*.**********.**.**********.*";
            tabuleiro[22] = "*..........................*";
            tabuleiro[23] = "****************************";
            timer1.Enabled = true;
            timer1.Interval = 200;
            pbTabuleiro.Invalidate();
            tempo = vsbNivel.Value / 2;
            pontos = 0;
            pbPACMAN.Visible = true;
            MostrarFantasmas(true);
            cursorlin = 14;
            cursorcol = 13;
            for (int i = 0; i < qtdFantasmas; i++)
                fantasmas[i].setPosicaoInicial(11, 12 + i);
            andandoLin = 0; andandoCol = 0; pedidoLin = 0; pedidoCol = 0;   // começar parado após game over
            PosicionarSprites();                                            // figuras já no lugar inicial
        }
    }



    public class FANTASMA
    {
        private int fantasmacol, fantasmalin;
        private int dirLin = 0, dirCol = 0;   // para onde andou por último (para não dar ré)
        private int alvoLin, alvoCol;         // casa que o fantasma quer alcançar
        private int estrategia;               // 0 perseguidor, 1 antecipador, 2 aleatório, 3 tímido
        private int MAXATRASO = 2;            // anda 1 vez a cada 2 ticks (metade da velocidade do Pac-Man)
        private int atraso;
        private static Random rnd = new Random();   // static: um sorteador só, para todos os fantasmas

        public FANTASMA(int lin, int col, int estrategia)
        {
            fantasmalin = lin;
            fantasmacol = col;
            this.estrategia = estrategia;
            atraso = MAXATRASO;
        }

        public void setPosicaoInicial(int lin, int col) // chamado no IniciarJogo   
        {
            fantasmalin = lin;
            fantasmacol = col;
            dirLin = 0; dirCol = 0;
            atraso = MAXATRASO;
        }

        // Distância ao quadrado (não precisa da raiz: só queremos saber quem é MENOR (lin ou col))
        private static int Distancia(int lin1, int col1, int lin2, int col2)
        {
            return (lin1 - lin2) * (lin1 - lin2) + (col1 - col2) * (col1 - col2);
        }

        // ESTRATÉGIAS: cada fantasma escolhe um alvo diferente
        private void CalcularAlvo(int pacLin, int pacCol, int pacDirLin, int pacDirCol) // onde o pacman está e onde está indo
        {
            // Dentro da casinha: primeiro sai pela porta
            if (fantasmalin >= 10 && fantasmalin <= 12 && fantasmacol >= 11 && fantasmacol <= 16)
            {
                alvoLin = 9; alvoCol = 13; // casa logo acima da porta
                return;
            }
            switch (estrategia)
            {
                case 0:   // perseguidor: vai direto no Pac-Man
                    alvoLin = pacLin; alvoCol = pacCol;
                    break;
                case 1:   // antecipador: mira 4 casas à frente do Pac-Man
                    alvoLin = pacLin + 4 * pacDirLin; alvoCol = pacCol + 4 * pacDirCol;
                    break;
                case 3:   // tímido: longe (mais de 8 casas) persegue, perto foge para o canto
                    if (Distancia(fantasmalin, fantasmacol, pacLin, pacCol) > 64)
                    { alvoLin = pacLin; alvoCol = pacCol; }
                    else
                    { alvoLin = 22; alvoCol = 1; }
                    break;
                    // case 2 (aleatório) não usa alvo
            }
        }

        // MOVIMENTO: olha as 4 vizinhas e vai para a melhor
        public void setMover(string[] tb, int pacLin, int pacCol, int pacDirLin, int pacDirCol)
        {
            atraso--;
            if (atraso > 0) // ainda não é a vez dele andar
                return;
            atraso = MAXATRASO;

            CalcularAlvo(pacLin, pacCol, pacDirLin, pacDirCol);

            int[] dl = { -1, +1, 0, 0 };   // cima, baixo, esquerda, direita
            int[] dc = { 0, 0, -1, +1 };
            int melhorLado = -1;               // qual das 4 direções é a melhor (-1 = nenhuma ainda)
            int melhorDist = int.MaxValue;      // distância do lado que está ganhando

            for (int i = 0; i < 4; i++)    // para cada um dos 4 lados:
            {
                int vizinhaLin = fantasmalin + dl[i];   // linha do fantasma + o passo dessa direção (qual casa fica nesse lado)
                int vizinhaCol = fantasmacol + dc[i];   // coluna do fantasma + o passo dessa direção

                if (tb[vizinhaLin][vizinhaCol] == '*')                                               // parede
                    continue;
                if ((dirLin != 0 || dirCol != 0) && dl[i] == -dirLin && dc[i] == -dirCol)            // ré
                    continue;
                if (dl[i] == +1 && vizinhaLin == 10 && (vizinhaCol == 13 || vizinhaCol == 14))       // não entra na casinha
                    continue;

                int nota;
                if (estrategia == 2)                                                       // aleatório: nota sorteada
                    nota = rnd.Next(100);                                 
                else 
                    nota = Distancia(vizinhaLin, vizinhaCol, alvoLin, alvoCol);           // os outros: distância até o alvo

                if (nota < melhorDist) // é a melhor até agora? guarda
                { 
                    melhorDist = nota; 
                    melhorLado = i; 
                }
            }

            if (melhorLado == -1) // beco sem saída: só resta dar ré
            { 
                dirLin = -dirLin; 
                dirCol = -dirCol; 
            }   
            else                  // vou pelo lado q ganhou
            { 
                dirLin = dl[melhorLado]; 
                dirCol = dc[melhorLado]; 
            }

            fantasmalin += dirLin; // da o passo
            fantasmacol += dirCol;
        }

        public int getFantasmaCol() { return fantasmacol; }
        public int getFantasmaLin() { return fantasmalin; }
    }
}
