try
{
    Console.WriteLine("Podaj Imie");
    string imie = Console.ReadLine()!;
    Console.WriteLine("Podaj nazwisko");
    string nazwisko = Console.ReadLine()!;
    if (File.Exists("./text.txt"))
    {
        File.WriteAllText("./text.txt", $"{imie} {nazwisko}");
    }
    else
    {
        File.AppendAllText("./text.txt", $"{imie} {nazwisko}");
    }
    string text = File.ReadAllText("./text.txt");
    Console.WriteLine("./text.txt", $"{int.Parse(text)}");
}
catch (FormatException e)
{
    Console.WriteLine($"Zły format. {e.Message} ");
}