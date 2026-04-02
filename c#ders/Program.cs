Console.Write("suruculuk vesiqeniz var? (var: v , yoxdur: y) ");
string vesiqe = Console.ReadLine();
Console.Write("masininiz var? (var: v, yoxdur: y)" );
string masin = Console.ReadLine();


if (vesiqe == "v" && masin =="y")
{
    Console.WriteLine("masin sure bilersiniz");
}
else if (vesiqe =="v" || masin =="y")
{
    Console.WriteLine("masin surmeyinize cox az qalib");
}
else
{
    Console.WriteLine("masin surmeyinize cox var");
}