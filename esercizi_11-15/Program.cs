using System.Reflection.Metadata.Ecma335;

namespace esercizi_11_15
{
    internal class Program
    {
        //funzione esercizio 11
        static int CountElements(int[] vet1, int x)
        {
            int count = 0;
            for (int i = 0; i < vet1.Length; i++) { 
                if (vet1[i] == x)
                {
                    count++;
                }
            }
            return count;
        }

        //funzione esercizio 12
        static bool Contains(int[] vet1, int x)
        {
            int count = 0;
            for (int i = 0; i < vet1.Length; i++) {
                if (vet1[i] == x)
                {
                    count++;
                    return true;
                }                               
            }
            return false;
        }

        //funzione esericzio 13
        static int FindElement(int[] vet1, int x)
        {
            int posizione = -1;
            for (int i = 0; i < vet1.Length; i++)
            {
                if (vet1[i] == x)
                {
                    return i;
                }               
            }            
            return posizione;
        }


        static void Main(string[] args)
        {   
            //esercizio 11
            int[] v1 = { 2, 6, 2, 2, 19 };
            int x = 2;
            Console.WriteLine("esercizio 11:");
            Console.WriteLine("le occorenze sono: " + CountElements(v1, x));
            Console.WriteLine("");
            Console.WriteLine("esercizio 12: ");

            //esercizio 12
            int[] v2 = { 2, 6, 2, 2, 19 };
            int x2 = 2;
            if (Contains (v2, x2) == true)
            {
                Console.WriteLine(Contains(v2, x2));
            }
            else if (Contains (v2, x2) == false)
            {
                Console.WriteLine(Contains(v2, x2));
            }
            Console.WriteLine("");
            Console.WriteLine("esercizio 13: ");

            //esercizio 13
            int[] v3 = { 2, 6, 4, 12, 19 };
            int pos = 3;
            Console.WriteLine(FindElement (v3, pos));

        }
    }
}
