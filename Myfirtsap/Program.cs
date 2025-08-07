using System;

class Program
{
    static void Main()
    {
        // Taxas de conversão
        const double cotacaoDolar = 5.17;
        const double cotacaoEuro = 6.14;
        const double cotacaoPesoArgentino = 0.05;

        // Entrada do usuário
        Console.Write("Digite o valor em reais (R$): ");
        double valorReais = Convert.ToDouble(Console.ReadLine());

        // Conversões
        double valorEmDolar = valorReais / cotacaoDolar;
        double valorEmEuro = valorReais / cotacaoEuro;
        double valorEmPesoArgentino = valorReais / cotacaoPesoArgentino;

        // Resultados
        Console.WriteLine($"\nValor em Dólar: US$ {valorEmDolar:F2}");
        Console.WriteLine($"Valor em Euro: € {valorEmEuro:F2}");
        Console.WriteLine($"Valor em Peso Argentino: $ {valorEmPesoArgentino:F2}");
    }
}
