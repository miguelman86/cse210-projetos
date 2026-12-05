using System;
// Criatividade: Adicionei a subclasse MetaNegativa para registar hábitos negativos que subtraem pontos
// da pontuação total do utilizador, aplicando herança e polimorfismo com os métodos da classe base Meta.
class Program
{
    static void Main(string[] args)
    {
        GerenciadorDeMetas gerenciador = new GerenciadorDeMetas();
        gerenciador.Iniciar();
    }
}