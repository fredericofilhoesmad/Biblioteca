public class DadosBiblioteca
{
    public List<Livro> biblioteca { get; set; } = new();

    public List<string> utilizadores { get; set; } = new();

    public Dictionary<string, string> emprestimos { get; set; } = new();

    public Dictionary<string, int> emprestimosCount { get; set; } = new();
}

public class Livro
{
    public int count { get; set; }

    public string titulo { get; set; } = "";
}


public class Program
{
    public static void Main(string[] args)
    {
      
        static void GuardarDados(DadosBiblioteca dados)
        {
            string texto = System.Text.Json.JsonSerializer.Serialize(dados);

            File.WriteAllText("biblioteca.txt", texto);
        }
        
        static DadosBiblioteca CarregarDados()
        {
            if (File.Exists("biblioteca.txt"))
            {
                string texto = File.ReadAllText("biblioteca.txt");

                return System.Text.Json.JsonSerializer.Deserialize<DadosBiblioteca>(texto)
                       ?? new DadosBiblioteca();
            }

            return new DadosBiblioteca();
        }


        var dados = CarregarDados();
        var biblioteca = dados.biblioteca;
        var utilizadores = dados.utilizadores;
        var emprestimos = dados.emprestimos;
        var emprestimosCount = dados.emprestimosCount;




        while (true)
        {
            Console.WriteLine("----- MENU DA BIBLIOTECA -----");
            Console.WriteLine("1. Adicionar Livros");
            Console.WriteLine("2. Livros Disponíveis");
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
                    var livronov = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(livronov))
                    {
                        Console.WriteLine("Título inválido.");
                        break;
                    }

                    biblioteca.Add(new Livro
                    {
                        titulo = livronov,
                        count = 1
                    });

                    Console.WriteLine("Livro adicionado com sucesso!");
                    GuardarDados(dados);
                    break;
                case "2":
                    Console.WriteLine("Livros disponíveis:");

                    foreach (var livro   in dados.biblioteca)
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
                    if (biblioteca.Any(l =>
                        l.titulo.Equals(tituloProcurado, StringComparison.OrdinalIgnoreCase)))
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
                    GuardarDados(dados);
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
                    GuardarDados(dados);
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
                    GuardarDados(dados);
                    break;
                case "8":
                    Console.WriteLine("----- INFORMAÇÕES SOBRE EMPRÉSTIMOS -----");

                    
                    double mediaEmprestimos = 0;

                    if (utilizadores.Count > 0)
                    {
                        mediaEmprestimos = (double)emprestimosCount.Values.Sum()
                                           / utilizadores.Count;
                    }

                    Console.WriteLine($"Média de empréstimos por utilizador: {mediaEmprestimos:F2}");

                    
                    Console.WriteLine("\nNúmero de vezes que cada livro foi emprestado:");

                    foreach (var livro in biblioteca)
                    {
                        int vezes = 0;

                        if (emprestimosCount.ContainsKey(livro.titulo))
                        {
                            vezes = emprestimosCount[livro.titulo];
                        }

                        Console.WriteLine($"- {livro.titulo}: {vezes} vezes");
                    }

                    
                    if (emprestimosCount.Count > 0)
                    {
                        var maisRequisitado = emprestimosCount
                            .OrderByDescending(l => l.Value)
                            .First();

                        Console.WriteLine("\nLivro mais requisitado: " + maisRequisitado.Key);
                        Console.WriteLine("Número de empréstimos: " + maisRequisitado.Value);
                    }
                    else
                    {
                        Console.WriteLine("\nAinda não existem empréstimos.");
                    }

                    break;
                case "9":
                    int totalLivros = biblioteca.Sum(l => l.count);
                    int totalEmprestados = emprestimos.Count;
                    int totalDisponiveis = totalLivros - totalEmprestados;

                    Console.WriteLine("----- ESTATÍSTICAS -----");

                    Console.WriteLine($"Número total de livros: {totalLivros}");
                    Console.WriteLine($"Número de livros disponíveis: {totalDisponiveis}");
                    Console.WriteLine($"Número de livros emprestados: {totalEmprestados}");
                    Console.WriteLine($"Número de utilizadores registados: {utilizadores.Count}");
                                      
                    double mediaLivros = 0;

                    if (utilizadores.Count > 0)
                    {
                        mediaLivros = (double)totalLivros / utilizadores.Count;
                    }

                    Console.WriteLine($"Média de livros por utilizador: {mediaLivros:F2}");

                    double percentagemEmprestados = 0;

                    if (totalLivros > 0)
                    {
                        percentagemEmprestados = (double)totalEmprestados / totalLivros * 100;
                    }

                    Console.WriteLine($"Percentagem de livros emprestados: {percentagemEmprestados:F2}%");

                    break;
                case "0":
                    GuardarDados(dados);
                    return;
                default:
                    Console.WriteLine("Opção inválida, tente novamente.");
                    break;
            }
        }


    }
}
