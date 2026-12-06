public abstract class Atividade
{
    private string _dataTreino;
    private int _duracaoMinutos;

    public Atividade(string dataTreino, int duracaoMinutos)
    {
        _dataTreino = dataTreino;
        _duracaoMinutos = duracaoMinutos;
    }

    public string PegarData()
    {
        return _dataTreino;
    }

    public int PegarDuracao()
    {
        return _duracaoMinutos;
    }

    public abstract double CalcularDistancia();
    public abstract double CalcularVelocidade();
    public abstract double CalcularRitmo();

    protected virtual string NomeDaAtividade()
    {
        return "Exercício";
    }

    public virtual string ObterResumo()
    {
        string distancia = CalcularDistancia().ToString("0.0");
        string velocidade = CalcularVelocidade().ToString("0.0");
        string ritmo = CalcularRitmo().ToString("0.00");

        return $"{_dataTreino} {NomeDaAtividade()} ({_duracaoMinutos} min): Distância {distancia} km, Velocidade: {velocidade} km/h, Ritmo: {ritmo} min por km";
    }
}
