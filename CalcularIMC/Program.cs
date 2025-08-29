using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalcularIMC
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Informe o seu Peso :  "); // Exibe no console a mensagem "Informe o seu peso : ".
            double peso = double.Parse(Console.ReadLine()); // Lê a entrada do usuário, converte para double e atribui à variável 'peso'.

            Console.Write("Infomre sua Altura:  "); // Exibe no console a mensagem "Infomre sua altura em Metros:  ".
            double altura = double.Parse(Console.ReadLine()); // Lê a entrada do usuário, converte para double e atribui à variável 'altura'.

                                     // altura * altura é a mesma coisa que altura ao quadrado deve-se colocar em parenteses por conta da procedencia numerica
            double valorIMC = peso / (altura * altura); // Calcula o IMC dividindo o peso pela altura ao quadrado.

            if (valorIMC < 20) // Verifica se o IMC é menor que 20.
            {
                Console.WriteLine("\nIMC = " + valorIMC + " -> Abaixo do peso. "); // Se a condição for verdadeira, imprime "IMC = [valorIMC] -> Abaixo do peso."
            }
            else if (valorIMC >= 20 && valorIMC <= 24) // Verifica se o IMC está entre 20 e 24, inclusive.
            {
                Console.WriteLine("\nIMC = " + valorIMC + " -> Normal."); // Se a condição for verdadeira, imprime "IMC = [valorIMC] -> Normal."
            }
            else if (valorIMC >= 25 && valorIMC <= 29) // Verifica se o IMC está entre 25 e 29, inclusive.
            {
                Console.WriteLine("\nIMC = " + valorIMC + " -> Acima do Peso. "); // Se a condição for verdadeira, imprime "IMC = [valorIMC] -> Acima do Peso."
            }
            else if (valorIMC >= 30 && valorIMC <= 34) // Verifica se o IMC está entre 30 e 34, inclusive.
            {
                Console.WriteLine("\nIMC = " + valorIMC + " -> Obeso. "); // Se a condição for verdadeira, imprime "IMC = [valorIMC] -> Obeso."
            }
            else // Se nenhuma das condições acima for verdadeira (IMC maior que 34).
            {
                Console.WriteLine("\nIMC = " + valorIMC + " Muito Obeso."); // Imprime "IMC = [valorIMC] Muito Obeso."
            }

            Console.ReadKey(); // Espera que uma tecla seja pressionada antes de fechar o console.


        }
    }
}
