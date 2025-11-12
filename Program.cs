using System;

public class BuscaNoVetor
{
    public static void Main(string[] args)
    {
        // 1. Definição do vetor com 10 elementos (nomes ou números)
        string[] vetor = new string[] {
            "Alice", "Bob", "Charlie", "David", "Eve",
            "Felipe", "Guilherme", "Helena", "Igor", "Julia"
        };

        // Variável para armazenar o elemento a ser pesquisado
        string elementoPesquisado;
        
        // Variável para armazenar a posição encontrada. -1 indica 'não encontrado'.
        int posicaoEncontrada = -1;

        // 2. Solicita a entrada de dados ao usuário
        Console.WriteLine("Vetor de busca: ");
        Console.WriteLine($"[{string.Join(", ", vetor)}]"); // Exibe o vetor
        Console.WriteLine("------------------------------------------");
        
        Console.Write("Digite o nome ou número a ser pesquisado: ");
        elementoPesquisado = Console.ReadLine();
        
        // Checa se a entrada não é nula ou vazia (boa prática)
        if (string.IsNullOrEmpty(elementoPesquisado))
        {
            Console.WriteLine("❌ Pesquisa inválida. Digite um valor.");
            return;
        }

        // 3. Efetua a Busca Linear no vetor
        for (int i = 0; i < vetor.Length; i++)
        {
            // Compara o elemento do vetor com o elemento pesquisado.
            // StringComparison.OrdinalIgnoreCase permite comparação não sensível a maiúsculas/minúsculas.
            if (string.Equals(vetor[i], elementoPesquisado, StringComparison.OrdinalIgnoreCase))
            {
                posicaoEncontrada = i; // Armazena a posição (índice)
                break;                 // Encerra o loop assim que encontra a primeira ocorrência
            }
        }

        // 4. Retorna o resultado da busca
        Console.WriteLine("------------------------------------------");
        if (posicaoEncontrada != -1)
        {
            // Caso encontrado: retorna a posição
            // Adicionamos +1 para exibir a posição de forma mais intuitiva para o usuário (1 a 10)
            Console.WriteLine($"✅ Ocorrência válida! O elemento '{elementoPesquisado}' foi encontrado na **posição {posicaoEncontrada + 1}** (índice {posicaoEncontrada}).");
        }
        else
        {
            // Caso não encontrado: exibe a mensagem
            Console.WriteLine($"❌ **Não encontrado**! O elemento '{elementoPesquisado}' não está presente no vetor.");
        }
    }
}