namespace BibliotecaTP2;

// Dados bibliográficos de um título (RF01). Um livro pode ter vários exemplares físicos.
public class Livro
{
    public string Titulo { get; }
    public string Autor { get; }
    public string Isbn { get; }

    public Livro(string titulo, string autor, string isbn)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new ArgumentException("O título do livro é obrigatório.");
        if (string.IsNullOrWhiteSpace(autor))
            throw new ArgumentException("O autor do livro é obrigatório.");
        if (string.IsNullOrWhiteSpace(isbn))
            throw new ArgumentException("O ISBN do livro é obrigatório.");

        Titulo = titulo;
        Autor = autor;
        Isbn = isbn;
    }
}
