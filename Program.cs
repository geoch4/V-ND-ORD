using static VÄND_ORD.WordManger;

namespace VÄND_ORD
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            var manager = new WordManager();  // Skapar ett nytt objekt av klassen

            var words = new List<string> { "Mikael", "gillar", "att", "koda" };  // Skapar en lista

            var reversed = manager.ReverseWords(words);   // Anropar metoden i WordManager

            foreach (var w in reversed)   // Skriver ut resultatet
            {
                Console.WriteLine(w);
            }
        }
    }
}
