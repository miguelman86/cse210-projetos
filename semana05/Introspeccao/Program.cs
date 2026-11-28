using System;

// Além dos requisitos básicos:
// - Rastreamento de quantas vezes cada atividade (respiração, reflexão e listagem)
//   foi concluída durante a sessão, exibido no menu e no resumo ao sair.
// - Garantia de que nenhuma pergunta ou mensagem aleatória seja repetida até que
//   todas tenham sido exibidas pelo menos uma vez (reiniciando o ciclo após esgotar).

class Program
{
    static void Main(string[] args)
    {
        int contadorRespiracao = 0;
        int contadorReflexao = 0;
        int contadorListagem = 0;
        string escolha;

        do
        {
            Console.Clear();
            Console.WriteLine("Opções do menu:");
            Console.WriteLine($"  1. Iniciar atividade de respiração ({contadorRespiracao} vezes)");
            Console.WriteLine($"  2. Iniciar atividade de reflexão ({contadorReflexao} vezes)");
            Console.WriteLine($"  3. Iniciar atividade de listagem ({contadorListagem} vezes)");
            Console.WriteLine("  4. Sair");
            Console.Write("Selecione uma opção do menu: ");

            escolha = Console.ReadLine() ?? "";

            if (escolha == "1")
            {
                AtividadeDeRespiracao respiracao = new AtividadeDeRespiracao();
                respiracao.Executar();
                contadorRespiracao++;
                Console.Write("Pressione Enter para voltar ao menu...");
                Console.ReadLine();
                Console.Clear();
                escolha = "";
            }

            else if (escolha == "2")
            {
                AtividadeDeReflexao reflexao = new AtividadeDeReflexao();
                reflexao.Executar();
                contadorReflexao++;
                Console.Write("Pressione Enter para voltar ao menu...");
                Console.ReadLine();
                Console.Clear();
                escolha = "";
            }

            else if (escolha == "3")
            {
                AtividadeDeListagem listagem = new AtividadeDeListagem();
                listagem.Executar();
                contadorListagem++;
                Console.Write("Pressione Enter para voltar ao menu...");
                Console.ReadLine();
                Console.Clear();
                escolha = "";
            }

            else if (escolha == "4")
            {
                Console.Clear();
            }

            else
            {
                Console.WriteLine("Opção inválida. Tente novamente.");
                System.Threading.Thread.Sleep(1200);
                Console.Clear();
                escolha = "";
            }
        } while (escolha != "4");

        Console.Clear();

        Console.WriteLine("Resumo da sessão:");
        Console.WriteLine($"  - Atividade de respiração: {contadorRespiracao}");
        Console.WriteLine($"  - Atividade de reflexão: {contadorReflexao}");
        Console.WriteLine($"  - Atividade de listagem: {contadorListagem}");

        Console.Write("Pressione Enter para sair do programa...");
        Console.ReadLine();


    }
}