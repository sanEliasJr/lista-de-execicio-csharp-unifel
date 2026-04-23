using ListaDeExercicios.exercicios;

class Program
{

    static void Main(string[] args)
    {
        Console.WriteLine("Olá, seja bem-vindo à lista de exercícios de C#!");
        Console.WriteLine("Exercícios 3: ");

        Exercicio_3 exercicio3 = new Exercicio_3();

        exercicio3.DecomporTempo(10000, out int horas, out int minutos, out int segundosRestantes);
        Console.WriteLine($"Tempo decomposto: {horas} horas, {minutos} minutos, {segundosRestantes} segundos");
    }
}
