using System.Text;

namespace BibliotecaTP2;

// Programa de console do TP2. Demonstra duas funcionalidades:
//   1) Consultar empréstimos ativos de um membro (RF04)
//   2) Processar empréstimo (UC01 / RF06)
// Os dados são registros de exemplo carregados na memória.
public class Program
{
    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Biblioteca biblioteca = new Biblioteca();
        CarregarDadosDeExemplo(biblioteca);

        Console.WriteLine("=== Biblioteca Universitária ===");
        Console.WriteLine("Matrículas de exemplo: 2024001, 2024002, 2024003");
        Console.WriteLine("Exemplares disponíveis para teste: PAT-0007, PAT-0008 (PAT-0009 está danificado)");

        bool continuar = true;
        while (continuar)
        {
            Console.WriteLine();
            Console.WriteLine("1 - Consultar empréstimos ativos de um membro");
            Console.WriteLine("2 - Processar empréstimo");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha uma opção: ");
            string? opcao = Console.ReadLine();

            if (opcao == null)
            {
                break; // fim da entrada
            }

            switch (opcao.Trim())
            {
                case "1":
                    ConsultarEmprestimosAtivos(biblioteca);
                    break;
                case "2":
                    ProcessarEmprestimo(biblioteca);
                    break;
                case "0":
                    Console.WriteLine("Encerrando o programa.");
                    continuar = false;
                    break;
                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }
        }
    }

    // ---------- RF04: consultar empréstimos ativos ----------
    private static void ConsultarEmprestimosAtivos(Biblioteca biblioteca)
    {
        int? matricula = LerMatricula();
        if (matricula == null)
        {
            return;
        }

        try
        {
            Membro membro = biblioteca.BuscarMembro(matricula.Value);
            List<Emprestimo> ativos = biblioteca.ConsultarEmprestimosAtivos(matricula.Value);

            Console.WriteLine();
            Console.WriteLine("Membro: " + membro.Nome + " (matrícula " + membro.Matricula + ") - " + NomeDoTipo(membro.Tipo));
            Console.WriteLine("--------------------------------------------------");

            if (ativos.Count == 0)
            {
                Console.WriteLine("Nenhum empréstimo ativo para este membro.");
                Console.WriteLine();
            }

            foreach (Emprestimo e in ativos)
            {
                Console.WriteLine("Exemplar: " + e.Exemplar.CodigoPatrimonio + " - " + e.Exemplar.Livro.Titulo);
                Console.WriteLine("Prazo de devolução: " + e.DataPrevistaDevolucao.ToString("dd/MM/yyyy"));
                Console.WriteLine();
            }

            Console.WriteLine("Total de empréstimos ativos: " + ativos.Count);
            Console.WriteLine("Vagas restantes (limite de " + Biblioteca.LimiteEmprestimos + "): "
                              + biblioteca.VagasRestantes(matricula.Value));
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine("Não foi possível consultar: " + ex.Message);
        }
    }

    // ---------- UC01: processar empréstimo ----------
    private static void ProcessarEmprestimo(Biblioteca biblioteca)
    {
        int? matricula = LerMatricula();
        if (matricula == null)
        {
            return;
        }

        Console.Write("Informe o código de patrimônio do exemplar (ex.: PAT-0007): ");
        string? codigo = Console.ReadLine();

        try
        {
            Emprestimo emprestimo = biblioteca.ProcessarEmprestimo(matricula.Value, codigo ?? "", DateTime.Today);

            Console.WriteLine();
            Console.WriteLine("Empréstimo registrado com sucesso.");
            Console.WriteLine("Membro: " + emprestimo.Membro.Nome);
            Console.WriteLine("Exemplar: " + emprestimo.Exemplar.CodigoPatrimonio + " - " + emprestimo.Exemplar.Livro.Titulo);
            Console.WriteLine("Data de retirada: " + emprestimo.DataRetirada.ToString("dd/MM/yyyy"));
            Console.WriteLine("Prazo de devolução: " + emprestimo.DataPrevistaDevolucao.ToString("dd/MM/yyyy"));
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine("Empréstimo recusado: " + ex.Message);
        }
    }

    // Texto do tipo de membro para exibição (com acento).
    private static string NomeDoTipo(TipoMembro tipo)
    {
        switch (tipo)
        {
            case TipoMembro.Aluno:
                return "Aluno";
            case TipoMembro.Professor:
                return "Professor";
            default:
                return "Funcionário";
        }
    }

    // Lê a matrícula e devolve null se a digitação não for um número.
    private static int? LerMatricula()
    {
        Console.Write("Informe a matrícula do membro: ");
        string? entrada = Console.ReadLine();

        if (!int.TryParse(entrada, out int matricula))
        {
            Console.WriteLine("Entrada inválida. Digite apenas números.");
            return null;
        }
        return matricula;
    }

    // ---------- Registros de exemplo ----------
    private static void CarregarDadosDeExemplo(Biblioteca biblioteca)
    {
        // Membros
        Membro ana = new Membro("Ana Souza", 2024001, TipoMembro.Aluno);
        Membro bruno = new Membro("Bruno Lima", 2024002, TipoMembro.Professor);
        Membro carla = new Membro("Carla Mendes", 2024003, TipoMembro.Funcionario);
        biblioteca.AdicionarMembro(ana);
        biblioteca.AdicionarMembro(bruno);
        biblioteca.AdicionarMembro(carla);

        // Livros (dados fictícios)
        Livro algoritmos = new Livro("Algoritmos: Teoria e Prática", "Helena Prado", "978-0-00-000001-1");
        Livro cleanCode = new Livro("Clean Code", "Marcos Ribeiro", "978-0-00-000002-2");
        Livro introCSharp = new Livro("Introdução à Programação com C#", "Paulo Nogueira", "978-0-00-000003-3");
        Livro estruturas = new Livro("Estruturas de Dados", "Lucia Faria", "978-0-00-000004-4");
        Livro bancoDados = new Livro("Banco de Dados Relacionais", "Rafael Torres", "978-0-00-000005-5");
        Livro engSoftware = new Livro("Engenharia de Software", "Sonia Albuquerque", "978-0-00-000006-6");
        Livro redes = new Livro("Redes de Computadores", "Tiago Cardoso", "978-0-00-000007-7");

        // Exemplares (um livro pode ter mais de um exemplar)
        Exemplar pat1 = new Exemplar("PAT-0001", algoritmos, EstadoConservacao.Bom);
        Exemplar pat2 = new Exemplar("PAT-0002", cleanCode, EstadoConservacao.Bom);
        Exemplar pat3 = new Exemplar("PAT-0003", introCSharp, EstadoConservacao.Bom);
        Exemplar pat4 = new Exemplar("PAT-0004", estruturas, EstadoConservacao.Bom);
        Exemplar pat5 = new Exemplar("PAT-0005", bancoDados, EstadoConservacao.Bom);
        Exemplar pat6 = new Exemplar("PAT-0006", engSoftware, EstadoConservacao.Bom);
        Exemplar pat7 = new Exemplar("PAT-0007", redes, EstadoConservacao.Bom);
        Exemplar pat8 = new Exemplar("PAT-0008", cleanCode, EstadoConservacao.Bom);
        Exemplar pat9 = new Exemplar("PAT-0009", engSoftware, EstadoConservacao.Danificado);
        biblioteca.AdicionarExemplar(pat1);
        biblioteca.AdicionarExemplar(pat2);
        biblioteca.AdicionarExemplar(pat3);
        biblioteca.AdicionarExemplar(pat4);
        biblioteca.AdicionarExemplar(pat5);
        biblioteca.AdicionarExemplar(pat6);
        biblioteca.AdicionarExemplar(pat7);
        biblioteca.AdicionarExemplar(pat8);
        biblioteca.AdicionarExemplar(pat9);

        DateTime hoje = DateTime.Today;

        // Histórico: um empréstimo da Ana já devolvido (não deve aparecer como ativo).
        Emprestimo devolvido = new Emprestimo(pat3, ana, hoje.AddDays(-30));
        devolvido.Encerrar(hoje.AddDays(-18));
        biblioteca.AdicionarEmprestimoEncerrado(devolvido);

        // Empréstimos ativos, criados pelas mesmas regras do UC01.
        biblioteca.ProcessarEmprestimo(2024001, "PAT-0001", hoje.AddDays(-5));
        biblioteca.ProcessarEmprestimo(2024001, "PAT-0002", hoje.AddDays(-20));
        biblioteca.ProcessarEmprestimo(2024003, "PAT-0004", hoje.AddDays(-2));
        biblioteca.ProcessarEmprestimo(2024003, "PAT-0005", hoje.AddDays(-7));
        biblioteca.ProcessarEmprestimo(2024003, "PAT-0006", hoje.AddDays(-10));
    }
}
