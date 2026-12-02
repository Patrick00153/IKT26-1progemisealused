namespace animallenght
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            //>>>>>>>>>>>>>
            //koer, kass, james, sipelgasiil ja lendorav hakkasid vaidlema
            //kellel on koige pikem nimetus.koosta programm kus on antud loomanimede jarjend
            //loo meetod mis saab argumendina ette looma nime ja tagastab(mitte ei truki)
            //selle pikkuse lase programmil kutsuda meetod valja 

            // 1. masiivi tegemine
            string[] loomad = { "koer", "kass", "jänes", "sipelgasiil", "lendorav" };

            string pikim = loomad[0];
            int pikimPikkus = LooPikkus(loomad[0]);

            // 2. programm peab aru saama sõna pikkusest
            // 3. for loop, et võrrelda nimede pikkust omavahel
            for (int i = 0; i < loomad.Length; i++)
            {
                int pikkus = LooPikkus(loomad[i]);
                Console.WriteLine(loomad[i] + " - " + pikkus);

                if (pikkus > pikimPikkus)
                {
                    pikim = loomad[i];
                    pikimPikkus = pikkus;
                }
            }

            Console.WriteLine("Kõige pikem loomanimi on: " + pikim);
        }

        // 4. meetod, mis tagastab pikkuse (ei trüki!)
        static int LooPikkus(string nimi)
        {
            return nimi.Length;
        }
    }
}