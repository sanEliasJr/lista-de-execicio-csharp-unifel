using ListaDeExercicios.exercicios;

class Program
{

    static void Main(string[] args)
    {
        Console.WriteLine("Olá, seja bem-vindo à lista de exercícios de C#!");
        Console.WriteLine("Exercícios 4: ");

        Exercicio_4 exercicio4 = new Exercicio_4();

        exercicio4.ValidarPeso(1000, 900);
    }
}
