namespace CifrarioVigenere
{
    internal class Program
    {
        static string CifrariVigenere(string frase, string chiave, char[] alfabeto)
        {
            string risultato = "";
            string[] fraseSenzaSpazi = frase.Split(' ');
            char[] f = frase.ToCharArray();
            char[] k = chiave.ToCharArray();
            char nuovaFrase;
            for (int i = 0; i < frase.Length; i++)
            {
                if (f[i] == k[i] )
                {
                    nuovaFrase = f[i] + k[i];
                }

            }





        }
        static void Main(string[] args)
        {
            Console.WriteLine("Progetto Cifrario Vingere 10/02/2026");
            Console.WriteLine("inserisci una frase");
            string frase = Console.ReadLine();
            Console.WriteLine("dammi una parola come chiave");
            string chiave = Console.ReadLine();
            char[] alfabeto = { 'a', 'b','c', 'd', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z' };
        }
    }
}
