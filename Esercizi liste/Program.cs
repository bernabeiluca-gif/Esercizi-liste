namespace Esercizi_liste
{
    internal class Program
    {
        static void es1(List<int> lista)
        {
            foreach (int i in lista)
            {
                Console.Write($"[{i}]");
            }
           
        }
        static int es2(List<int> lista)
        {
            int somma = 0;
            foreach(int i in lista)
            {
                somma = somma + i;
            }
            return somma;
        }
        static void es3(List<int> lista)
        {
            List<int> lista2 = new List<int>();
            foreach(int i in lista)
            {
                if(i % 2==0)
                {
                    lista2.Add(i);
                }
                
            }
            foreach(int i in lista2)
            {
                Console.WriteLine($"[{i}]");
            }

        }
        static void es4(List<string> lista3)
        {
            List<string> lista4 = new List<string>();
            foreach(string i in lista3)
            {
                if (!lista4.Contains(i))
                {
                    lista4.Add(i);
                }
            }
            foreach(string i in lista4)
            {
               Console.WriteLine(i);
            }
        }
        static void Main(string[] args)
        {
            List<int> lista = new List<int>() {1,2,3,4,5,6,7,8,9,10};
            es1(lista);

            int esercizio2=es2(lista);
            Console.WriteLine("\nLa somma è " + esercizio2);

            Console.WriteLine("Numeri pari:");
            es3(lista);

            Console.WriteLine("Parole non ripetute:");
            List<string> lista3 = new List<string>() { "ciao", "bello", "super", "ciao" };
            es4(lista3);
            
        }
    }
}
