using System;
using System.Collections.Generic;
using System.Text;

namespace ControleDeProdutos.model
{
    class Produto
    {
        private string nome;
        private double precoUnitario;
        private int quantidade;
        private double descontoPercentual;

        public Produto(string nome, double precoUnitario, int quantidade, double descontoPercentual)
        {
            this.nome = nome;
            this.precoUnitario = precoUnitario;
            this.quantidade = quantidade;
            this.descontoPercentual = descontoPercentual;
        }

        public double CalcularCustoTotal()
        {
            return precoUnitario * quantidade;
        }

        public double CalcularCustoFinal()
        {
            double custoTotal = CalcularCustoTotal();

            if (custoTotal > 5000)
            {
                return custoTotal - (custoTotal * descontoPercentual / 100);
            }

            return custoTotal;
        }

        public void ExibirDetalhes()
        {
            double custoTotal = CalcularCustoTotal();
            double custoFinal = CalcularCustoFinal();

            Console.WriteLine($"Produto: {nome}");
            Console.WriteLine($"Preço Unitário: {precoUnitario:F2}");
            Console.WriteLine($"Quantidade: {quantidade}");
            Console.WriteLine($"Custo Total: {custoTotal:F2}");

            if (custoTotal > 5000)
            {
                Console.WriteLine($"Desconto Aplicado: {descontoPercentual}%");
            }
            else
            {
                Console.WriteLine("Sem desconto aplicado.");
            }

            Console.WriteLine($"Custo Final: {custoFinal:F2}");
            Console.WriteLine();
        }

        public string GetNome()
        {
            return nome;
        }
    }
}
