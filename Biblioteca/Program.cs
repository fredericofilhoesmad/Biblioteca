var biblioteca = new List <string>();
var utilizadores = new List<string>();
var emprestimos = new Dictionary<string, string>(); // chave: título do livro, valor: nome do utilizador
var emprestimosCount = new Dictionary<string, int>(); // chave: título do livro, valor: número de empréstimos
var livrosDisponiveis = new List<string>();
var totalLivros = biblioteca.Count;
var numerodeUtilizadores = utilizadores.Count;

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
            // Código para adicionar livros
            Console.WriteLine("Digite o título do livro:");
            var livronovo = Console.ReadLine();
            biblioteca.Add(livronovo);
            Console.WriteLine("Livro adicionado com sucesso!");
            break;
        case "2":
            // Código para consultar livros existentes
            Console.WriteLine("Livros disponíveis:");
            foreach (var livro in biblioteca)
            {
                Console.WriteLine($"- {livro}");
            }
            
            break;
        case "3":
            // Código para procurar um livro
            Console.WriteLine("Digite o título do livro que deseja procurar:");
            var tituloProcurado = Console.ReadLine();
            if (biblioteca.Contains(tituloProcurado))
            {
                Console.WriteLine("Livro encontrado!");
            }
            else
            {
                Console.WriteLine("Livro não encontrado.");
            }
            break;
        case "4":
            // Código para registar utilizadores
            Console.WriteLine("Digite o nome do utilizador:");
            var utilizador = Console.ReadLine();
            utilizadores.Add(utilizador);
          
            Console.WriteLine("Utilizador registado com sucesso!");
            break;
        case "5":
            // Código para consultar utilizadores
            Console.WriteLine("Utilizadores registados:");
            foreach (var user in utilizadores)
            {
                Console.WriteLine($"- {user}");
            }
            Console.WriteLine($"Número total de utilizadores: {numerodeUtilizadores}");
            break;
        case "6":
            // Código para efetuar um empréstimo    
            Console.WriteLine("Digite o título do livro que deseja pegar:");
            var tituloEmprestimo = Console.ReadLine();
            Console.WriteLine("Digite o nome do utilizador:");
            var utilizadorEmprestimo = Console.ReadLine();
            if (livrosDisponiveis.Contains(tituloEmprestimo) && utilizadores.Contains(utilizadorEmprestimo))
            {
                emprestimos[tituloEmprestimo] = utilizadorEmprestimo;
                emprestimosCount[tituloEmprestimo]++;
                livrosDisponiveis.Remove(tituloEmprestimo);
                Console.WriteLine("Empréstimo efetuado com sucesso!");
            }
            else
            {
                Console.WriteLine("Livro ou utilizador não encontrado.");
            }
            break;
        case "7":
            // Código para devolver um livro
            break;
        case "8":
            // Código para apresentar informação sobre os empréstimos
            break;
        case "9":
            // Código para calcular estatísticas
            Console.WriteLine($"Número total de livros: {totalLivros}");
            Console.WriteLine($"Número de livros disponíveis: {livrosDisponiveis.Count}");
            Console.WriteLine($"Número de livros emprestados: {totalLivros - livrosDisponiveis.Count}");
            Console.WriteLine($"Número de utilizadores registados: {numerodeUtilizadores}");

            break;
        case "0":
            return; // Sair do programa
        default:
            Console.WriteLine("Opção inválida, tente novamente.");
            break;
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