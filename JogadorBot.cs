public class JogadorBot : BaseJogador
{
    private Random random = new Random();

    public JogadorBot() : base("BOT") {}

    public override int FazerJogada()
    {
        int jogada = random.Next(1, 101);
        Console.WriteLine($"BOT jogou: {jogada}");
        return jogada;
    }
}