public class JogadorHumano : BaseJogador
{
    public JogadorHumano(string nome) : base(nome) {}

    public override int FazerJogada()
    {
        Console.Write("Digite um número: ");
        int tentativa;
        while (!int.TryParse(Console.ReadLine(), out tentativa))
        {
            Console.WriteLine("Entrada inválida. Tente novamente.");
        }
        return tentativa;
    }
}