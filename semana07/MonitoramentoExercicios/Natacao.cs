public class Natacao : Atividade
{
    private int _quantidadeVoltas;

    public Natacao(string dataTreino, int duracaoMinutos, int quantidadeVoltas)
        : base(dataTreino, duracaoMinutos)
    {
        _quantidadeVoltas = quantidadeVoltas;
    }

    public override double CalcularDistancia()
    {
        double metros = _quantidadeVoltas * 50;
        return metros / 1000;
    }

    public override double CalcularVelocidade()
    {
        double distancia = CalcularDistancia();
        return (distancia / PegarDuracao()) * 60;
    }

    public override double CalcularRitmo()
    {
        double velocidade = CalcularVelocidade();
        return 60 / velocidade;
    }

    protected override string NomeDaAtividade()
    {
        return "Natação";
    }
}
