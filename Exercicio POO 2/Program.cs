using System;

class Program
{
    static void Main(string[] args)
    {
        int[] vetor = new int[10];

        Console.WriteLine("Preencha o vetor de 10 posições (índices de 0 a 9):");

        while (true)
        {
            Console.WriteLine("\nDigite 'sair' para encerrar.");

            
            Console.Write("Informe a posição (0 a 9): ");
            string entradaPosicao = Console.ReadLine();

            if (entradaPosicao.ToLower() == "sair") break;

            
            Console.Write("Informe o valor: ");
            string entradaValor = Console.ReadLine();

            try
            {
                
                int valor = int.Parse(entradaValor);
                int posicao = int.Parse(entradaPosicao);

                
                if (posicao < 0 || posicao >= vetor.Length)
                {
                    throw new IndexOutOfRangeException($"Posição {posicao} não existe no vetor!");
                }

                vetor[posicao] = valor;
                Console.WriteLine($"✓ vetor[{posicao}] = {valor} inserido com sucesso!");
            }
            catch (FormatException)
            {
                Console.WriteLine("Erro: valor ou posição informados não são números!");
            }
            catch (IndexOutOfRangeException ex)
            {
                Console.WriteLine($"Erro: {ex.Message}");
            }
        }

        
        Console.WriteLine("\n--- Vetor final ---");
        for (int i = 0; i < vetor.Length; i++)
        {
            Console.WriteLine($"vetor[{i}] = {vetor[i]}");
        }
    }
}