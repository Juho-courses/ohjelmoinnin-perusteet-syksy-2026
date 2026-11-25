// Luo funktio, jolla on kokonaislukuargumentti nimeltä ’n’. Funktio palauttaa
// arrayn jossa on kokonaisluvut 0 - n.
// • LuoArray(5) palauttaa [0,1,2,3,4,5]

int[] LuoArray(int max_value)
{
    int[] numbers = new int[max_value + 1];

    for (int i = 0; i <= max_value; i++)
    {
        numbers[i] = i;
    }

    return numbers;
}

void TulostaArray(int[] numbers)
{
    foreach (int num in numbers)
    {
        Console.Write(num + ", ");
    }
    Console.WriteLine();
}

int[] numbers = LuoArray(5);

TulostaArray(numbers);
TulostaArray(LuoArray(10));
TulostaArray(LuoArray(0));

