public interface IJogador
{
    string Nome { get; }
    int TentativasRestantes { get; }
    void UsarTentativa();
}