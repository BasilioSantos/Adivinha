class Program
{
    static void Main(string[] args)
    {
        Console.Write("Digite 1 para jogador humano ou 2 para bot: ");
        string tipo = Console.ReadLine();

        if (tipo == "1")
        {
            Console.Write("Digite seu nome: ");
            string nome = Console.ReadLine();
            var jogador = new JogadorHumano(nome);
            var gerenciador = new GerenciadorDeJogo<JogadorHumano>(jogador);
            gerenciador.Jogar();
        }
        else
        {
            var bot = new JogadorBot();
            var gerenciador = new GerenciadorDeJogo<JogadorBot>(bot);
            gerenciador.Jogar();
        }
    }
}