using System;

namespace matrizExercicio
{
    public class exercicioCONTROL
    {
        private exercicioMODEL modelo;

        public exercicioCONTROL()
        {
            this.modelo = new exercicioMODEL();
        }

        public void Menu()
        {
            int opcao = -1;

            while (opcao != 0)
            {
                Console.WriteLine("\nMENU DE EXERCÍCIOS COM MATRIZ\n");
                Console.WriteLine("1 - Criar matriz 3x3 e ler valores");
                Console.WriteLine("2 - Somar todos elementos 3x3");
                Console.WriteLine("3 - Média dos elementos 4x4");
                Console.WriteLine("4 - Exibir diagonal principal 3x3");
                Console.WriteLine("5 - Exibir diagonal secundária 3x3");
                Console.WriteLine("6 - Contar maiores que 10 em 4x4");
                Console.WriteLine("7 - Somar duas matrizes 3x3");
                Console.WriteLine("8 - Multiplicar duas matrizes 2x2");
                Console.WriteLine("9 - Trocar 1ª linha com última 5x5");
                Console.WriteLine("10 - Matriz transposta 3x3");
                Console.WriteLine("0 - Sair");
                Console.Write("Escolha: ");
                opcao = Convert.ToInt32(Console.ReadLine());

                switch (opcao)
                {
                    case 1:
                        Console.WriteLine("EXERCICIOS 1 - Criar matriz 3x3 e ler valores");
                        // Preencher matriz
                        modelo.PreencherMatriz();
                        // Mostrar matriz
                        modelo.MostrarMatriz();
                        break;

                    case 2:
                        Console.WriteLine("EXERCICIOS 2 - Somar todos elementos 3x3 ");
                        // Preencher matriz
                        modelo.PreencherMatriz();
                        // Somar elementos
                        modelo.SomarMatriz();
                        break;

                    case 3:
                        Console.WriteLine("EXERCICIOS 3 - Média dos elementos 4x4");
                        // Preencher matriz
                        modelo.PreencherMatriz4x4();
                        // Calcular média
                        modelo.MediaMatriz();
                        break;

                    case 4:
                        Console.WriteLine("EXERCICIOS 4 - Exibir diagonal principal 3x3");
                        // Preencher matriz
                        modelo.PreencherMatriz();
                        // Mostrar diagonal principal
                        modelo.DiagonalPrincipal();
                        break;

                    case 5:
                        Console.WriteLine("EXERCICIOS 5 - Exibir diagonal secundária 3x3");
                        // Preencher matriz
                        modelo.PreencherMatriz();
                        // Mostrar diagonal secundária
                        modelo.DiagonalSecundaria();
                        break;

                    case 6:
                        Console.WriteLine("EXERCICIOS 6 - Contar maiores que 10 em 4x4");
                        // Preencher matriz
                        modelo.PreencherMatriz4x4();
                        // Contar maiores que 10
                        modelo.ContarMaioresQue10();
                        break;

                    case 7:
                        Console.WriteLine("EXERCICIOS 7 - Somar duas matrizes 3x3");
                        // Preencher duas matrizes
                        modelo.SomarDuasMatrizes();
                        break;

                    case 8:
                        Console.WriteLine("EXERCICIOS 8 - Multiplicar duas matrizes 2x2");
                        // Preencher duas matrizes e multiplicar
                        modelo.MultiplicarMatrizes();
                        break;

                    case 9:
                        Console.WriteLine("EXERCICIOS 9 - Trocar 1ª linha com última 5x5");
                        // Preencher matriz
                        modelo.PreencherMatriz5x5();
                        // Trocar linhas
                        modelo.TrocarLinhas();
                        break;

                    case 10:
                        Console.WriteLine("EXERCICIOS 10 - Matriz transposta 3x3");
                        // Preencher matriz
                        modelo.PreencherMatriz();
                        // Mostrar transposta
                        modelo.MostrarTransposta();
                        break;

                    case 0:
                        Console.WriteLine("Saindo...");
                        break;

                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }
            }
        }
    }
} //Fim matrizExercicio
