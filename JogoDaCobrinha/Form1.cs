using Microsoft.VisualBasic.Devices;
using Timer = System.Windows.Forms.Timer;

namespace JogoDaCobrinha
{
    // Classe principal da janela do jogo
    public partial class Form1 : Form
    {
        // Timer responsável por atualizar o jogo
        // Funciona como um loop
        Timer temporizadorDoJogo = new System.Windows.Forms.Timer();

        // Cria o objeto da cobrinha
        Cobrinha cobrinha = new Cobrinha();

        // Variavel que armazena a posição atual da comida
        Point posicaoDaComida;

        // Gera números aleatórios
        // Usamos para criar a comida em posições diferentes
        Random geradorAleatorio = new Random();

        // Tamanho de cada quadrado do jogo
        int tamanhoDoBloco = 20;

        // Quantidade de colunas do mapa
        int quantidadeDeColunas = 30;

        // Quantidade de linhas do mapa
        int quantidadeDeLinhas = 22;

        // Guardar a pontuação do jogador
        int pontuacao = 0;

        // Construtor da janela do jogo
        // executa automaticamnete quando o jogo inicia
        public Form1()
        {
            // Inicializa todos os componentes do Windows Forms
            InitializeComponent();

            // Configura a janela
            ConfigurarJanela(); 

            // Criar a primeira comida
            CriarNovaComida();

            // Tempo entre cada atualizaç~~ao do jogo
            temporizadorDoJogo.Interval = 120;

            // Evento executado a cada "tick" do timer
            // A cada 120 milisegudnos o timer dispara um evento
            // Esse evento é o tick
            // Quando acontecer um tick executa o evento "AtualizarJogo"
            temporizadorDoJogo.Tick += AtualizarJogo;

            // Inicia o timer
            temporizadorDoJogo.Start();

            // Evento responsável por desenhar na tela
            this.Paint += DesenharJogo;

            // Evento responsável por detectar teclas
            this.KeyDown += DetectarTeclaPressionada;
        }
        // Configurações da janela
        private void ConfigurarJanela()
        {
            // Título da janela
            this.Text = "Jogo da Cobrinha";

            // Largura da janela
            this.Width = 650;

            // Altura da janela
            this.Height = 550;

            // Centraliza a janela da tela
            this.StartPosition = FormStartPosition.CenterScreen;

            // Cor do fundo da janela
            this.BackColor = Color.Black; // preto

            // Evita piscadas durante a renderização (randomizar na tela)
            this.DoubleBuffered = true;

            //  Permite capturar as teclas do teclado
            this.KeyPreview = true;
        }

        // Método é chamado sempre pelo timer
        // Sender -> quem dispara o evento -> Timer
        // E -> Informações extras do evento, tick não envia quase nenhuma informação extra
        // Entãp ele usa: EventArgs.Empty
        private void AtualizarJogo(object sender, EventArgs e)
        {
            // Calcular a próxima posição da cabeça
            Point novaPosicaoDaCabeca = cobrinha.CalcularNovaPosicaoDaCabeca();

            // Verifica se existe colisão na parede
            bool bateuNaParede =
                novaPosicaoDaCabeca.X < 0 ||
                novaPosicaoDaCabeca.X >= quantidadeDeColunas ||
                novaPosicaoDaCabeca.Y < 0 ||
                novaPosicaoDaCabeca.Y >= quantidadeDeLinhas;

            // Verifica colisão com o própio corpo
            bool bateuNoCorpo = cobrinha.BateuNoPropioCorpo
                (novaPosicaoDaCabeca);

            // Se bateu em algo
            if(bateuNaParede || bateuNoCorpo)
            {
                // Finaliza o jogo
                FinalizarJogo();

                // Interompo o método
                return;
            }

            // Verifica se a cobrinha comeu a comida
            bool comeuComida = novaPosicaoDaCabeca == posicaoDaComida;

            // Move a cobrinha
            cobrinha.Mover(novaPosicaoDaCabeca, comeuComida);

            if(comeuComida)
            {
                // Aumenta a pontuação
                pontuacao++;

                // Cria a nova comida
                CriarNovaComida();
            }

            // Solicita redesenho da tela
            this.Invalidate();
        }

        // Método responsavel por desenhartudo na tela
        private void DesenharJogo(object sender, PaintEventArgs e)
        {
            // Objeto gráfico usado para desenhar
            Graphics tela = e.Graphics;
            // Desenha os elementos do jogo
            // MÉTODO D DESENHO D EPONTUAÇÃO
            DesenharPontuação(tela);

            // MÉTODO D EDESENHO DA COBRINHA
            DesenharCobrinha(tela);

            // MÉTODO DE DSENHO DA COMIDA
            DesenharComida(tela);
        }

        // Desenhar pontuação
        private void DesenharPontuação(Graphics tela)
        {
            tela.DrawString(
                // texto exibido
                $"Pontuação: {pontuacao}",

                // Fonte de texto
                new Font("Arial", 16, FontStyle.Bold),

                // Cor de texto
                Brushes.White, // Branco

                // Posição X
                10,

                // Posição Y
                10
            );
        }

        // Desenhar cobrinha
        private void DesenharCobrinha(Graphics tela)
        {
            // Percorre todas as partes do corpo
            foreach(Point parteDoCorpo in cobrinha.PartesDoCorpo)
            {
                // Desenha um retângulo para cada parte do corpo
                tela.FillRectangle(

                    // Cor da cobrinha
                    Brushes.LimeGreen,

                    // Posição X
                    parteDoCorpo.X * tamanhoDoBloco,

                    // Posição Y
                    parteDoCorpo.Y * tamanhoDoBloco * 50,

                    // Largura do bloco
                    tamanhoDoBloco - 2,

                    // Altura do bloco
                    tamanhoDoBloco - 2
                );
            }
        }

        // Desenhar comida
        private void DesenharComida(Graphics tela)
        {
            // Desenhar um círculo vermelho
            tela.FillEllipse(
                // Cor da comida
                Brushes.Red,

                // Posição X
                posicaoDaComida.X * tamanhoDoBloco,
                posicaoDaComida.Y * tamanhoDoBloco * 50,

                // Largura
                tamanhoDoBloco - 2,

                // Altura
                tamanhoDoBloco - 2
            );
        }

        // Detectar teclas pressionadas
        private void DetectarTeclaPressionada(object sender, KeyEventArgs e)
        {
            // Seta pra cima
            if(e.KeyCode == Keys.Up )
            {
                // 0 horizontal e -1 vertical
                cobrinha.MudarDirecao(0, -1);
            }

            // Seta pra baixo
            else if(e.KeyCode == Keys.Down)
            {
                // 0 horizontal e 1 vertical
                cobrinha.MudarDirecao(0, 1);
            }

            // Seta pra esquerda
            else if(e.KeyCode == Keys.Left)
            {
                // -1 horizontal e 0 vertical
                cobrinha.MudarDirecao(-1, 0);
            }

            // Seta pra direita
            else if(e.KeyCode == Keys.Right)
            {
                // 1 horizontal e 0 vertical
                cobrinha.MudarDirecao(1, 0);
            }
        }

        // Criar comida em posição aleátoria
        private void CriarNovaComida()
        {
            // Gera posição X aleátoria
            int posicaoX = geradorAleatorio.Next(0,
                quantidadeDeColunas);

            // gera posição Y aleátoria
            int posicaoY = geradorAleatorio.Next(0,
                quantidadeDeLinhas);

                // Define a posição da comida
                posicaoDaComida = new Point(posicaoX, posicaoY); 

        }

        // Finaliza o jogo
        private void FinalizarJogo()
        {
            // Parar o timer
            temporizadorDoJogo.Stop();

            // Mostra mensagem final
            MessageBox.Show(
                $"Fim de jogo:\nPontuação: {pontuacao}"
                );

            // Reinicia o jogo
            ReiniciarJogo();
        }

        // Reinicia todas as informações do jogo
        private void ReiniciarJogo()
        {
            // Reiniciar a cobrinha
            cobrinha.Reiniciar();

            // Zerar pontuação
            pontuacao = 0;

            // Criar uma nova comida
            CriarNovaComida();

            // Inicia o timer novamente
            temporizadorDoJogo.Start();
        }

    }
}
