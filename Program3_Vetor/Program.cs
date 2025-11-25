using System;

namespace Ex3_luisekaiky
{
    class Program
    {
        static void Main(string[] args)
        {
            int tam, acertos = 0;
            string chute;

            Console.WriteLine("qual o numero de letras que a sua palavra tera?\n");
            tam = int.Parse(Console.ReadLine());

            string[] palavra = new string[tam];

            //Chamada para execução do método para cadastro de cursos
            palavra = coletarLetra(tam);

            Console.WriteLine("Ägora tente advinhar uma das letras que pode ter na palavra");
            for(int x = 3; x > 0; x--)
            {
                Console.WriteLine("Digite uma letra:          (Você tem {0} Tentativas)", x);
                chute = Console.ReadLine();

                for(int l = 0; l < palavra.Length; l++) 
                {
                    if (chute == palavra[l])
                    {
                        Console.WriteLine("Parabéns você acertou uma letra!");
                        acertos++;
                        break;
                    }
                    else
                    {
                        if (l == palavra.Length - 1)
                            Console.WriteLine("Que pena, você errou tente novamente!");
                    }
                }
            }

            Console.WriteLine("\n** a palavra que você cadastrou é: **\n");
            for (int x = 0; x < palavra.Length; x++)
            {
                Console.Write(palavra[x]);
            }
            Console.WriteLine("\n As letras são:");
            for (int x = 0; x < palavra.Length; x++)
            {
                Console.WriteLine(palavra[x]);
            }
            Console.WriteLine("\n\n Você acertou {0} letra/s", acertos);
            Console.ReadKey();
        }

        static string[] coletarLetra(int tam)
        {
            string[] vetorAuxiliar = new string[tam];

            //Entrada dos dados no vetor

            for (int x = 0; x < tam; x++)
            {
                Console.Write("Digite a {0}º letra da palavra: ", x + 1);
                vetorAuxiliar[x] = Console.ReadLine();
            }

            return vetorAuxiliar;
        }
    }
}