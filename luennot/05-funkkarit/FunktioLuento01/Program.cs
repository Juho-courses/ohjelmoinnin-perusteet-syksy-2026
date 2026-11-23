void TulostaSana()
{
    string sana = "Moi";
    Console.WriteLine(sana);
}

void TulostaSanaArgumentilla(string sana, string sana2)
{
    Console.WriteLine(sana + sana2);
}

int TulostaSanaJaPalautaPituus(string sana)
{
    Console.WriteLine(sana);
    return sana.Length;
}

int pituus = TulostaSanaJaPalautaPituus("kissa");
Console.WriteLine(pituus);

Console.WriteLine(TulostaSanaJaPalautaPituus("sisilisko"));

// TulostaSana();
// TulostaSanaArgumentilla("HIANO HOMMA", "2");
// TulostaSanaArgumentilla("moi", "sana");
// TulostaSanaArgumentilla("koulu", "samk");
