//tamrin4 parham.karimi
while (true)
{
    Console.WriteLine("P1 bedeh (x1 y1): ");
    double x1 = double.Parse(Console.ReadLine());
    double y1 = double.Parse(Console.ReadLine());

    Console.WriteLine("P2 bedeh (x2 y2): ");
    double x2 = double.Parse(Console.ReadLine());
    double y2 = double.Parse(Console.ReadLine());

    Console.WriteLine("P3 bedeh (x3 y3): ");
    double x3 = double.Parse(Console.ReadLine());
    double y3 = double.Parse(Console.ReadLine());

    double val = (y2 - y1) * (x3 - x1) - (y3 - y1) * (x2 - x1);

    switch (val)
    {
        case 0:
            Console.WriteLine("Bale, roye khate");
            break;
        default:
            Console.WriteLine("Na, roye khat nist");
            break;
    }
}