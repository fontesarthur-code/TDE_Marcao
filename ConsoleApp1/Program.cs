using System;
using System.Collections.Generic;

class Livro
{
    private string titulo;
    private string autor;
    private int ano;

    public Livro(string titulo, string autor, int ano)
    {
        this.titulo = titulo;
        this.autor = autor;
        this.ano = ano;
    }

    public string Titulo
    {
        get { return titulo; }
        set { titulo = value; }
    }

    public string Autor
    {
        get { return autor; }
        set { autor = value; }
    }

    public int Ano
    {
        get { return ano; }
        set { ano = value; }
    }

    public void Exibir()
    {
        Console.WriteLine($"Título: {titulo}, Autor: {autor}, Ano: {ano}");
    }
}

class Biblioteca
{
    private List<Livro> livros = new List<Livro>();

    public void AdicionarLivro(Livro livro)
    {
        livros.Add(livro);
    }

    public void ListarLivros()
    {
        foreach (Livro livro in livros)
        {
            livro.Exibir();
        }
    }
}

class Program
{
    static void Main()
    {
        Biblioteca biblioteca = new Biblioteca();

        Livro livro1 = new Livro("Harry Potter e o Cálice de Fogo", "J.K. Rowling", 2000);
        Livro livro2 = new Livro("Harry Potter e a Pedra Filosofal", "J.K. Rowling", 1997);

        biblioteca.AdicionarLivro(livro1);
        biblioteca.AdicionarLivro(livro2);

        Console.WriteLine("Lista de Livros:");
        biblioteca.ListarLivros();

        Console.WriteLine("Pressione qualquer tecla para sair...");
        Console.ReadKey();
    }
}

