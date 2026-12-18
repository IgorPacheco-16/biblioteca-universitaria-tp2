namespace BibliotecaTP2;

// Vínculo entre um exemplar e um membro (RF06). Fica ativo até a devolução (RN06).
public class Emprestimo
{
    public const int PrazoDias = 14; // RN03

    public Exemplar Exemplar { get; }
    public Membro Membro { get; }
    public DateTime DataRetirada { get; }
    public DateTime DataPrevistaDevolucao { get; }
    public DateTime? DataDevolucaoEfetiva { get; private set; }

    public Emprestimo(Exemplar exemplar, Membro membro, DateTime dataRetirada)
    {
        if (exemplar == null)
            throw new ArgumentNullException(nameof(exemplar));
        if (membro == null)
            throw new ArgumentNullException(nameof(membro));

        Exemplar = exemplar;
        Membro = membro;
        DataRetirada = dataRetirada.Date;
        DataPrevistaDevolucao = DataRetirada.AddDays(PrazoDias);
        DataDevolucaoEfetiva = null;
    }

    // Neste TP, empréstimo ativo é o que não tem data efetiva de devolução.
    public bool EstaAtivo()
    {
        return DataDevolucaoEfetiva == null;
    }

    // Registra a data efetiva e encerra o empréstimo (RN06).
    // No TP2 só é usado para montar o histórico de exemplo; o fluxo de devolução (UC02) fica para a próxima etapa.
    public void Encerrar(DateTime dataDevolucao)
    {
        if (!EstaAtivo())
            throw new InvalidOperationException("O empréstimo já foi encerrado.");
        if (dataDevolucao.Date < DataRetirada)
            throw new ArgumentException("A devolução não pode ser anterior à retirada.");

        DataDevolucaoEfetiva = dataDevolucao.Date;
    }
}
