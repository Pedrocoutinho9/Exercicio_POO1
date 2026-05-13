using System;

class ExcecaoAcimaDeCem : Exception
{
    public ExcecaoAcimaDeCem(string mensagem) : base(mensagem) { }
}

class Program
{
    static void Main(string[] args)
    {
        double soma = 0;
        int quantidade = 0;

        Console.WriteLine("Digite números para somar (a soma deve ser <= 100):");

        try
        {
            while (true)
            {
                Console.Write("Digite um número: ");
                string entrada = Console.ReadLine();

                
                double numero;
                if (!double.TryParse(entrada, out numero))
                {
                    throw new FormatException("Valor inválido! Digite apenas números.");
                }

                soma += numero;
                quantidade++;

                
                if (soma > 100)
                {
                    throw new ExcecaoAcimaDeCem($"A soma atingiu {soma}, ultrapassando 100!");
                }

                Console.WriteLine($"Soma atual: {soma}");
            }
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"Erro de entrada: {ex.Message}");
        }
        catch (ExcecaoAcimaDeCem ex) 
        {
            Console.WriteLine($"\nExceção: {ex.Message}");
        }
        finally
        {
            
            if (quantidade > 0)
            {
                double somaAntes = soma; 
                Console.WriteLine($"\n--- Resultados ---");
                Console.WriteLine($"Números somados: {quantidade}");
                Console.WriteLine($"Média: {soma / quantidade:F2}");
            }
        }
    }
}