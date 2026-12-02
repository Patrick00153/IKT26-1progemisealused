namespace forlooparray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello");

            //vaja teha string array H, e, l, l, o
            //kasuta for loopi iga valja printimisel

            string[] letter = { "H", "e", "l", "l", "o" };

            for (int i = 0; i < letter.Length; i++)
            {
                Console.WriteLine(letter[i]);
            }

            Console.WriteLine("------------------------------");
            //kasutage foreachi, et saada sama tulemust
            foreach (var item in letter)
            {
                Console.WriteLine(letter);
            }
        }
    }
}