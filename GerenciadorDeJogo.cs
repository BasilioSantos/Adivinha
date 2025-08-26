public class GerenciadorDeJogo<T> where T : BaseJogador
{
    private T jogador;
    private Partida partida;

    public GerenciadorDeJogo(T jogador)
    {
        this.jogador = jogador;
        this.partida = new Partida();
    }

    public void Jogar()
    {
        Console.WriteLine($"Iniciando jogo para: {jogador.Nome}");

        while (!partida.Terminou && jogador.TentativasRestantes > 0)
        {
            int tentativa = jogador.FazerJogada();
            jogador.UsarTentativa();

            if (partida.VerificarTentativa(tentativa))
            {
                Console.WriteLine($"Parabéns, {jogador.Nome}! Você acertou!");
                return;
            }
            else
            {
                Console.WriteLine(partida.Dica(tentativa));
            }
        }

        Console.WriteLine("Fim de jogo! Você perdeu.");
    }
}