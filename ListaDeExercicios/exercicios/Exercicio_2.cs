using System;

namespace ListaDeExercicios.exercicios;

// Um banco quer testar a precisão de ativos.
// ● Tarefa: Receba três valores (guarde cada um em separado): 0.1, 0.1 e 0.1.
// Após isso, crie um método que receba e realize a soma destes 3 valores e
// teste se o resultado é exatamente 0.3.
// ● Saída: O método deve exibir o resultado da comparação direta (True ou
// False) numa mensagem final.
// Se seu código gerar True, seu exercício já está certo. Parabéns.
// ● Desafio: Se o resultado for False, descubra o motivo e gere um comentário
// com sua solução (o que você descobriu de problema, e o que foi necessário
// fazer para solucionar).
// Após isso, altere o código de modo a dar True no resultado.
// ● OBS: A mensagem de resultado deve ser impressa dentro do método, e
// precisa se parecer com isso: “Soma é 0.3? [True ou False vindo da sua
// lógica]”


public class Exercicio_2
{
    public bool CalcularSoma(double valor1, double valor2, double valor3)
    {
        double soma = valor1 + valor2 + valor3;
        if (soma == 0.3)
        {
            return true;
        }
        // O motivo pelo qual a comparação direta retorna False é devido à forma como os números de ponto flutuante são representados em computadores. 
        // A soma de 0.1 + 0.1 + 0.1 pode resultar em um valor ligeiramente diferente de 0.3 devido a imprecisões na representação binária desses números.
        // Para solucionar esse problema, podemos usar uma abordagem de comparação com uma margem de erro (epsilon) em vez de comparar diretamente os valores. 
        // Isso significa que, em vez de verificar se a soma é exatamente igual a 0.3, verificamos se a diferença entre a soma e 0.3 é menor do que um valor muito pequeno (epsilon).
        double epsilon = 0.0000001; // Definindo uma margem de erro pequena
        if (Math.Abs(soma - 0.3) < epsilon)
        {
            return true;
        }
        return false;
    }
}
