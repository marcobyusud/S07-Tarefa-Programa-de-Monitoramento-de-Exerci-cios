public class Corrida : Atividade
{
    private double _distanciaKm;

    public Corrida(string dataTreino, int duracaoMinutos, double distanciaKm)
        : base(dataTreino, duracaoMinutos)
    {
        _distanciaKm = distanciaKm;
    }

    public override double CalcularDistancia()
    {
        return _distanciaKm;
    }

    public override double CalcularVelocidade()
    {
        return (_distanciaKm / PegarDuracao()) * 60;
    }

    public override double CalcularRitmo()
    {
        return PegarDuracao() / _distanciaKm;
    }

    protected override string NomeDaAtividade()
    {
        return "Corrida";
    }
}
