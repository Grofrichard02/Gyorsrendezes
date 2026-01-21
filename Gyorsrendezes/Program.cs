using System;

namespace Gyorsrendezes
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] tomb = { 52, 3, 12, 64, 19, 42, 41, 17 };

            Console.WriteLine("eredeti szamok:");
            Kiir(tomb);

            Gyorsrendezes(tomb, 0, tomb.Length - 1);

            Console.WriteLine("\nrendzett szamok:");
            Kiir(tomb);

            Console.ReadKey();
        }

        static void Gyorsrendezes(int[] A, int bal, int jobb)
        {
            if (bal < jobb)
            {
                int q = Feloszt(A, bal, jobb);
                Gyorsrendezes(A, bal, q);
                Gyorsrendezes(A, q + 1, jobb);
            }
        }

        static int Feloszt(int[] A, int bal, int jobb)
        {
            int pivot = A[bal];
            int i = bal - 1;
            int j = jobb + 1;

            while (true)
            {
                do
                {
                    j--;
                } while (A[j] > pivot);

                do
                {
                    i++;
                } while (A[i] < pivot);

                if (i < j)
                {
                    Csere(A, i, j);
                }
                else
                {
                    return j;
                }
            }
        }

        static void Csere(int[] A, int i, int j)
        {
            int temp = A[i];
            A[i] = A[j];
            A[j] = temp;
        }

        static void Kiir(int[] A)
        {
            foreach (int elem in A)
            {
                Console.Write(elem + " ");
            }
            Console.WriteLine();
        }
    }
}
