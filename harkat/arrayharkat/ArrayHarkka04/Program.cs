string[] juomat = { "maito", "vesi", "limu", "mehu" };

Console.WriteLine("Vaihtoehdot: ");

// näytetään vaihtoehdot
for (int i = 0; i < juomat.Length; i++)
{
    Console.WriteLine($"    {i}: {juomat[i]}");
}

Console.Write($"Valintasi [0-{juomat.Length - 1}]: ");
int valinta = int.Parse(Console.ReadLine());
// ylläoleva sama kuin
// string valinta_str = Console.ReadLine();
// int valinta = int.Parse(valinta_str);

if (valinta >= 0 && valinta < juomat.Length)
{
    Console.WriteLine(juomat[valinta] + "! Hyvä valinta.");
}
else
{
    Console.WriteLine("viallinen vaihtoehto!");
}
