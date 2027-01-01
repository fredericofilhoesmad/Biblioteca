using System;
using System.Collections.Generic;
using System.IO;

class Livro
{
    public string titulo = "";
    public string emprestadoA = "";
    public int vezesEmprestado = 0;
}

class Program
{
    static string lerTexto(string pergunta)
    {
        Console.Write(pergunta);
        string texto = Console.ReadLine() ?? "";
        return texto.Replace(";", "").Trim();
    }

    static Livro? encontrarLivro(List<Livro> livros, string titulo)
    {
        foreach (Livro l in livros)
        {
            if (l.titulo.ToLower() == titulo.ToLower())
            {
                return l;
            }
        }
        return null;
    }

    static void adicionarLivro(List<Livro> livros)
    {
        string titulo = lerTexto("Título: ");

        if (titulo == "" || encontrarLivro(livros, titulo) != null)
        {
            Console.WriteLine("Título vazio ou livro já existente.");
            return;
        }

        Livro novoLivro = new Livro();
        novoLivro.titulo = titulo;
        livros.Add(novoLivro);
        Console.WriteLine("Livro adicionado!");
    }

    static void mostrarLivros(List<Livro> livros)
    {
        foreach (Livro l in livros)
        {
            if (l.emprestadoA == "")
            {
                Console.WriteLine($"- {l.titulo} (disponível)");
            }
            else
            {
                Console.WriteLine($"- {l.titulo} (emprestado a {l.emprestadoA})");
            }
        }
    }

    static void procurarLivro(List<Livro> livros)
    {
        Livro? l = encontrarLivro(livros, lerTexto("Título a procurar: "));

        if (l == null)
        {
            Console.WriteLine("Livro não encontrado.");
        }
        else
        {
            Console.WriteLine($"Livro encontrado: {l.titulo}");
        }
    }

    static void registarUtilizador(List<string> utilizadores)
    {
        string nome = lerTexto("Nome: ");

        if (nome == "" || utilizadores.Contains(nome))
        {
            Console.WriteLine("Nome vazio ou já registado.");
            return;
        }

        utilizadores.Add(nome);
        Console.WriteLine("Utilizador registado!");
    }

    static void mostrarUtilizadores(List<string> utilizadores)
    {
        foreach (string nome in utilizadores)
        {
            Console.WriteLine($"- {nome}");
        }
        Console.WriteLine($"Total: {utilizadores.Count}");
    }

    static void emprestarLivro(List<Livro> livros, List<string> utilizadores)
    {
        Livro? l = encontrarLivro(livros, lerTexto("Título: "));
        string nome = lerTexto("Nome do utilizador: ");

        if (l == null || l.emprestadoA != "")
        {
            Console.WriteLine("Livro indisponível ou não registado.");
        }
        else if (!utilizadores.Contains(nome))
        {
            Console.WriteLine("Utilizador não encontrado ou não registado.");
        }
        else
        {
            l.emprestadoA = nome;
            l.vezesEmprestado++;
            Console.WriteLine("Empréstimo efetuado!");
        }
    }

    static void devolverLivro(List<Livro> livros)
    {
        Livro? l = encontrarLivro(livros, lerTexto("Título: "));

        if (l == null || l.emprestadoA == "")
        {
            Console.WriteLine("Esse livro não está emprestado ou não está registado.");
        }
        else
        {
            l.emprestadoA = "";
            Console.WriteLine("Livro devolvido!");
        }
    }

    static void mostrarEmprestimos(List<Livro> livros, List<string> utilizadores)
    {
        int total = 0;
        Livro? maisRequisitado = null;

        foreach (Livro l in livros)
        {
            Console.WriteLine($"- {l.titulo}: {l.vezesEmprestado} vezes");
            total += l.vezesEmprestado;

            if (l.vezesEmprestado > 0 &&
                (maisRequisitado == null || l.vezesEmprestado > maisRequisitado.vezesEmprestado))
            {
                maisRequisitado = l;
            }
        }

        if (maisRequisitado != null)
        {
            Console.WriteLine($"Mais requisitado: {maisRequisitado.titulo}");
        }

        if (utilizadores.Count > 0)
        {
            double media = (double)total / utilizadores.Count;
            Console.WriteLine($"Média de empréstimos por utilizador: {media:F2}");
        }
    }

    static void mostrarEstatisticas(List<Livro> livros, List<string> utilizadores)
    {
        int emprestados = 0;

        foreach (Livro l in livros)
        {
            if (l.emprestadoA != "")
            {
                emprestados++;
            }
        }

        Console.WriteLine($"Total de livros: {livros.Count}");
        Console.WriteLine($"Disponíveis: {livros.Count - emprestados}");
        Console.WriteLine($"Emprestados: {emprestados}");
        Console.WriteLine($"Utilizadores: {utilizadores.Count}");

        if (livros.Count > 0)
        {
            double percentagem = (double)emprestados / livros.Count * 100;
            Console.WriteLine($"Percentagem emprestada: {percentagem:F2}%");
        }

        if (utilizadores.Count > 0)
        {
            double media = (double)livros.Count / utilizadores.Count;
            Console.WriteLine($"Média de livros por utilizador: {media:F2}");
        }
    }

    static void salvarDados(List<Livro> livros, List<string> utilizadores)
    {
        using (StreamWriter writer = new StreamWriter("livros.txt"))
        {
            foreach (Livro l in livros)
            {
                writer.WriteLine($"{l.titulo};{l.emprestadoA};{l.vezesEmprestado}");
            }
        }

        File.WriteAllLines("utilizadores.txt", utilizadores);
    }

    static void carregarDados(List<Livro> livros, List<string> utilizadores)
    {
        if (File.Exists("livros.txt"))
        {
            foreach (string linha in File.ReadAllLines("livros.txt"))
            {
                string[] campos = linha.Split(';');

                Livro livro = new Livro();
                livro.titulo = campos[0];
                livro.emprestadoA = campos[1];
                livro.vezesEmprestado = int.Parse(campos[2]);
                livros.Add(livro);
            }
        }

        if (File.Exists("utilizadores.txt"))
        {
            utilizadores.AddRange(File.ReadAllLines("utilizadores.txt"));
        }
    }

    static int menu()
    {
        Console.WriteLine("\n*** Gestor de Biblioteca ***");
        Console.WriteLine("1- Adicionar livro");
        Console.WriteLine("2- Mostrar livros");
        Console.WriteLine("3- Procurar livro");
        Console.WriteLine("4- Registar utilizador");
        Console.WriteLine("5- Mostrar utilizadores");
        Console.WriteLine("6- Emprestar livro");
        Console.WriteLine("7- Devolver livro");
        Console.WriteLine("8- Informações sobre empréstimos");
        Console.WriteLine("9- Estatísticas");
        Console.WriteLine("0- Sair");

        // se não for um número, devolve -1 em vez de dar erro
        if (int.TryParse(Console.ReadLine(), out int opcao))
        {
            return opcao;
        }
        return -1;
    }

    static void Main()
    {
        List<Livro> livros = new List<Livro>();
        List<string> utilizadores = new List<string>();
        carregarDados(livros, utilizadores);

        int opcao;
        do
        {
            opcao = menu();
            switch (opcao)
            {
                case 1: adicionarLivro(livros); break;
                case 2: mostrarLivros(livros); break;
                case 3: procurarLivro(livros); break;
                case 4: registarUtilizador(utilizadores); break;
                case 5: mostrarUtilizadores(utilizadores); break;
                case 6: emprestarLivro(livros, utilizadores); break;
                case 7: devolverLivro(livros); break;
                case 8: mostrarEmprestimos(livros, utilizadores); break;
                case 9: mostrarEstatisticas(livros, utilizadores); break;
                case 0: Console.WriteLine("Até mais!"); break;
                default: Console.WriteLine("Opção inválida."); break;
            }

            salvarDados(livros, utilizadores);
        } while (opcao != 0);
    }
}