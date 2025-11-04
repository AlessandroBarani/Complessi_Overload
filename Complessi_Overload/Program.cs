using System;

namespace OperazioniComplessi
{
    class Programma
    {
        static void Main(string[] args)
        {
            NumeroComplesso n1 = new NumeroComplesso(2, 3);
            NumeroComplesso n2 = new NumeroComplesso(1, -4);
            Console.WriteLine($"Sapendo che n1 vale 2+3i, e n2 vale 1-4i: ");
            Console.WriteLine($"La somma tra n1 e n2 è: {n1 + n2}");
            Console.WriteLine($"La differenza tra n1 e n2 è: {n1 - n2}");
            Console.WriteLine($"La moltiplicazione tra n1 e n2 è: {n1 * n2}");
            Console.WriteLine($"La divisione tra n1 e n2 è: {n1 / n2}");
        }
    }
}