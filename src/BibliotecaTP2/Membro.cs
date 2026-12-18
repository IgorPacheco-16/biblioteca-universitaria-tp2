namespace BibliotecaTP2;

// Aluno, professor ou funcionário com cadastro na biblioteca (RF02).
public class Membro
{
    public string Nome { get; }
    public int Matricula { get; }
    public TipoMembro Tipo { get; }

    public Membro(string nome, int matricula, TipoMembro tipo)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("O nome do membro é obrigatório.");
        if (matricula <= 0)
            throw new ArgumentException("A matrícula deve ser um número positivo.");

        Nome = nome;
        Matricula = matricula;
        Tipo = tipo;
    }
}
