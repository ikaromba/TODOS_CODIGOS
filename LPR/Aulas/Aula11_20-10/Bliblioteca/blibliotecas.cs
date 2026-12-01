using System;
using System.Collections.Generic;

public class Livro
{
    public string Titulo { get; set;}
    public string Autor { get; set;}
    public int Publica { get; set;}

    public Livro(string titulo, string autor, int publica){
        Titulo = titulo;
        Autor = autor;
        Publica = publica;
    }
}

public class Bliblioteca
{
    //cria a lista de lisvros sem variavel e essa ação nao tem como ser auterada
    private List<Livro> livros = new List<Livro>();

    public void novoLivro(Livro novoLivro)
    {
        if(novoLivro != null)
        {
            livros.Add(novoLivro);
            Console.WriteLine($"Livro \"{novoLivro.Titulo}\" o livro foi adicionado");
        }
    }

    public void ListarLivros()
    {
        Console.WriteLine("____________________________________________________");
        Console.WriteLine("___________Lista de Livros na Biblioteca___________");
        Console.WriteLine("____________________________________________________");

        if (livros.Count == 0)
        {
            Console.WriteLine("Nenhum livro encontrado na Biblioteca.");
            return;
        }

        foreach (Livro livro in livros)
        {
            Console.WriteLine($"Título: {livro.Titulo} | Autor: {livro.Autor} | Ano de Publicação: {livro.AnoPublicacao}");
        }
    }
}

class Sistema
{
    static void Main()
    {
        Biblioteca biblioteca = new Biblioteca();

        Console.Clear();
        Console.WriteLine("_________Cadastro dos Livros_________");

        Console.Write("Digite o título do livro: ");
        string titulo = Console.ReadLine();

        Console.Write("Digite o autor do livro: ");
        string autor = Console.ReadLine();

        Console.Write("Digite o ano de publicação do livro: ");
        int anoPublicacao = int.Parse(Console.ReadLine());

        Livro livro = new Livro(titulo, autor, anoPublicacao);
        biblioteca.AdicionarLivro(livro);
        biblioteca.ListarLivros();
    }
}
