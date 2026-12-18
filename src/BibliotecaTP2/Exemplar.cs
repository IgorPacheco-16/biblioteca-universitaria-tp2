namespace BibliotecaTP2;

// Unidade física de um livro, identificada pelo código de patrimônio (RF01).
public class Exemplar
{
    public string CodigoPatrimonio { get; }
    public Livro Livro { get; }
    public EstadoConservacao Estado { get; }
    public bool Disponivel { get; private set; }

    public Exemplar(string codigoPatrimonio, Livro livro, EstadoConservacao estado)
    {
        if (string.IsNullOrWhiteSpace(codigoPatrimonio))
            throw new ArgumentException("O código de patrimônio é obrigatório.");
        if (livro == null)
            throw new ArgumentNullException(nameof(livro), "O exemplar precisa estar vinculado a um livro.");

        CodigoPatrimonio = codigoPatrimonio;
        Livro = livro;
        Estado = estado;
        Disponivel = true; // todo exemplar cadastrado começa disponível
    }

    // RN05: o exemplar só pode ser emprestado se estiver disponível e em boa condição.
    public bool EstaApto()
    {
        return Disponivel && Estado == EstadoConservacao.Bom;
    }

    // Pós-condição do UC01: o exemplar fica indisponível.
    public void MarcarEmprestado()
    {
        if (!EstaApto())
            throw new InvalidOperationException("O exemplar não está apto para empréstimo.");

        Disponivel = false;
    }
}
