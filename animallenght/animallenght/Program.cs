Console.WriteLine("Hello, World!");

//>>>>>>>>>>>>>
//koer, kass, james, sipelgasiil ja lendorav hakkasid vaidlema
//kellel on koige pikem nimetus.koosta programm kus on antud loomanimede jarjend
//loo meetod mis saab argumendina ette looma nime ja tagastab(mitte ei truki)
//selle pikkuse lase programmil kutsuda meetod valja 

// 1. masiivi tegemine
string[] animalName = { "koer", "kass", "jänes", "sipelgasiil", "lendorav" };

string longest = animalName[0];
int longername = animalName[0].Length;

// 2. programm peab aru saama sõna pikkusest

// 3. for loop tuleb teha et saaks nimede pikkust omavahel võrrelda
//for loop see tuleks kasutada if-1
for (int i = 0; i < animalName.Length; i++)
{
    int lenght = animalName.(animalName[i]);
    Console.WriteLine(animalName[i] + " - " + lenght);

    if (lenght > longername)
    {
        longest = animalName[i];
        longername = lenght;
    }
}

Console.WriteLine("Kõige pikem loomanimi on: " + longest);

// 4. meetod, mis tagastab pikkuse (ei trüki!)
int LooPikkus(string nimi)
{
    return animalName.Length;
}
