using System;
using System.Windows.Forms;

class Program
{
    [STAThread]
    static void Main()
    {
        int operacoesValidas = 0;
        int operacoesComErro = 0;
        bool continuar = true;

        // Exibir data e hora atuais
        Console.WriteLine($"Data e hora atuais: {DateTime.Now}");
        Console.WriteLine("Bem-vindo à Calculadora Simples!");

        while (continuar)
        {
            // Menu de opções
            Console.WriteLine("\nEscolha a operação desejada:");
            Console.WriteLine("1 - Soma (+)");
            Console.WriteLine("2 - Subtração (-)");
            Console.WriteLine("3 - Multiplicação (×)");
            Console.WriteLine("4 - Divisão (÷)");
            Console.WriteLine("5 - Módulo (%)");
            Console.WriteLine("6 - Sair");

            Console.Write("Digite a opção (1 a 6): ");
            string opcao = Console.ReadLine();

            if (opcao == "6")
            {
                break;
            }

            // Leitura dos números
            double numero1 = 0, numero2 = 0;
            bool valido1 = false, valido2 = false;

            Console.Write("Digite o primeiro número: ");
            valido1 = double.TryParse(Console.ReadLine(), out numero1);
            if (!valido1)
            {
                Console.WriteLine("Número inválido!");
                operacoesComErro++;
                continue;
            }

            Console.Write("Digite o segundo número: ");
            valido2 = double.TryParse(Console.ReadLine(), out numero2);
            if (!valido2)
            {
                Console.WriteLine("Número inválido!");
                operacoesComErro++;
                continue;
            }

            double resultado = 0;
            bool operacaoValida = true;

            switch (opcao)
            {
                case "1":
                    resultado = numero1 + numero2;
                    break;
                case "2":
                    resultado = numero1 - numero2;
                    break;
                case "3":
                    resultado = numero1 * numero2;
                    break;
                case "4":
                    if (numero2 == 0)
                    {
                        Console.WriteLine("Operação não permitida com divisor zero!");
                        operacaoValida = false;
                        operacoesComErro++;
                    }
                    else
                    {
                        resultado = numero1 / numero2;
                    }
                    break;
                case "5":
                    if (numero2 == 0)
                    {
                        Console.WriteLine("Operação não permitida com divisor zero!");
                        operacaoValida = false;
                        operacoesComErro++;
                    }
                    else
                    {
                        resultado = numero1 % numero2;
                    }
                    break;
                default:
                    Console.WriteLine("Opção inválida.");
                    operacaoValida = false;
                    operacoesComErro++;
                    break;
            }

            if (operacaoValida)
            {
                operacoesValidas++;
                Console.WriteLine($"Resultado: {resultado:F2}");
            }

            // Perguntar se deseja continuar
            Console.Write("\nDeseja continuar calculando? (sim/não): ");
            string resposta = Console.ReadLine();
            resposta = string.IsNullOrWhiteSpace(resposta) ? "não" : resposta.ToLower();

            if (resposta != "sim")
            {
                continuar = false;
            }
        }

        // Mensagem final
        string mensagemFinal = $"Total de operações realizadas: {operacoesValidas}\n" +
                               $"Total de erros encontrados: {operacoesComErro}\n" +
                               "Obrigado por usar a Calculadora!";

        // Exibe no console
        Console.Clear();
        Console.WriteLine(mensagemFinal);

        // Exibe no MessageBox
        MessageBox.Show(mensagemFinal, "Resumo Final");
    }
}
