// Luo funktio, joka ottaa vastaan argumenttina arrayn ja tulostaa sen arvot
// omille riveilleen.
void TulostaArray(int[] numbers)
{
    foreach (int num in numbers)
    {
        Console.WriteLine(num);
    }
}

TulostaArray(new int[] { 1, 2, 3, 4 });