public abstract class BaseJogador : IJogador
{
    public string Nome { get; protected set; }
    public int TentativasRestantes { get; protected set; }

    public BaseJogador(string nome, int tentativas = 10)
    {
        Nome = nome;
        TentativasRestantes = tentativas;
    }

    public void UsarTentativa()
    {
        TentativasRestantes--;
    }

    // Método que poderá ser sobrescrito por bots
    public abstract int FazerJogada();
}