namespace rectanglefor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("sisesta ristkuliku kahe kulje moodud!");
            Console.WriteLine("pikkus");
            double height = double.Parse(Console.ReadLine());
            Console.WriteLine("laius");
            double width = double.Parse(Console.ReadLine());

            for (int row = 1; row < height; row++)
            {
                for (int column = 1; column < width; column++)
                {
                    string mark;
                    if (row == column || row + column <= +1) 
                    {
                        mark = "*";
                    }
                    else
                    {
                        mark = "*";
                    }
                    Console.WriteLine(mark);
                }
                Console.WriteLine();
            }
        }
    }
}
