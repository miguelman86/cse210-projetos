using System;
using System.Collections.Generic;
using System.IO;
public class GerenciadorDeMetas
{
    private List<Meta> _metas;
    private int _pontos;
    public GerenciadorDeMetas()
    {
        _metas = new List<Meta>();
        _pontos = 0;
    }
    public void Iniciar()
    {
        string opcao = "";
        while (opcao != "6")
        {
            ExibirInfoJogador();
            Console.WriteLine("Opções do Menu:");
            Console.WriteLine("1. Criar Nova Meta");
            Console.WriteLine("2. Listar Metas");
            Console.WriteLine("3. Guardar Metas");
            Console.WriteLine("4. Carregar Metas");
            Console.WriteLine("5. Registrar Evento");
            Console.WriteLine("6. Sair");
            Console.Write("Escolha uma opção: ");
            opcao = Console.ReadLine() ?? "";

            if (opcao == "1")
            {
                CriarMeta();
            }
            else if (opcao == "2")
            {
                ListarDetalhesDasMetas();
            }
            else if (opcao == "3")
            {
                SalvarMetas();
            }
            else if (opcao == "4")
            {
                CarregarMetas();
            }
            else if (opcao == "5")
            {
                RegistrarEvento();
            }
            else if (opcao == "6")
            {
                Console.WriteLine("Encerrando o programa...");
            }
            else
            {
                Console.WriteLine("Opção invalida. Tente novamente.");
            }
        }
    }
    public void ExibirInfoJogador()
    {
        Console.WriteLine($"\nTem atualmente {_pontos} pontos.\n");
    }
    public void ListarNomesDasMetas()
    {
        Console.WriteLine("As suas metas são:");
        for (int i = 0; i < _metas.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_metas[i].ObterDetalhesEmTexto()}");
        }
    }
    public void ListarDetalhesDasMetas()
    {
        Console.WriteLine("\nAs metas registadas são:");
        if (_metas.Count == 0)
        {
            Console.WriteLine("  Nenhuma meta encontrada.");
            return;
        }

        for (int i = 0; i < _metas.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {_metas[i].ObterDetalhesEmTexto()}");
        }
    }
    public void CriarMeta()
    {
        Console.WriteLine("\nOs tipos de metas disponíveis são:");
        Console.WriteLine("  1. Meta Simples");
        Console.WriteLine("  2. Meta Eterna");
        Console.WriteLine("  3. Meta de Lista de Verificação");
        Console.WriteLine("  4. Meta Negativa");
        Console.Write("Qual o tipo de meta que pretende criar? ");
        string selecao = Console.ReadLine() ?? "";

        Console.Write("Qual é o nome da sua meta? ");
        string nome = Console.ReadLine() ?? "";

        Console.Write("Escreva uma breve descrição da meta: ");
        string descricao = Console.ReadLine() ?? "";

        Console.Write("Quantos pontos estão associados a esta meta? ");
        int pontos = int.Parse(Console.ReadLine() ?? "0");

        if (selecao == "1")
        {
            _metas.Add(new MetaSimples(nome, descricao, pontos));
        }
        else if (selecao == "2")
        {
            _metas.Add(new MetaEterna(nome, descricao, pontos));
        }
        else if (selecao == "3")
        {
            Console.Write("Quantas vezes esta meta precisa de ser concluída para receber um bónus? ");
            int total = int.Parse(Console.ReadLine() ?? "1");

            Console.Write("Qual é o valor do bónus ao concluir o total de vezes? ");
            int bonus = int.Parse(Console.ReadLine() ?? "0");

            _metas.Add(new MetaDeListaDeTarefas(nome, descricao, pontos, total, bonus));
        }
        else if (selecao == "4")
        {
            _metas.Add(new MetaNegatividade(nome, descricao, pontos));
        }
        else
        {
            Console.WriteLine("Tipo de meta inválido.");
        }
    }
    public void RegistrarEvento()
    {
        if (_metas.Count == 0)
        {
            Console.WriteLine("\nNão existem metas para registar eventos.");
            return;
        }

        Console.WriteLine("\nQual meta concluiu?");
        ListarNomesDasMetas();
        Console.Write("Escolha o número da meta: ");

        if (int.TryParse(Console.ReadLine(), out int index) && index >= 1 && index <= _metas.Count)
        {
            Meta metaSelecionada = _metas[index - 1];
            bool jaEstavaConcluida = metaSelecionada.EstaConcluida();
            metaSelecionada.RegistrarEvento();

            int pontosGanhos = 0;

            if (jaEstavaConcluida == false)
            {
                pontosGanhos = metaSelecionada.ObterPontos();
                _pontos += pontosGanhos;

                if (metaSelecionada is MetaDeListaDeTarefas checklist)
                {
                    if (metaSelecionada.EstaConcluida() == true)
                    {
                        pontosGanhos += checklist.ObterBonus();
                        _pontos += checklist.ObterBonus();
                    }
                }
            }

            if (pontosGanhos < 0)
            {
                Console.WriteLine($"\nAtenção! Perdeu {Math.Abs(pontosGanhos)} pontos!");
            }
            else
            {
                Console.WriteLine($"\nParabéns! Ganhou {pontosGanhos} pontos!");
            }

            Console.WriteLine($"Tem agora {_pontos} pontos.");
        }
        else
        {
            Console.WriteLine("Seleção inválida.");
        }
    }
    public void SalvarMetas()
    {
        Console.Write("Qual é o nome do ficheiro para guardar as metas? ");
        string ficheiro = Console.ReadLine() ?? "metas.txt";

        using (StreamWriter outputFile = new StreamWriter(ficheiro))
        {
            outputFile.WriteLine(_pontos);

            foreach (Meta goal in _metas)
            {
                outputFile.WriteLine(goal.ObterRepresentacaoEmTexto());
            }
        }

        Console.WriteLine("Metas guardadas com sucesso.");
    }
    public void CarregarMetas()
    {
        Console.Write("Qual é o nome do ficheiro de onde pretende carregar as metas? ");
        string filename = Console.ReadLine() ?? "metas.txt";

        if (!File.Exists(filename))
        {
            Console.WriteLine("Ficheiro não encontrado.");
            return;
        }

        string[] lines = File.ReadAllLines(filename);
        if (lines.Length == 0)
        {
            return;
        }

        _metas.Clear();
        _pontos = int.Parse(lines[0]);

        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i];
            string[] typeAndData = line.Split(':');
            string goalType = typeAndData[0];
            string[] parts = typeAndData[1].Split(',');

            if (goalType == "MetaSimples")
            {
                string name = parts[0];
                string description = parts[1];
                int points = int.Parse(parts[2]);
                bool isComplete = bool.Parse(parts[3]);

                _metas.Add(new MetaSimples(name, description, points, isComplete));
            }
            else if (goalType == "MetaEterna")
            {
                string name = parts[0];
                string description = parts[1];
                int points = int.Parse(parts[2]);

                _metas.Add(new MetaEterna(name, description, points));
            }
            else if (goalType == "MetaDeListaDeTarefas")
            {
                string name = parts[0];
                string description = parts[1];
                int points = int.Parse(parts[2]);
                int target = int.Parse(parts[3]);
                int bonus = int.Parse(parts[4]);
                int amountCompleted = int.Parse(parts[5]);

                _metas.Add(new MetaDeListaDeTarefas(name, description, points, target, bonus, amountCompleted));
            }
            else if (goalType == "MetaNegatividade")
            {
                string name = parts[0];
                string description = parts[1];
                int points = int.Parse(parts[2]);

                _metas.Add(new MetaNegatividade(name, description, points));
            }
        }
    }
}