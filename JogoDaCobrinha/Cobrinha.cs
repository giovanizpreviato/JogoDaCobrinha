using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JogoDaCobrinha
{
    public class Cobrinha
    {
        public List<Point> PartesDoCorpo {  get; private set; }

        public int DirecaoHorizontal { get; private set; }

        public int DirecaoVertical { get; private set; }

        // Controlador da classe
        // Executa automaticamente quando criamos um objeto cobrinha
        public Cobrinha()
        {
            // Cria a linha vazia
            PartesDoCorpo = new List<Point>();

            // Inicializar a cobrinha
            Reiniciar();
        }

        // Método responsável por reiniciar o jogo
        public void Reiniciar()
        {
            // Limpa as partes do corpo da cobrinha
            PartesDoCorpo.Clear();

            // Adiciona a cabeça da cobrinha
            // Define a posição
            // A cobrinha começa na posição x=5 e y=5
            PartesDoCorpo.Add(new Point(5, 5));

            // Define a direção inicial para a direita
            DirecaoHorizontal = 1;

            // Sem movimento vertical
            DirecaoVertical = 0;
        }

        // Retornar a cabeça da cobrinha
        // A cabeça sempre fica na posição 0 da lista
        public Point ObterCabeça()
        {
            return PartesDoCorpo[0];
        }

        // Calcula a próxima posição da cabeça
        public Point CalcularNovaPosicaoDaCabeca()
        {
            // Obter a posição atual da cabeça
            Point cabecaAtual = ObterCabeça();

            // Retorna uma nova posição
            // soma a direção atual nas coordenadas x e y
            return new Point(
                cabecaAtual.X + DirecaoHorizontal,
                cabecaAtual.Y + DirecaoVertical
            );
        }

        // Mover a cobrinha
        public void Mover(Point novaPosicaoDaCabeca, bool comeuComida)
        {
            // Adiciona a nova cabeça no iniico d alista
            PartesDoCorpo.Insert(0, novaPosicaoDaCabeca);

            if( comeuComida )
            {
                // Remover a última parte do corpo
                // Isso cria o efeito de movimento
                PartesDoCorpo.RemoveAt(PartesDoCorpo.Count - 1);
            }

            // Se comeu comida:
            // NÃO remove o último bloco
            // Assim a cobrinha cresce
        }

        // Alterar a direção da cobrinha
        public void MudarDirecao(int novaDirecaoHorizontal, int novaDirecaoVertical)
        {
            // Verifica se o jogador está tentando voltar pra trás
            // Exemplo:
            // Se estiverindo pra DIREITA: DirecaoHorizontal = 1
            // E tentar ir pra ESQUERDA: nova DirecaoHorizontal = -1
            // A soma fica 1 + (-1) = 0
            bool estaTentandoVoltar = DirecaoHorizontal + novaDirecaoHorizontal == 0 && DirecaoVertical + novaDirecaoVertical == 0;

            // Só muda a direção se NÃO estiver tentando voltar
            if (!estaTentandoVoltar)
            {
                DirecaoHorizontal = novaDirecaoHorizontal;
                DirecaoVertical = novaDirecaoVertical;
            }
        }

        // Verifica se a cobrinha bateu no própio corpo
        public bool BateuNoPropioCorpo(Point novaPosicaoDaCabeca)
        {
            // Retorna TRUE se a posição já existe no corpo
            // Retorna FALSE se não existir
            // "Essa posição já existe dentro da lista?" se sim, então a cobrinha bateu nela mesma
            return PartesDoCorpo.Contains(novaPosicaoDaCabeca);
        }
    }
}
