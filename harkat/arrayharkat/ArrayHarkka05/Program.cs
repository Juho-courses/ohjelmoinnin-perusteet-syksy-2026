int[] luvut = new int[3];

Console.Write("Anna luku: ");
// luetaan syöte (readline), tehdään tyyppimuunnos (parse) ja sijoitetaan arvo taulukkoon
luvut[0] = int.Parse(Console.ReadLine());

Console.Write("Anna luku: ");
luvut[1] = int.Parse(Console.ReadLine());

Console.Write("Anna luku: ");
luvut[2] = int.Parse(Console.ReadLine());

// Console.Write("Anna kolme lukua pilkulla eroteltuina: ");
// // 1) luetaan syöte
// // 2) hajoitetaan syöte osiin pilkkujen kohdalta
// // 3) käydään jokainen osa läpi ja tehdään tyyppimuunnos
// // 4) muutetaan kokoelma int arrayksi
// int[] luvut = Console.ReadLine()
//                 .Split(',')
//                 .Select(n => int.Parse(n))
//                 .ToArray<int>();

Console.Write("Suoritetaan luvuille kertolasku (*), summaus (+) vai vähennys (-)? ");

string operaatio = Console.ReadLine();

int tulos = 0;

if (operaatio == "+")
{
    tulos = luvut[0] + luvut[1] + luvut[2];
}
else if (operaatio == "-")
{
    tulos = luvut[0] - luvut[1] - luvut[2];
}
else if (operaatio == "*")
{
    tulos = luvut[0] * luvut[1] * luvut[2];
}

Console.WriteLine($"{luvut[0]} {operaatio} {luvut[1]} {operaatio} {luvut[2]} = {tulos}");