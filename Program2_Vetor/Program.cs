using System;

namespace Ex2_luisekaiky
{
    class Program
    {
        static void Main(string[] args)
        {
            int tam;


            Console.WriteLine("qual o numero de letras que a sua palavra tera?\n");
            tam = int.Parse(Console.ReadLine());

            string[] palavra = new string[tam];

            //Chamada para execução do método para cadastro de cursos
            palavra = coletarLetra(tam);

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