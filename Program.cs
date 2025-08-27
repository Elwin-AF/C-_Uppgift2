string Elwin;
Console.WriteLine("Är vädret bra idag?");
Elwin = Console.ReadLine();
Elwin = Elwin.ToLower();
if (Elwin == "Ja" || Elwin == "ja")
{
    Console.WriteLine("Vad skönt,BBC?");

}
else if (Elwin == "nej")
{
    Console.WriteLine("Nehe");
}
else
{
    Console.WriteLine("Idk B");
}