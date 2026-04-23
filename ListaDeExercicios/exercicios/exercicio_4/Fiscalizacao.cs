using System;

namespace ListaDeExercicios.exercicios.exercicio_4;

public class Fiscalizacao
{
    public string ValidarPeso(double pesoAtual, double pesoLimite)
    {
        double tolerancia = pesoLimite * 0.05; // 5% de tolerância
        double limiteComTolerancia = pesoLimite + tolerancia;

        if (pesoAtual <= pesoLimite)
        {
            return "Liberado";
        }
        else if (pesoAtual > pesoLimite && pesoAtual <= limiteComTolerancia)
        {
            return "Advertência";
        }
        else
        {
            return "Retido";
        }
    }
}
