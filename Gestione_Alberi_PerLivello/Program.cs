using System;
using System.Runtime.InteropServices.Marshalling;
using MyLibrary;
class Program
{
    static void Main(string[] args)
    {
        /*
            1
           / \
          2   3
         / \   \
        4   5   6
        */

        Nodo radice = new Nodo(1);
        radice.Sinistro = new Nodo(2);
        radice.Destro = new Nodo(3);
        radice.Sinistro.Sinistro = new Nodo(4);
        radice.Sinistro.Destro = new Nodo(5);
        radice.Destro.Destro = new Nodo(6);

        Console.WriteLine("=== VISITA PER LIVELLI ===");
        Console.WriteLine();
        VisitaPerLivelli(radice);


    }

    // Funzioni

    // Metodo che calcola l'altezza dell'albero (numero massimo di livelli)
    static int Altezza(Nodo radice)
    {
        if (radice == null)
            return 0;

        // Calcolo ricorsivamente l'l'altezza dei sottoalberi e prendo il massimo
        return Math.Max(Altezza(radice.Sinistro), Altezza(radice.Destro)) + 1;
    }

    // Metodo che stampa tutti i nodi di un livello specifico
    static void StampaLivello(Nodo radice, int livello, int altezza)
    {
        if (radice == null)
            return;
        if (livello == 1) // Se siamo al livello desiderato
            Console.Write(radice.Valore); // Stampo il valore
        else
        {
            // Visito ricorsivamente i figli sinistri e destri e decremento il livello
            StampaLivello(radice.Sinistro, livello - 1, altezza);
            StampaLivello(radice.Destro, livello - 1, altezza);
        }
    }

    // Metodo principale che stampal'albero per livelli (indentato)
    static void VisitaPerLivelli(Nodo radice)
    {
        int h = Altezza(radice); // Calcolo altezza totale

        // In quesro ciclo andro a calcolare gli spazi corretti
        for (int i = 1; i <= h; i++)
        {
            int spaziIniziali = (int)Math.Pow(2, h - i) - 1;
            int spaziTraNodi = (int)Math.Pow(2, h - i + 1) - 1;

            Console.Write(new string(' ', spaziIniziali));

            StampaLivelloSpaziati(radice, i, spaziTraNodi);
            Console.WriteLine();
        }
    }

    // Metodo che stampa i nodi di un livello con gli spazi tra i nodi
    static void StampaLivelloSpaziati(Nodo radice, int livello, int spaziTraNodi)
    {
        if (radice == null)
            return;
        if (livello == 1)
        {
            Console.Write(radice.Valore);
            Console.Write(new string(' ', spaziTraNodi));
        }
        else
        {
            StampaLivelloSpaziati(radice.Sinistro, livello - 1, spaziTraNodi);
            StampaLivelloSpaziati(radice.Destro, livello - 1, spaziTraNodi);
        }
    }
}