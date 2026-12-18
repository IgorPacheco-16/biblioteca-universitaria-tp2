namespace BibliotecaTP2;

// Serviço de circulação: guarda as coleções e aplica as regras de negócio do TP1.
// As recusas são sinalizadas com InvalidOperationException (mensagem em português).
public class Biblioteca
{
    public const int LimiteEmprestimos = 3; // RN04

    private readonly List<Membro> membros = new List<Membro>();
    private readonly List<Exemplar> exemplares = new List<Exemplar>();
    private readonly List<Emprestimo> emprestimos = new List<Emprestimo>();

    public void AdicionarMembro(Membro membro)
    {
        if (membro == null)
            throw new ArgumentNullException(nameof(membro));
        foreach (Membro m in membros)
        {
            if (m.Matricula == membro.Matricula)
                throw new InvalidOperationException("Já existe um membro com a matrícula " + membro.Matricula + ".");
        }
        membros.Add(membro);
    }

    public void AdicionarExemplar(Exemplar exemplar)
    {
        if (exemplar == null)
            throw new ArgumentNullException(nameof(exemplar));
        foreach (Exemplar e in exemplares)
        {
            if (string.Equals(e.CodigoPatrimonio, exemplar.CodigoPatrimonio, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Já existe um exemplar com o código " + exemplar.CodigoPatrimonio + ".");
        }
        exemplares.Add(exemplar);
    }

    // Usado para carregar o histórico de empréstimos já devolvidos.
    // Empréstimos ativos só nascem em ProcessarEmprestimo, para manter o exemplar consistente.
    public void AdicionarEmprestimoEncerrado(Emprestimo emprestimo)
    {
        if (emprestimo == null)
            throw new ArgumentNullException(nameof(emprestimo));
        if (emprestimo.EstaAtivo())
            throw new InvalidOperationException("Empréstimos ativos devem ser criados por ProcessarEmprestimo.");
        emprestimos.Add(emprestimo);
    }

    // RN02: o membro precisa ter cadastro válido.
    public Membro BuscarMembro(int matricula)
    {
        foreach (Membro m in membros)
        {
            if (m.Matricula == matricula)
                return m;
        }
        throw new InvalidOperationException("Membro não cadastrado.");
    }

    public Exemplar BuscarExemplar(string codigoPatrimonio)
    {
        string codigo = (codigoPatrimonio ?? "").Trim();
        foreach (Exemplar e in exemplares)
        {
            if (string.Equals(e.CodigoPatrimonio, codigo, StringComparison.OrdinalIgnoreCase))
                return e;
        }
        throw new InvalidOperationException("Exemplar não encontrado.");
    }

    public int ContarEmprestimosAtivos(int matricula)
    {
        int total = 0;
        foreach (Emprestimo e in emprestimos)
        {
            if (e.Membro.Matricula == matricula && e.EstaAtivo())
                total++;
        }
        return total;
    }

    // RF04: empréstimos em aberto do membro.
    public List<Emprestimo> ConsultarEmprestimosAtivos(int matricula)
    {
        BuscarMembro(matricula); // recusa se o cadastro não existir

        List<Emprestimo> ativos = new List<Emprestimo>();
        foreach (Emprestimo e in emprestimos)
        {
            if (e.Membro.Matricula == matricula && e.EstaAtivo())
                ativos.Add(e);
        }
        return ativos;
    }

    // Vagas restantes até o limite de 3 empréstimos ativos (RN04).
    public int VagasRestantes(int matricula)
    {
        int vagas = LimiteEmprestimos - ContarEmprestimosAtivos(matricula);
        if (vagas < 0)
            vagas = 0;
        return vagas;
    }

    // UC01 / RF06: valida e registra a retirada.
    public Emprestimo ProcessarEmprestimo(int matricula, string codigoPatrimonio, DateTime dataRetirada)
    {
        // Passo 2 do UC01: cadastro, limite de empréstimos, disponibilidade e conservação.
        Membro membro = BuscarMembro(matricula);

        if (ContarEmprestimosAtivos(matricula) >= LimiteEmprestimos)
            throw new InvalidOperationException("O membro já possui " + LimiteEmprestimos + " empréstimos ativos.");

        Exemplar exemplar = BuscarExemplar(codigoPatrimonio);

        if (!exemplar.EstaApto())
        {
            if (exemplar.Estado == EstadoConservacao.Danificado)
                throw new InvalidOperationException("O exemplar está danificado e bloqueado até regularização.");
            throw new InvalidOperationException("O exemplar está indisponível (já emprestado).");
        }

        // Passo 3 do UC01: registra a retirada e calcula o prazo (feito no construtor do Emprestimo).
        Emprestimo emprestimo = new Emprestimo(exemplar, membro, dataRetirada);
        exemplar.MarcarEmprestado();
        emprestimos.Add(emprestimo);
        return emprestimo;
    }
}
