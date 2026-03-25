using System;
using System.Collections.Generic;
using System.Text;

namespace ControleDeProdutos
{
    using ControleDeProdutos.model;
    using System;

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Produto 1:");
            Console.Write("Nome: ");
            string nome1 = Console.ReadLine();

            Console.Write("Preço Unitário: ");
            double preco1 = double.Parse(Console.ReadLine());

            Console.Write("Quantidade: ");
            int quantidade1 = int.Parse(Console.ReadLine());

            Console.Write("Desconto: ");
            double desconto1 = double.Parse(Console.ReadLine());

            Produto produto1 = new Produto(nome1, preco1, quantidade1, desconto1);

            Console.WriteLine();

            Console.WriteLine("Produto 2:");
            Console.Write("Nome: ");
            string nome2 = Console.ReadLine();

            Console.Write("Preço Unitário: ");
            double preco2 = double.Parse(Console.ReadLine());

            Console.Write("Quantidade: ");
            int quantidade2 = int.Parse(Console.ReadLine());

            Console.Write("Desconto: ");
            double desconto2 = double.Parse(Console.ReadLine());

            Produto produto2 = new Produto(nome2, preco2, quantidade2, desconto2);

            Console.WriteLine();
            produto1.ExibirDetalhes();
            produto2.ExibirDetalhes();

            if (produto1.CalcularCustoFinal() > produto2.CalcularCustoFinal())
            {
                Console.WriteLine($"O produto com maior custo final é: {produto1.GetNome()}");
            }
            else if (produto2.CalcularCustoFinal() > produto1.CalcularCustoFinal())
            {
                Console.WriteLine($"O produto com maior custo final é: {produto2.GetNome()}");
            }
            else
            {
                Console.WriteLine("Os dois produtos têm o mesmo custo final.");
            }
        }
    }
}
