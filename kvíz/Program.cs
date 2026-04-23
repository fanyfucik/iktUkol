int pocetBodu = 0;
Console.WriteLine("vítej ve znalostním kvízu");
Thread.Sleep(6000);
Console.Clear();
Console.WriteLine("Kolik dní je v týdnu?");
string odpoved1 = Console.ReadLine();
if (odpoved1 == "7")
{
    pocetBodu += 1;
    Console.WriteLine("správně");
}
else
{
    Console.WriteLine("špatně");
}
Thread.Sleep(3000);
Console.Clear();
Console.WriteLine("Kolik dní je v roce? A)365 B)364 C)366 D)363");
string odpoved2 = Console.ReadLine();
if (odpoved2 == "A")
{
    pocetBodu += 1;
    Console.WriteLine("zatím dobře");
}
else
{
    Console.WriteLine("špatně");
}
Thread.Sleep(3000);
Console.Clear();
Console.WriteLine("Co chtěl původně studovat Petr Svoboda?");
string odpoved3 = Console.ReadLine().ToLower();
if (odpoved3 == "biologii" || odpoved3 == "biologie")
{
    pocetBodu += 1;
    Console.WriteLine("správně");
}
else
{
    Console.WriteLine("špatně");
}
Thread.Sleep(3000);
Console.Clear();
Console.WriteLine("Kolik má člověk prstů na 1 ruce?");
string odpoved4 = Console.ReadLine();
if (odpoved4 == "5")
{
    pocetBodu += 1;
    Console.WriteLine("správně");
}
else
{
    Console.WriteLine("špatně");
}
Thread.Sleep(3000);
Console.Clear();
Console.WriteLine("Česká měna se jmenuje Česká ______");
string odpoved5 = Console.ReadLine().ToLower();
if (odpoved5 == "koruna")
{
    pocetBodu += 1;
    Console.WriteLine("správně");
}
else
{
    Console.WriteLine("špatně");
}
Thread.Sleep(3000);
Console.Clear();
Console.WriteLine($"Počet bodů: {pocetBodu}");
if (pocetBodu == 0)
{
    Console.WriteLine("No měl bys ses vrátit do školky");
}
else if (pocetBodu == 1)
{
    Console.WriteLine("No není to nejlepší");
}
else if (pocetBodu == 2)
{
    Console.WriteLine("No není to nejlepší");
}
else if (pocetBodu == 3)
{
    Console.WriteLine("dobrý ale mohlo to být lepší");
}
else if (pocetBodu == 4)
{
    Console.WriteLine("skoro perfektní");
}
else if (pocetBodu == 5)
{
    Console.WriteLine("úplně nejlepší");
}
