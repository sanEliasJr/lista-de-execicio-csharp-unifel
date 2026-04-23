using System;

namespace ListaDeExercicios.exercicios;

// Decomposição Industrial de Cronometragem 
// ● Contexto: Um sensor de esteira conta o tempo de operação apenas em segundos (ex: 10.000).
// ● Tarefa: Implemente um método que receba esse valor em inteiro e devolva
// para o Main três informações separadas: Horas, Minutos e Segundos
// restantes.
// ● Exigência: Use a ferramenta de passagem de parâmetros que obriga o
// método a devolver esses três valores.
// Proibido usar classes prontas de tempo.


public class Exercicio_3
{
    public void DecomporTempo(int segundos, out int horas, out int minutos, out int segundosRestantes)
    {
        horas = segundos / 3600;
        minutos = (segundos % 3600) / 60;
        segundosRestantes = segundos % 60;
    }
    
}
