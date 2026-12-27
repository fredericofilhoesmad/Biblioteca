public class Program
{
    public static void Main(string[] args)
    {
        var biblioteca = new List<(int count, string titulo)>();
        var utilizadores = new List<string>();
        var emprestimos = new Dictionary<string, string>();
        var emprestimosCount = new Dictionary<string, int>();




        while (true)
        {
            Console.WriteLine("----- MENU DA BIBLIOTECA -----");
            Console.WriteLine("1. Adicionar Livros");
            Console.WriteLine("2. Pesquisar Livros");
            Console.WriteLine("3. Procurar Livro");
            Console.WriteLine("4. Registar Utilizador");
            Console.WriteLine("5. Consultar Utilizadores");
            Console.WriteLine("6. Efetuar Empréstimo");
            Console.WriteLine("7. Devolver Livro");
            Console.WriteLine("8. Informações sobre Empréstimos");
            Console.WriteLine("9. Calcular estatísticas");
            Console.WriteLine("0. Sair");
            var opcao = Console.ReadLine();
            switch (opcao)
            {
                case "1":
                    Console.WriteLine("Digite o título do livro:");
                    var livronovo = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(livronovo))
                    {
                        Console.WriteLine("Título inválido.");
                        break;
                    }

                    int indiceLivro = biblioteca.FindIndex(l =>
                        l.titulo.Equals(livronovo, StringComparison.OrdinalIgnoreCase));

                    if (indiceLivro != -1)
                    {
                        biblioteca[indiceLivro] = (
                            biblioteca[indiceLivro].count + 1,
                            biblioteca[indiceLivro].titulo
                        );
                    }
                    else
                    {
                        biblioteca.Add((1, livronovo));
                    }

                    Console.WriteLine("Livro adicionado com sucesso!");
                    break;
                case "2":
                    Console.WriteLine("Livros disponíveis:");

                    foreach (var livro in biblioteca)
                    {
                        int emprestados = 0;

                        if (emprestimos.ContainsKey(livro.titulo))
                        {
                            emprestados = 1;
                        }

                        int disponiveis = livro.count - emprestados;

                        Console.WriteLine($"- {livro.titulo}");
                        Console.WriteLine($"  Total: {livro.count}");
                        Console.WriteLine($"  Disponíveis: {disponiveis}");
                        Console.WriteLine($"  Emprestados: {emprestados}");
                    }

                    break;
                case "3":
                    Console.WriteLine("Digite o título do livro que deseja procurar:");
                    var tituloProcurado = Console.ReadLine();
                    if (biblioteca.Any(l => l.titulo ==     tituloProcurado))
                    {
                        Console.WriteLine("Livro encontrado!");
                    }
                    else
                    {
                        Console.WriteLine("Livro não encontrado.");
                    }
                    break;
                case "4":
                    Console.WriteLine("Digite o nome do utilizador:");
                    var utilizador = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(utilizador))
                    {
                        Console.WriteLine("Nome inválido.");
                        break;
                    }
                    utilizadores.Add(utilizador);

                    Console.WriteLine("Utilizador registado com sucesso!");
                    break;
                case "5":
                    Console.WriteLine("Utilizadores registados:");
                    foreach (var user in utilizadores)
                    {
                        Console.WriteLine($"- {user}");
                    }
                    Console.WriteLine($"Número total de utilizadores: {utilizadores.Count}");
                    break;
                case "6":
                    Console.WriteLine("Digite o título do livro que deseja pegar:");
                    var tituloEmprestimo = Console.ReadLine();

                    Console.WriteLine("Digite o nome do utilizador:");
                    var utilizadorEmprestimo = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(tituloEmprestimo) ||
                        string.IsNullOrWhiteSpace(utilizadorEmprestimo))
                    {
                        Console.WriteLine("Título ou nome inválido.");
                        break;
                    }

                    int indiceEmprestimo = biblioteca.FindIndex(l =>
                        l.titulo.Equals(tituloEmprestimo, StringComparison.OrdinalIgnoreCase));

                    if (indiceEmprestimo != -1 &&
                        utilizadores.Contains(utilizadorEmprestimo) &&
                        !emprestimos.ContainsKey(biblioteca[indiceEmprestimo].titulo) &&
                        biblioteca[indiceEmprestimo].count > 0)
                    {
                        string tituloReal = biblioteca[indiceEmprestimo].titulo;

                        emprestimos[tituloReal] = utilizadorEmprestimo;

                        if (emprestimosCount.ContainsKey(tituloReal))
                        {
                            emprestimosCount[tituloReal]++;
                        }
                        else
                        {
                            emprestimosCount[tituloReal] = 1;
                        }

                        Console.WriteLine("Empréstimo efetuado com sucesso!");
                    }
                    else
                    {
                        Console.WriteLine("Livro indisponível ou utilizador não encontrado.");
                    }

                    break;
                case "7":
                    Console.WriteLine("Digite o título do livro que deseja devolver:");
                    var tituloDevolucao = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(tituloDevolucao))
                    {
                        Console.WriteLine("Título inválido.");
                        break;
                    }

                    string? tituloEncontrado = emprestimos.Keys.FirstOrDefault(t => t.Equals(tituloDevolucao, StringComparison.OrdinalIgnoreCase));

                    if (tituloEncontrado != null)
                    {
                        emprestimos.Remove(tituloEncontrado);
                        Console.WriteLine("Livro devolvido com sucesso!");
                    }
                    else
                    {
                        Console.WriteLine("Este livro não está emprestado.");
                    }

                    break;
                case "8":                    
                    break;
                case "9":
                    int totalLivros = biblioteca.Sum(l => l.count);
                    int totalEmprestados = emprestimos.Count;
                    int totalDisponiveis = totalLivros - totalEmprestados;

                    Console.WriteLine($"Número total de livros: {totalLivros}");
                    Console.WriteLine($"Número de livros disponíveis: {totalDisponiveis}");
                    Console.WriteLine($"Número de livros emprestados: {totalEmprestados}");
                    Console.WriteLine($"Número de utilizadores registados: {utilizadores.Count}");

                    break;
                case "0":
                    return; // Sair do programa
                default:
                    Console.WriteLine("Opção inválida, tente novamente.");
                    break;
            }
        }


    }
}
/*

1. adicionar livros;
2. consultar livros existentes;
3. procurar um livro;
4. registar utilizadores;
5. consultar utilizadores;
6. efetuar um empréstimo;
7. devolver um livro;
8. impedir o empréstimo de um livro que já esteja emprestado;
9. apresentar informação sobre os empréstimos;
10. calcular pelo menos algumas estatísticas.

• número total de livros; -
• número de livros disponíveis; -
• número de livros emprestados;-
• número de utilizadores registados; -
• livro mais requisitado;
• número médio de empréstimos por utilizador.

• por título;
• por autor;
• por ISBN.

*/