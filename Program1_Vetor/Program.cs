using System;

namespace Ex1_luisekaiky
{
    class Program
    {
        static void Main(string[] args)
        {
            const int tam = 10;
            string[] palavra = new string[tam];

            //Chamada para execução do método para cadastro de cursos
            palavra = coletarLetra();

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
            Console.ReadKey();
        }

        static string[] coletarLetra()
        {
            string[] vetorAuxiliar = new string[10];

            //Entrada dos dados no vetor

            for (int x = 0; x < 10; x++)
            {
                Console.Write("Digite a {0}º letra da palavra: ", x + 1);
                vetorAuxiliar[x] = Console.ReadLine();
            }

            return vetorAuxiliar;
        }
    }
}