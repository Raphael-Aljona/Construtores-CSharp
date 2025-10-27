namespace Atividade_27._10;

class Program
{
    static void Main(string[] args)
    {
        // Livro livro = new Livro();

        // livro.titulo = "Titulo do Livro";
        // livro.anoPublicacao = 2025;
        // livro.preco = 200.00;
        // livro.autor = "Autor do livro";
        // livro.estaDisponivel = true;

        // Console.WriteLine(livro.titulo);
        // Console.WriteLine(livro.autor);
        // Console.WriteLine(livro.anoPublicacao);
        // Console.WriteLine(livro.preco);
        // Console.WriteLine(livro.estaDisponivel);

        // Console.WriteLine("Exibindo detalhes: ");
        // livro.ExibirDetalhes();

        Console.WriteLine("Sistema de controle da biblioteca");
        Livro livro = new Livro("A arte da Guerra", "Sun Tzu", 1950, 45.90);
        Livro livro2 = new Livro("Dom Casmurro", "Machado de Assis", 1899, 30.50);

        Console.WriteLine("Interagindo com o livro 1");

        livro.ExibirDetalhes();
        livro.Emprestar();
        livro.ExibirDetalhes();
        livro.Emprestar();

        Console.WriteLine("Interagindo com o livro 2");

        livro2.ExibirDetalhes();
        livro2.preco = 32.99;
        Console.WriteLine($"Atualização de preço: {livro2.titulo} ajustado para R${livro2.preco:F2}");
        livro2.ExibirDetalhes();
    }
}
