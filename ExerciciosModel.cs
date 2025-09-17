using System;

namespace matrizExercicio
{
    public class exercicioMODEL
    {
        // variáveis
        private int[,] matriz;
        private int[,] matriz2;

        // iniciar matriz 
        public exercicioMODEL()
        {
           
            this.matriz = new int[3, 3];
            this.matriz = new int[5, 5];
        }

        // Metado Preenchimento 

        // 1. Crie uma matriz 3x3 e leia seus valores
        public void PreencherMatriz()
        {
            for (int linha = 0; linha < 3; linha++)
            {
                for (int coluna = 0; coluna < 3; coluna++)
                {
                    Console.Write($"Digite o valor da Posição [{linha},{coluna}]: ");
                    this.matriz[linha, coluna] = Convert.ToInt32(Console.ReadLine());
                }
            }
        } // fim do metado

        // Mostrar matriz
        public void MostrarMatriz()
        {
            Console.WriteLine("\n Matriz Preenchida");
            for (int linha = 0; linha < 3; linha++)
            {
                for (int coluna = 0; coluna < 3; coluna++)
                {
                    Console.Write(this.matriz[linha, coluna] + "\t");
                }
                Console.WriteLine();
            }
        } // fim do metado


        // 2. Some todos os elementos de uma matriz 3x3
        public void SomarMatriz()
        {
            this.matriz = new int[3, 3]; // reinicia matriz 3x3
            int soma = 0;
            for (int linha = 0; linha < 3; linha++)
            {
                for (int coluna = 0; coluna < 3; coluna++)
                {
                    Console.Write($"Digite o valor para posição [{linha},{coluna}]: ");
                    this.matriz[linha, coluna] = Convert.ToInt32(Console.ReadLine());
                    soma += this.matriz[linha, coluna];
                }
            }
            Console.WriteLine($"\nA soma de todos os elementos é: {soma}");
        } // fim do metado

        // 3. Calcule a média dos elementos de uma matriz 4x4
        public void PreencherMatriz4x4()
        {
            this.matriz = new int[4, 4];
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    Console.Write($"Digite o valor para posição [{i},{j}]: ");
                    this.matriz[i, j] = Convert.ToInt32(Console.ReadLine());
                }
            }
        } // fim do metado

        public void MediaMatriz()
        {
            int soma = 0;
            int total = this.matriz.GetLength(0) * this.matriz.GetLength(1);

            for (int i = 0; i < this.matriz.GetLength(0); i++)
                for (int j = 0; j < this.matriz.GetLength(1); j++)
                    soma += this.matriz[i, j];

            double media = (double)soma / total;
            Console.WriteLine($"\nMédia dos elementos: {media}");
        } // fim do metado

        // EXERCÍCIO 4 - Diagonal principal 3x3
  
        public void DiagonalPrincipal()
        {
            Console.WriteLine("\nDiagonal principal:");
            for (int i = 0; i < 3; i++)
            {
                Console.Write(this.matriz[i, i] + " ");
            }
            Console.WriteLine();
        } // fim do metado

        // EXERCÍCIO 5 - Diagonal secundária 3x3
   
        public void DiagonalSecundaria()
        {
            Console.WriteLine("\nDiagonal secundária:");
            for (int i = 0; i < 3; i++)
            {
                Console.Write(this.matriz[i, 2 - i] + " ");
            }
            Console.WriteLine();
        } // fim do metado

        // EXERCÍCIO 6 - Contar elementos maiores que 10 em 4x4

        public void ContarMaioresQue10()
        {
            int cont = 0;
            for (int i = 0; i < 4; i++)
                for (int j = 0; j < 4; j++)
                    if (this.matriz[i, j] > 10) cont++;

            Console.WriteLine($"\nQuantidade de elementos maiores que 10: {cont}");
        } // fim do metado

        // EXERCÍCIO 7 - Somar duas matrizes 3x3

        public void SomarDuasMatrizes()
        {
            matriz2 = new int[3, 3];
            int[,] soma = new int[3, 3];

            Console.WriteLine("\nDigite valores da segunda matriz:");
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                {
                    Console.Write($"[{i},{j}]: ");
                    matriz2[i, j] = Convert.ToInt32(Console.ReadLine());
                    soma[i, j] = this.matriz[i, j] + matriz2[i, j];
                }

            Console.WriteLine("\nMatriz resultante da soma:");
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                    Console.Write(soma[i, j] + "\t");
                Console.WriteLine();
            }
        } // fim do metado

        // EXERCÍCIO 8 - Multiplicar duas matrizes 2x2

        public void MultiplicarMatrizes()
        {
            matriz2 = new int[2, 2];
            int[,] resultado = new int[2, 2];

            Console.WriteLine("\nDigite valores da segunda matriz 2x2:");
            for (int i = 0; i < 2; i++)
                for (int j = 0; j < 2; j++)
                {
                    Console.Write($"[{i},{j}]: ");
                    matriz2[i, j] = Convert.ToInt32(Console.ReadLine());
                }

            for (int i = 0; i < 2; i++)
                for (int j = 0; j < 2; j++)
                {
                    resultado[i, j] = 0;
                    for (int k = 0; k < 2; k++)
                        resultado[i, j] += this.matriz[i, k] * matriz2[k, j];
                }

            Console.WriteLine("\nMatriz resultado da multiplicação:");
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                    Console.Write(resultado[i, j] + "\t");
                Console.WriteLine();
            }
        } // fim do metado

        // EXERCÍCIO 9 - Trocar 1ª linha com última 5x5

        public void PreencherMatriz5x5()
        {
            this.matriz = new int[5, 5];
            for (int i = 0; i < 5; i++)
                for (int j = 0; j < 5; j++)
                {
                    Console.Write($"Digite o valor para posição [{i},{j}]: ");
                    this.matriz[i, j] = Convert.ToInt32(Console.ReadLine());
                }
        } //fim do metado

        public void TrocarLinhas()
        {
            for (int j = 0; j < 5; j++)
            {
                int temp = this.matriz[0, j];
                this.matriz[0, j] = this.matriz[4, j];
                this.matriz[4, j] = temp;
            }

            Console.WriteLine("\nMatriz após troca da 1ª linha com a última:");
            MostrarMatriz5x5();
        }// fim do metado

        public void MostrarMatriz5x5()
        {
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                    Console.Write(this.matriz[i, j] + "\t");
                Console.WriteLine();
            }
        } //fim do metado

        // EXERCÍCIO 10 - Matriz transposta 3x3

        public void MostrarTransposta()
        {
            Console.WriteLine("\nMatriz transposta:");
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                    Console.Write(this.matriz[j, i] + "\t");
                Console.WriteLine();
            }
        } // fim do metado
    }
}