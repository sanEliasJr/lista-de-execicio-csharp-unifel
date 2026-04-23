using System;
using ListaDeExercicios.exercicios.exercicio_4;
namespace ListaDeExercicios.exercicios;

// Triagem de Carga em Balança de Rodovia Receba o peso atual da carga e o
// peso limite da via.
// ● Tarefa: Crie um segundo arquivo chamado Fiscalizacao.cs. Dentro dele, crie
// um método para validar o peso.
// ● Regra: Calcule a tolerância de 5% sobre o limite da via.
// ● Caso o peso da carga seja igual ou menor que o limite da via, exiba
// "Liberado". Se estiver acima do limite, mas dentro dos 5%, exiba
// "Advertência", Mas se estourar os 5%, exiba "Retido".
// ● OBS: O método deve retornar estes possíveis textos. A impressão final deve
// ser feita no Main.
// ● Exigência: O Main deve estar no Program.cs e invocar o método que está no
// arquivo Fiscalizacao.cs.
// ● Use os modificadores de acesso apropriados (dê o acesso ao uso do método,
// mas não o poder de alterar seus membros internos)!

public class Exercicio_4
{
    public void ValidarPeso(double pesoAtual, double pesoLimite)
    {
        Fiscalizacao fiscalizacao = new Fiscalizacao();
        string resultado = fiscalizacao.ValidarPeso(pesoAtual, pesoLimite);
        Console.WriteLine($"Resultado da fiscalização: {resultado}");
    }


}
