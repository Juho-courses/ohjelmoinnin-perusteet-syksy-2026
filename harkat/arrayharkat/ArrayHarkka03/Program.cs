string[] sanat = new string[3];

string sana;

Console.Write("sana: ");
sana = Console.ReadLine();
sanat[0] = sana;

Console.Write("sana: ");
sana = Console.ReadLine();
sanat[1] = sana;

Console.Write("sana: ");
sana = Console.ReadLine();
sanat[2] = sana;

// Console.WriteLine(sanat[2]);
// Console.WriteLine(sanat[1]);
// Console.WriteLine(sanat[0]);

for (int i = sanat.Length - 1; i >= 0; i--)
{
    Console.WriteLine(sanat[i]);
}