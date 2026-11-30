try
{
    string kek = Console.ReadLine();
    int luku = int.Parse(kek);
    Console.WriteLine(luku);
}
catch (FormatException ex)
{
    Console.WriteLine("Syöte oli väärässä muodossa.");
}
catch (Exception e)
{
    Console.WriteLine("Tapahtui virhe." + e.Message);
}
finally
{
    Console.WriteLine("Lopetetaan ohjelma, meni ihan kivasti.");
}