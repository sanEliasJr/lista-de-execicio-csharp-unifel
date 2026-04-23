using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ListaDeExercicios.exercicios
{
    // 01. Operação de Reposição Local Crie um programa para uma importadora de
    // hardware.Receba a categoria(texto) e a quantidade de itens.
    //      ● Regras: O Main deve invocar um método e passar os dados para ele, que
    //        por sua vez deverá realizar o teste lógico e retornar um valor booleano
    //        indicando se a reposição é necessária.
    //      ● De volta ao Main, use o retorno para imprimir "REPOSIÇÃO SOLICITADA" (se
    //        true) ou "ESTOQUE INTEGRAL" (se false).
    //      ● No método: Se a categoria for "Acessórios", o estoque mínimo deve ser 15.
    //        Se "Periférico", o estoque mínimo deve ser 25. Outras categorias, mínimo de
    //        10.


    class Exercicio_1
    {
    
       public bool CalcularReposicao(string categoria, int quantidadeItens)
       {
            if(categoria.ToLower() == "acessórios" && quantidadeItens <= 15)
            {
                return true;
            }
            if(categoria.ToLower() == "periférico" && quantidadeItens <= 10)
            {
                return true;
            }

            if (quantidadeItens <= 10)
            {
                return true;
            }
            return false;
       }
    }
}
