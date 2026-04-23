using ListaDeExercicios.exercicios;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Olá, seja bem-vindo à lista de exercícios de C#!");
        Console.WriteLine("Exercícios 2: ");

        Exercicio_2 exercicio2 = new Exercicio_2();

        bool resultado = exercicio2.CalcularSoma(0.1, 0.1, 0.1);
        Console.WriteLine($"Soma é 0.3? {resultado}");
    }
}
