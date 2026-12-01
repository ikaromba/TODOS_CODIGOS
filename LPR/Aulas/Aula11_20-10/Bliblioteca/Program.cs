using System;
using System.Collections.Generic;

public class Livro
{
    public string Titulo { get; set;}
    public string Autor { get; set;}
    public int Publica { get; set;}
}

public class Bliblioteca
{
    //usamos o private para as outras classe nao auterarem os dados
    ///metodo para adiconar livro
    public List<Livro> Livros = new List<Livro>();
 
    public void AdicionarLivro(Livro novoLivro)
    {
       
           if (novoLivro != null)
            {
                Livros.Add(novoLivro);
                //O $ serve para colocar varias variaveis dentro do texto
                Console.WriteLine($"Livro \"{novoLivro.Titulo}\" Livro adicionado");
            }
        
    }

    //metodo para listar os livros 
    public void ListarLivros()
    {
        Console.WriteLine("____________________________________________________");
        Console.WriteLine("Lista de Livros na Biblioteca:");
        Console.WriteLine("____________________________________________________");

         //se não tiver nada na lista da bliblioteca ela mostra a mendagem
        if (Livros.Count == 0)
        {
            Console.WriteLine("Nenhum livro encontrado na Bliblioteca.");
            return;
        }

        foreach (Livro livro in Livros)
        {
            Console.WriteLine($"Título: {livro.Titulo} | Autor: {livro.Autor} | Ano de Publicação: {livro.Publica}");
        }
    }
    
}

class Sistema
{
    static void Main()
    {
        Console.Clear();
        Console.WriteLine("_________Cadastro dos Livros_________");
        Console.Write("Digite o título do livro: ");
        string Titulo = Console.ReadLine();

        Console.Write("Digite o autor do livro: ");
        string Autor = Console.ReadLine();

        Console.Write("Digite o ano de publicação do livro: ");
        int Publica = int.Parse(Console.ReadLine());

        Livro livro = new Livro();
        livro.Titulo = Titulo;
        livro.Autor = Autor;
        livro.Publica = Publica;

    }
}