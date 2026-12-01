using System;
using System.Collections.Generic;


public class Livro
{
    public string Titulo { get; set;}
    public string Autor { get; set;}
    public int AnoPublicacao { get; set;}

    public Livro(string titulo, string autor, int anoPublicacao){
        Titulo = titulo;
        Autor = autor;
        AnoPublicacao = anoPublicacao;
    }
}

public class Biblioteca
{
    //cria a lista de lisvros sem variavel e essa ação nao tem como ser auterada
    private List<Livro> livros = new List<Livro>();

    public void AdicionarLivro(Livro novoLivro)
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

        //caso n tiver livro registrado ele volta para mensagen anterior
        if (livros.Count == 0)
        {
            Console.WriteLine("Nenhum livro encontrado na Biblioteca.");
            return;
        }

        //Procura na lista de livro e mostra as informaçoes dos livros achados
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
        //sistema de cadastro de livro para abliblioteca
        Biblioteca biblioteca = new Biblioteca();

        char continuar;

        do
        {
            //limpa os textos anteriores
            Console.Clear();
            Console.WriteLine("_________Cadastro dos Livros_________");

            Console.Write("Digite o título do livro: ");
            string titulo = Console.ReadLine();

            Console.Write("Digite o autor do livro: ");
            string autor = Console.ReadLine();

            Console.Write("Digite o ano de publicação do livro: ");
            int anoPublicacao = int.Parse(Console.ReadLine());

            Console.Clear();
            //adiciona o livro na lista dos livros cadastrados
            Livro livro = new Livro(titulo, autor, anoPublicacao);
            biblioteca.AdicionarLivro(livro);
            biblioteca.ListarLivros();
            //adicionar outro livro a lista
            Console.WriteLine("aperte s para dicionar outro livro");
            continuar = char.ToLowerInvariant(Console.ReadKey(true).KeyChar);
        } while (continuar == 's');
    }
}