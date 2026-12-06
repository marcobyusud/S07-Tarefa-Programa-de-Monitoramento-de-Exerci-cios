using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Atividade> treinos = new List<Atividade>();

        Corrida corridaManha = new Corrida("12 Abr 2026", 42, 6.3);
        Ciclismo pedalTarde = new Ciclismo("15 Abr 2026", 55, 22.8);
        Natacao nadoPiscina = new Natacao("17 Abr 2026", 36, 26);
        Corrida corridaLeve = new Corrida("19 Abr 2026", 25, 3.5);

        treinos.Add(corridaManha);
        treinos.Add(pedalTarde);
        treinos.Add(nadoPiscina);
        treinos.Add(corridaLeve);

        Console.WriteLine("=== Registro Semanal de Exercícios ===");
        Console.WriteLine();

        int tempoTotal = 0;
        double distanciaTotal = 0;

        foreach (Atividade treino in treinos)
        {
            Console.WriteLine(treino.ObterResumo());
            tempoTotal += treino.PegarDuracao();
            distanciaTotal += treino.CalcularDistancia();
        }

        Console.WriteLine();
        Console.WriteLine($"Total de atividades: {treinos.Count}");
        Console.WriteLine($"Tempo total: {tempoTotal} min");
        Console.WriteLine($"Distância total: {distanciaTotal:0.0} km");
    }
}
