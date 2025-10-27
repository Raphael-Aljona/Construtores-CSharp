using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividade_27._10
{
    public class Livro
    {
        public string titulo { get; set; }

        public string autor { get; set; }

        public int anoPublicacao { get; set; }
        // {
        //     get
        //     {
        //         return anoPublicacao;
        //     }
        //     set
        //     {
        //         if (value > 0)
        //         {
        //             anoPublicacao = value;
        //         }
        //         else
        //         {
        //             Console.WriteLine("Erro! Ano de publicação é invalido");
        //         }
        //     }
        // }

        public double preco { get; set; }
        public bool estaDisponivel { get; set; }

        //Construtor
        //Método utilizado para incializar o estado do objeto

        public Livro(string titulo, string autor, int anoPublicacao, double preco)
        {
            this.titulo = titulo;
            this.autor = autor;
            this.preco = preco;
            this.anoPublicacao = anoPublicacao;

            estaDisponivel = true;

            Console.WriteLine($"Novo livro: {titulo} criado e disponivel.");
        }

        public void ExibirDetalhes()
        {
            Console.WriteLine("*** Detalhes do LIVRO ***");
            Console.WriteLine($"Titulo do Livro: {titulo}");
            Console.WriteLine($"Autor: {autor}");
            Console.WriteLine($"Publicação: {anoPublicacao}");
            Console.WriteLine($"Preço: {preco}");

            if (estaDisponivel)
            {
                Console.WriteLine("Status: Disponivel para Empréstimo");
            }
            else
            {
                Console.WriteLine("Status: Indisponivel para Empréstimo");
            }
        }

        public void Emprestar()
        {
            if (estaDisponivel)
            {
                estaDisponivel = false;
                Console.WriteLine($"O livro {titulo} foi emprestado");
            }
            else
            {
                Console.WriteLine($"O livro {titulo} já está emprestado");
            }
        }
    }
}