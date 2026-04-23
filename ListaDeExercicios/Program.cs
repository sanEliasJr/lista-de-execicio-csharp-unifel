using ListaDeExercicios.exercicios;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Olá, seja bem-vindo à lista de exercícios de C#!");
        Console.WriteLine("Exercícios 1: ");

        Exercicio_1 exercicio1 = new Exercicio_1();

        string categoria = "Periférico";
        int quantidadeItens = 24;

        Console.WriteLine($"Categoria: {categoria}, Quantidade de Itens: {quantidadeItens}");

        if (exercicio1.CalcularReposicao(categoria, quantidadeItens)) 
        {
            Console.WriteLine("REPOSIÇÃO SOLICITADA");
        }
        else
        {
            Console.WriteLine("ESTOQUE INTEGRA");
        }
    }
}
