using System;
using System.Collections.Generic;

public class Cliente
{
   public string Nome { get; set; }
   //o email é o atributo para referenciar o cliente
    public string Email { get; set; }
    public List<Reserva> Reservas { get; set; } 

    //pegado dados do cliente
    public Cliente(string nome, string email)
    {
        Nome = nome;
        Email = email;
        Reservas = new List<Reserva>();
    }
    
    //criando uma nova reserva
    public void AdicionarReserva(Reserva reserva)
    {
        if (reserva == null) return;

        reserva.Cliente = this;
        Reservas.Add(reserva);
    }

    //molde da tabela finaç
    public void ListarReservas()
    {
        Console.WriteLine("____________________________________________________");
        Console.WriteLine($"Reservas de: {Nome} ({Email})");
        Console.WriteLine("____________________________________________________");

        if (Reservas.Count == 0)
        {
            Console.WriteLine("Nenhuma reserva encontrada para este cliente.");
            return;
        }

        foreach (Reserva r in Reservas)
        {
            Console.WriteLine($"ID: {r.ID} | Data: {r.Data:dd/MM/yyyy} | N°Quarto: {r.Descricao} | Cliente: {r.Cliente.Nome}");
        }
    }
}


public class Reserva
{
 public int ID { get; set; }
    public string Descricao { get; set; }
    //DateTime  é um codigo que deixar criar tipo uma agenda com dia,mes e ano
    public DateTime Data { get; set; }
    public Cliente Cliente { get; set; }

    public Reserva(int id, string descricao, DateTime data, Cliente cliente = null)
    {
        ID = id;
        Descricao = descricao;
        Data = data;
        Cliente = cliente;
    }
}

class Menu
{
    static void Main()
    {
        Console.Clear();
        Console.WriteLine("____Cadastro de Cliente____");
        Console.Write("Digite o nome do cliente: ");
        string nome = Console.ReadLine();

        Console.Write("Digite o e-mail do cliente: ");
        string email = Console.ReadLine();

        Cliente cliente = new Cliente(nome, email);

        Console.Write("\nQuantas reservas deseja cadastrar para esse cliente? ");
        int quantidade = int.Parse(Console.ReadLine());
         
         //loop ate o i ficar igual a quantidade de reservas
        for (int i = 1; i <= quantidade; i++)
        {
            Console.WriteLine($"\n_____ Reserva {i}_____");
            Console.Write("O numero do quarto que será reservado: ");
            string descricao = Console.ReadLine();

            Console.Write("Data da reserva (Dia/mes/ano): ");
            DateTime data = DateTime.Parse(Console.ReadLine());

            Reserva novaReserva = new Reserva(i, descricao, data);
            cliente.AdicionarReserva(novaReserva);
        }

        Console.Clear();
        cliente.ListarReservas();
    }
    
}
