public class Partida
{
    private int NumeroSecreto;
    public bool Terminou { get; private set; } = false;

    public Partida()
    {
        Random rnd = new Random();
        NumeroSecreto = rnd.Next(1, 101);
    }

    public bool VerificarTentativa(int tentativa)
    {
        if (tentativa == NumeroSecreto)
        {
            Terminou = true;
            return true;
        }
        return false;
    }

    public string Dica(int tentativa)
    {
        if (tentativa < NumeroSecreto)
            return "Tente um número maior!";
        else
            return "Tente um número menor!";
    }
}