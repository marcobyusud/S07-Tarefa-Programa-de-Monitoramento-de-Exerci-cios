public class Ciclismo : Atividade
{
    private double _velocidadeMedia;

    public Ciclismo(string dataTreino, int duracaoMinutos, double velocidadeMedia)
        : base(dataTreino, duracaoMinutos)
    {
        _velocidadeMedia = velocidadeMedia;
    }

    public override double CalcularDistancia()
    {
        return (_velocidadeMedia / 60) * PegarDuracao();
    }

    public override double CalcularVelocidade()
    {
        return _velocidadeMedia;
    }

    public override double CalcularRitmo()
    {
        return 60 / _velocidadeMedia;
    }

    protected override string NomeDaAtividade()
    {
        return "Ciclismo";
    }
}
