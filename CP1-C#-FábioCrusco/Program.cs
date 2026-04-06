using System;

namespace CalculadoraCheckpoint
{
    class Program
    {
        static void Main(string[] args)
        {
            
            int OpcaoEscolhida = 0;

            do
            {
                Console.Clear();
                Console.WriteLine("Calculadora (Adição / Subtração / Multiplicação / Divisão)\n");

                Console.WriteLine("Escolha uma opção:");
                Console.WriteLine("1-Adição");
                Console.WriteLine("2-Subtração");
                Console.WriteLine("3-Multiplicação");
                Console.WriteLine("4-Divisão");
                Console.WriteLine("5-Sair\n");

                Console.Write("Opção: ");

                if (!int.TryParse(Console.ReadLine(), out OpcaoEscolhida))
                {
                    Console.WriteLine("\nErro: Por favor, digite um número válido correspondente ao menu.");
                    Console.WriteLine("Pressione ENTER para tentar novamente...");
                    Console.ReadLine();
                    continue;
                }

                if (OpcaoEscolhida >= 1 && OpcaoEscolhida <= 4)
                {
                    double PrimeiroNumero = 0;
                    double SegundoNumero = 0;
                    double ResultadoOperacao = 0;

                    Console.Write("\nDigite o primeiro número: ");
                    while (!double.TryParse(Console.ReadLine(), out PrimeiroNumero))
                    {
                        Console.Write("Número inválido. Digite o primeiro número novamente: ");
                    }

                    Console.Write("Digite o segundo número: ");
                    while (!double.TryParse(Console.ReadLine(), out SegundoNumero))
                    {
                        Console.Write("Número inválido. Digite o segundo número novamente: ");
                    }

                    Console.WriteLine("\n--- RESULTADO ---");
                    switch (OpcaoEscolhida)
                    {
                        case 1:
                            ResultadoOperacao = PrimeiroNumero + SegundoNumero;
                            Console.WriteLine($"A soma de {PrimeiroNumero} e {SegundoNumero} é: {ResultadoOperacao}");
                            break;

                        case 2:
                            ResultadoOperacao = PrimeiroNumero - SegundoNumero;
                            Console.WriteLine($"A subtração de {PrimeiroNumero} e {SegundoNumero} é: {ResultadoOperacao}");
                            break;

                        case 3:
                            ResultadoOperacao = PrimeiroNumero * SegundoNumero;
                            Console.WriteLine($"A multiplicação de {PrimeiroNumero} e {SegundoNumero} é: {ResultadoOperacao}");
                            break;

                        case 4:
                            if (SegundoNumero == 0)
                            {
                                Console.WriteLine("Erro: Não é possível realizar divisão por zero!");
                            }
                            else
                            {
                                ResultadoOperacao = PrimeiroNumero / SegundoNumero;
                                Console.WriteLine($"A divisão de {PrimeiroNumero} e {SegundoNumero} é: {ResultadoOperacao}");
                            }
                            break;
                    }

                    Console.WriteLine("-----------------\n");
                    Console.WriteLine("Pressione ENTER para continuar...");
                    Console.ReadLine();
                }
                else if (OpcaoEscolhida != 5)
                {
                    Console.WriteLine("\nOpção inválida! Por favor, escolha um número de 1 a 5.");
                    Console.WriteLine("Pressione ENTER para continuar...");
                    Console.ReadLine();
                }

            } while (OpcaoEscolhida != 5);

            Console.WriteLine("\nEncerrando a calculadora. Até logo!");
        }
    }
}