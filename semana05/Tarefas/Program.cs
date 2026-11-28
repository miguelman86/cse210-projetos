using System;

class Program
{
    static void Main(string[] args)
    {
    
        Tarefa tarefaBase = new Tarefa("Samuel Silva", "Multiplicação");
        Console.WriteLine(tarefaBase.ObterResumo());
        Console.WriteLine();

        TarefaDeMatematica tarefaMatematica = new TarefaDeMatematica(
            "Roberta Rodrigues",
            "Fração",
            "7.3",
            "8-19"
        );
        Console.WriteLine(tarefaMatematica.ObterResumo());
        Console.WriteLine(tarefaMatematica.ObterListaDeTarefas());
        Console.WriteLine();

    
        TarefaDeRedacao tarefaRedacao = new TarefaDeRedacao(
            "Maria Antunes",
            "História da Europa",
            "As Causas da Segunda Guerra Mundial"
        );
        Console.WriteLine(tarefaRedacao.ObterResumo());
        Console.WriteLine(tarefaRedacao.ObterInformacoesDaRedacao());
    }
}