using System;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        int opcao = -1;

        while (opcao != 0)
        {
            Console.Clear();
            Console.WriteLine("=== LABORATORIO BIG O ===\n");
            Console.WriteLine("Escolha um algoritmo para testar:\n");
            Console.WriteLine("1 - Acesso a Array [O(1)]");
            Console.WriteLine("2 - Busca Binária [O(log n)]");
            Console.WriteLine("3 - Busca Linear [O(n)]");
            Console.WriteLine("4 - Bubble Sort [O(n²)]");
            Console.WriteLine("5 - Fibonacci Recursivo [O(2^n)]");
            Console.WriteLine("0 - Sair");

            Console.Write("\nOpção: ");
            opcao = Convert.ToInt32(Console.ReadLine());

            switch (opcao)
            {
                case 1:
                    AcessoArray();
                    break;

                case 2:
                    BuscaBinaria();
                    break;

                case 3:
                    BuscaLinear();
                    break;

                case 4:
                    BubbleSort();
                    break;

                case 5:
                    FibonacciTeste();
                    break;
            }

            if (opcao != 0)
            {
                Console.WriteLine("\nPressione qualquer tecla...");
                Console.ReadKey();
            }
        }
    }

    static void AcessoArray()
    {
        int[] array = new int[100000];
        array[50000] = 123;

        Stopwatch sw = Stopwatch.StartNew();

        int valor = array[50000];

        sw.Stop();

        Console.WriteLine("\nExecutando acesso ao array...");
        Console.WriteLine($"Valor encontrado: {valor}");
        Console.WriteLine($"Tempo: {sw.ElapsedMilliseconds} ms | Complexidade: O(1)");
    }

    static void BuscaLinear()
    {
        int[] array = new int[100000];
        for (int i = 0; i < array.Length; i++)
            array[i] = i;

        int alvo = 99999;

        Stopwatch sw = Stopwatch.StartNew();

        int posicao = -1;

        for (int i = 0; i < array.Length; i++)
        {
            if (array[i] == alvo)
            {
                posicao = i;
                break;
            }
        }

        sw.Stop();

        Console.WriteLine("\nExecutando Busca Linear...");
        Console.WriteLine($"Posição encontrada: {posicao}");
        Console.WriteLine($"Tempo: {sw.ElapsedMilliseconds} ms | Complexidade: O(n)");
    }

    static void BuscaBinaria()
    {
        int[] array = new int[100000];
        for (int i = 0; i < array.Length; i++)
            array[i] = i;

        int alvo = 90000;

        int inicio = 0;
        int fim = array.Length - 1;

        Stopwatch sw = Stopwatch.StartNew();

        int posicao = -1;

        while (inicio <= fim)
        {
            int meio = (inicio + fim) / 2;

            if (array[meio] == alvo)
            {
                posicao = meio;
                break;
            }
            else if (array[meio] < alvo)
                inicio = meio + 1;
            else
                fim = meio - 1;
        }

        sw.Stop();

        Console.WriteLine("\nExecutando Busca Binária...");
        Console.WriteLine($"Posição encontrada: {posicao}");
        Console.WriteLine($"Tempo: {sw.ElapsedMilliseconds} ms | Complexidade: O(log n)");
    }

    static void BubbleSort()
    {
        int tamanho = 5000;
        int[] array = new int[tamanho];
        Random rand = new Random();

        for (int i = 0; i < tamanho; i++)
            array[i] = rand.Next(10000);

        Stopwatch sw = Stopwatch.StartNew();

        for (int i = 0; i < tamanho - 1; i++)
        {
            for (int j = 0; j < tamanho - i - 1; j++)
            {
                if (array[j] > array[j + 1])
                {
                    int temp = array[j];
                    array[j] = array[j + 1];
                    array[j + 1] = temp;
                }
            }
        }

        sw.Stop();

        Console.WriteLine($"\nExecutando Bubble Sort com {tamanho} itens...");
        Console.WriteLine($"Tempo: {sw.ElapsedMilliseconds} ms | Complexidade: O(n²)");
    }

    static int Fibonacci(int n)
    {
        if (n <= 1)
            return n;

        return Fibonacci(n - 1) + Fibonacci(n - 2);
    }

    static void FibonacciTeste()
    {
        int n = 35;

        Stopwatch sw = Stopwatch.StartNew();

        int resultado = Fibonacci(n);

        sw.Stop();

        Console.WriteLine($"\nCalculando Fibonacci({n})...");
        Console.WriteLine($"Resultado: {resultado}");
        Console.WriteLine($"Tempo: {sw.ElapsedMilliseconds} ms | Complexidade: O(2^n)");
    }
}