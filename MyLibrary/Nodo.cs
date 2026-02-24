namespace MyLibrary
{
    // Classe che rappresenta un nodo dell'albero binario
    public class Nodo
    {
        public int Valore { get; set; } // Valore contenuto nel nodo
        public Nodo Sinistro { get; set; } // Puntatore al figlio sinistro
        public Nodo Destro { get; set; } // Puntatore al figlio destro

        public Nodo(int valore)
        {
            Valore = valore;
            Sinistro = null;
            Destro = null;
        }
    }
}
